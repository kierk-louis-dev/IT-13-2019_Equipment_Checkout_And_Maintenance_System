using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EquipTrack.Models;

namespace EquipTrack.Services
{
    public enum AccessoryResult
    {
        NotChecked,
        Returned,
        Missing,
        NotIssued
    }

    public sealed class AccessoryCheck
    {
        public string Name { get; set; }
        public AccessoryResult Result { get; set; }
    }

    public sealed class ReturnLine
    {
        public int EquipmentId { get; set; }
        public EquipmentCondition Condition { get; set; }
        public bool Missing { get; set; }
        public EquipmentStatus NewStatus { get; set; } = EquipmentStatus.Available;
        public IList<AccessoryCheck> Accessories { get; set; } = new List<AccessoryCheck>();
    }

    public sealed class ReturnManager
    {
        public const string Open = "Open";
        public const string UnderReview = "UnderReview";
        public const string Resolved = "Resolved";

        public IList<Checkout> ActiveCheckouts()
        {
            return WorkflowData.Checkouts.GetActive().OrderBy(item => item.DueDate).ToList();
        }

        /// <summary>Active checkouts matching a checkout ID, borrower ID, or asset tag.</summary>
        public IList<Checkout> FindActive(string query)
        {
            query = (query ?? string.Empty).Trim();
            IList<Checkout> active = ActiveCheckouts();
            if (query.Length == 0)
                return active;

            int checkoutId;
            if (int.TryParse(query, out checkoutId))
                return active.Where(item => item.CheckoutId == checkoutId).ToList();

            Borrower borrower = WorkflowData.Borrowers.FindByCode(query);
            if (borrower != null)
                return active.Where(item => item.BorrowerId == borrower.BorrowerId).ToList();

            Equipment equipment = WorkflowData.Equipment.FindByAssetTag(query);
            return equipment == null ? new List<Checkout>()
                : active.Where(item => item.Items.Any(line => line.EquipmentId == equipment.EquipmentId)).ToList();
        }

        /// <summary>Days past the due date after the grace period; zero means not overdue.</summary>
        public int OverdueDays(Checkout checkout, DateTime asOf)
        {
            int late = (asOf.Date - checkout.DueDate.Date).Days;
            return Math.Max(0, late - Math.Max(0, WorkflowData.CurrentPolicy().GraceDays));
        }

        public decimal Penalty(Checkout checkout, DateTime asOf)
        {
            return OverdueDays(checkout, asOf) * WorkflowData.CurrentPolicy().PenaltyPerDay;
        }

        public IList<Checkout> OverdueCheckouts()
        {
            return ActiveCheckouts().Where(item => OverdueDays(item, DateTime.Today) > 0).ToList();
        }

        public IList<ReminderRecord> Reminders(int checkoutId)
        {
            return WorkflowData.Reminders.GetAll().Where(item => item.CheckoutId == checkoutId)
                .OrderByDescending(item => item.SentAt).ToList();
        }

        public bool RecordReminder(int checkoutId, string note, out string error)
        {
            error = null;
            Checkout checkout = WorkflowData.Checkouts.GetById(checkoutId);
            if (Session.CurrentUserId <= 0)
                error = "Sign in again before recording a reminder.";
            else if (checkout == null || checkout.ActualReturnDate.HasValue || OverdueDays(checkout, DateTime.Today) == 0)
                error = "Select an overdue checkout.";
            else if (string.IsNullOrWhiteSpace(note))
                error = "Enter how the borrower was reminded.";
            if (error != null)
                return false;

            try
            {
                WorkflowData.Reminders.Add(new ReminderRecord
                {
                    CheckoutId = checkoutId,
                    SentAt = DateTime.Now,
                    Note = note.Trim(),
                    UserId = Session.CurrentUserId
                });
            }
            catch (Exception ex)
            {
                error = "The reminder could not be saved: " + ex.Message;
            }
            return error == null;
        }

        public bool Validate(Checkout checkout, DateTime returnedAt, IList<ReturnLine> lines, string notes, out string error)
        {
            error = null;
            if (Session.CurrentUserId <= 0)
                error = "Sign in again before recording a return.";
            else if (checkout == null)
                error = "Find an active checkout before recording a return.";
            else if (checkout.ActualReturnDate.HasValue)
                error = "This checkout has already been returned.";
            else if (returnedAt.Date < checkout.CheckoutDate.Date)
                error = "The return date cannot be earlier than the checkout date.";
            else if (returnedAt.Date > DateTime.Today)
                error = "The return date cannot be in the future.";
            else if (lines == null || !checkout.Items.Select(item => item.EquipmentId).OrderBy(id => id)
                .SequenceEqual(lines.Select(line => line.EquipmentId).OrderBy(id => id)))
                error = "Review the condition of every checked-out item.";
            else if (lines.Any(line => !line.Missing && line.Condition == EquipmentCondition.Missing))
                error = "Tick Missing for an item that was not brought back.";
            else if (lines.Any(line => line.Missing != (line.NewStatus == EquipmentStatus.Lost)))
                error = "A missing item must be set to Lost, and only a missing item can be Lost.";
            else if (lines.Any(line => !line.Missing && line.Condition == EquipmentCondition.Damaged &&
                line.NewStatus != EquipmentStatus.UnderMaintenance))
                error = "A damaged item must be set to Under Maintenance.";
            else if (lines.Any(line => line.NewStatus != EquipmentStatus.Available &&
                line.NewStatus != EquipmentStatus.UnderMaintenance && line.NewStatus != EquipmentStatus.Lost))
                error = "Set each item to Available, Under Maintenance, or Lost.";
            else if (lines.Any(line => !line.Missing && line.Accessories.Any(a => a.Result == AccessoryResult.NotChecked)))
                error = "Mark every issued accessory as Returned or Missing.";
            else if (string.IsNullOrWhiteSpace(notes) &&
                lines.Any(line => line.Missing || line.Condition == EquipmentCondition.Damaged))
                error = "Add a short note describing the damage or loss.";
            return error == null;
        }

        public bool RecordReturn(int checkoutId, DateTime returnedAt, IList<ReturnLine> lines, string notes,
            string photoPath, out decimal penalty, out string error)
        {
            penalty = 0m;
            Checkout current = WorkflowData.Checkouts.GetById(checkoutId);
            if (!Validate(current, returnedAt, lines, notes, out error))
                return false;

            string storedPhoto = null;
            string failure = null;
            decimal charged = 0m;
            try
            {
                storedPhoto = StorePhoto(checkoutId, photoPath);
                WorkflowData.RunInTransaction(() =>
                {
                    Checkout checkout = WorkflowData.Checkouts.GetById(checkoutId);
                    string reason;
                    if (!Validate(checkout, returnedAt, lines, notes, out reason))
                    {
                        failure = reason;
                        return;
                    }
                    charged = Save(checkout, returnedAt, lines, (notes ?? string.Empty).Trim(), storedPhoto);
                });
            }
            catch (Exception ex)
            {
                failure = "The return could not be saved: " + ex.Message;
            }

            if (failure != null)
            {
                DeleteQuietly(storedPhoto);
                error = failure;
                return false;
            }
            penalty = charged;
            return true;
        }

        private decimal Save(Checkout checkout, DateTime returnedAt, IList<ReturnLine> lines, string notes, string photo)
        {
            checkout.ActualReturnDate = returnedAt;
            checkout.PenaltyAmount = Penalty(checkout, returnedAt);
            WorkflowData.Checkouts.Update(checkout);

            var missingList = new List<string>();
            var issues = new List<string>();
            var record = new ReturnRecord
            {
                CheckoutId = checkout.CheckoutId,
                ReturnedAt = returnedAt,
                ReturnedCondition = lines.Max(line => line.Missing ? EquipmentCondition.Missing : line.Condition),
                Notes = notes,
                PhotoPath = photo,
                RequiresMaintenance = lines.Any(line => line.NewStatus == EquipmentStatus.UnderMaintenance)
            };

            foreach (ReturnLine line in lines)
            {
                CheckoutItem item = checkout.Items.First(entry => entry.EquipmentId == line.EquipmentId);
                Equipment equipment = WorkflowData.Equipment.GetById(line.EquipmentId);
                if (equipment == null)
                    throw new InvalidOperationException("Equipment #" + line.EquipmentId + " was not found.");
                EquipmentCondition condition = line.Missing ? EquipmentCondition.Missing : line.Condition;
                IList<string> lost = line.Missing ? new List<string>()
                    : line.Accessories.Where(a => a.Result == AccessoryResult.Missing).Select(a => a.Name).ToList();

                record.Items.Add(new ReturnItemAssessment
                {
                    EquipmentId = line.EquipmentId,
                    ConditionAtReturn = condition,
                    Missing = line.Missing
                });

                var problems = new List<string>();
                if (line.Missing)
                {
                    problems.Add("Item not returned (" + item.Quantity + " unit(s)).");
                    missingList.Add(equipment.Name);
                    issues.Add("Loss");
                }
                else if (condition == EquipmentCondition.Damaged)
                {
                    problems.Add("Returned damaged; was " + item.ConditionAtCheckout + " at checkout.");
                    issues.Add("Damage");
                }
                if (lost.Count > 0)
                {
                    problems.Add("Missing accessories: " + string.Join(", ", lost) + ".");
                    missingList.Add(equipment.Name + ": " + string.Join(", ", lost));
                    issues.Add("Missing accessory");
                }
                string detail = string.Join(" ", problems);

                WorkflowData.ConditionReports.Add(new ConditionReport
                {
                    EquipmentId = line.EquipmentId,
                    CheckoutId = checkout.CheckoutId,
                    Condition = condition,
                    Notes = ("Returned. " + detail + " " + notes).Trim(),
                    ReportedAt = returnedAt
                });
                if (problems.Count > 0)
                    WorkflowData.DamageReports.Add(new DamageReport
                    {
                        EquipmentId = line.EquipmentId,
                        CheckoutId = checkout.CheckoutId,
                        Description = (detail + " " + notes).Trim(),
                        Status = Open,
                        Resolved = false,
                        ReportedAt = returnedAt
                    });

                UpdateEquipment(equipment, item, line, condition, checkout.CheckoutId, returnedAt, (detail + " " + notes).Trim());
            }

            record.IssueType = issues.Count == 0 ? "No issue" : string.Join(", ", issues.Distinct());
            record.MissingAccessories = string.Join("; ", missingList);
            WorkflowData.Returns.Add(record);
            return checkout.PenaltyAmount;
        }

        private static void UpdateEquipment(Equipment equipment, CheckoutItem item, ReturnLine line, EquipmentCondition condition,
            int checkoutId, DateTime returnedAt, string detail)
        {
            EquipmentStatus oldStatus = equipment.Status;
            EquipmentCondition oldCondition = equipment.Condition;
            int oldQuantity = equipment.Quantity;
            string why = "Return of checkout #" + checkoutId;

            // Losing some units of a stocked item lowers the count; the remaining units stay usable.
            bool partialLoss = line.Missing && equipment.Quantity > item.Quantity;
            if (partialLoss)
                equipment.Quantity -= item.Quantity;
            else
                equipment.Condition = condition;

            int stillOut = WorkflowData.Checkouts.GetActive().Where(entry => entry.CheckoutId != checkoutId)
                .SelectMany(entry => entry.Items).Where(entry => entry.EquipmentId == equipment.EquipmentId)
                .Sum(entry => entry.Quantity);
            EquipmentStatus offLoan = stillOut >= equipment.Quantity ? EquipmentStatus.CheckedOut : EquipmentStatus.Available;
            // What the item would be without this loan. A status set for another reason is kept.
            EquipmentStatus previous = oldStatus == EquipmentStatus.CheckedOut || oldStatus == EquipmentStatus.Available ||
                oldStatus == EquipmentStatus.Reserved ? offLoan : oldStatus;

            if (line.NewStatus == EquipmentStatus.Lost)
                equipment.Status = partialLoss ? previous : EquipmentStatus.Lost;
            else if (line.NewStatus == EquipmentStatus.UnderMaintenance)
            {
                equipment.Status = EquipmentStatus.UnderMaintenance;
                if (!WorkflowData.Maintenance.GetAll().Any(request => request.EquipmentId == equipment.EquipmentId &&
                    ReservationManager.IsActiveMaintenance(request)))
                    WorkflowData.Maintenance.Add(new MaintenanceRequest
                    {
                        EquipmentId = equipment.EquipmentId,
                        IssueDescription = detail.Length == 0 ? "Sent to maintenance during return." : detail,
                        EquipmentStatusBeforeMaintenance = previous,
                        Status = MaintenanceStatus.Reported,
                        ReportedAt = returnedAt
                    });
            }
            else
                equipment.Status = previous;

            WorkflowData.Equipment.Update(equipment);
            if (oldStatus != equipment.Status)
                EquipmentHistoryManager.Log(equipment.EquipmentId, "Status", oldStatus.ToString(), equipment.Status.ToString(), why);
            if (oldCondition != equipment.Condition)
                EquipmentHistoryManager.Log(equipment.EquipmentId, "Condition", oldCondition.ToString(), equipment.Condition.ToString(), why);
            if (oldQuantity != equipment.Quantity)
                EquipmentHistoryManager.Log(equipment.EquipmentId, "Quantity", oldQuantity.ToString(), equipment.Quantity.ToString(),
                    why + ": units lost");
        }

        private static string StorePhoto(int checkoutId, string source)
        {
            if (string.IsNullOrWhiteSpace(source))
                return null;
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "EquipTrack", "Photos");
            Directory.CreateDirectory(folder);
            string target = Path.Combine(folder, "return-" + checkoutId + "-" + Guid.NewGuid().ToString("N") +
                Path.GetExtension(source));
            File.Copy(source, target);
            return target;
        }

        private static void DeleteQuietly(string path)
        {
            try
            {
                if (path != null)
                    File.Delete(path);
            }
            catch (IOException)
            {
                // A leftover copy is harmless.
            }
            catch (UnauthorizedAccessException)
            {
                // A leftover copy is harmless.
            }
        }

        public IList<DamageReport> DamageReports(bool includeResolved)
        {
            return WorkflowData.DamageReports.GetAll()
                .Where(item => includeResolved || item.Status != Resolved)
                .OrderByDescending(item => item.ReportedAt).ToList();
        }

        public bool StartReview(int reportId, out string error)
        {
            error = null;
            DamageReport report = WorkflowData.DamageReports.GetById(reportId);
            if (Session.CurrentUserId <= 0)
                error = "Sign in again before reviewing.";
            else if (report == null)
                error = "Select a report first.";
            else if (report.Status != Open)
                error = "Only open reports can be moved to review.";
            if (error != null)
                return false;

            report.Status = UnderReview;
            report.ReviewedByUserId = Session.CurrentUserId;
            return SaveReport(report, out error);
        }

        public bool Resolve(int reportId, string resolutionNotes, decimal charge, out string error)
        {
            error = null;
            DamageReport report = WorkflowData.DamageReports.GetById(reportId);
            if (Session.CurrentUserId <= 0)
                error = "Sign in again before reviewing.";
            else if (report == null)
                error = "Select a report first.";
            else if (report.Status != UnderReview)
                error = "Start the review before resolving this report.";
            else if (string.IsNullOrWhiteSpace(resolutionNotes))
                error = "Enter the resolution.";
            else if (charge < 0)
                error = "The charge cannot be negative.";
            if (error != null)
                return false;

            report.Status = Resolved;
            report.Resolved = true;
            report.ResolutionNotes = resolutionNotes.Trim();
            report.Charge = charge;
            report.ReviewedByUserId = Session.CurrentUserId;
            return SaveReport(report, out error);
        }

        private static bool SaveReport(DamageReport report, out string error)
        {
            error = null;
            try
            {
                WorkflowData.DamageReports.Update(report);
            }
            catch (Exception ex)
            {
                error = "The report could not be saved: " + ex.Message;
            }
            return error == null;
        }
    }
}
