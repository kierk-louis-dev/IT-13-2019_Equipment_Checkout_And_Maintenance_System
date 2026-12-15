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
        public int UnitNumber { get; set; }
        public int? LostStockNumber { get; set; }
        public bool StillOut { get; set; }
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

        /// <summary>Calendar days late. Grace days affect the penalty only.</summary>
        public int OverdueDays(Checkout checkout, DateTime asOf)
        {
            return checkout.OverdueDays(asOf);
        }

        public decimal Penalty(Checkout checkout, DateTime asOf)
        {
            return Penalty(checkout, asOf, out _);
        }

        public decimal Penalty(Checkout checkout, DateTime asOf, out int days)
        {
            Policy policy = WorkflowData.CurrentPolicy();
            int late = (asOf.Date - checkout.DueDate.Date).Days;
            days = Math.Max(0, late - Math.Max(0, policy.GraceDays));
            return days * policy.PenaltyPerDay;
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

        public DateTime NextReminder(Checkout checkout)
        {
            var last = Reminders(checkout.CheckoutId).FirstOrDefault();
            return last == null ? checkout.DueDate.Date.AddDays(1)
                : last.SentAt.Date.AddDays(WorkflowData.CurrentPolicy().ReminderIntervalDays);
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

        private static bool CompleteAssessment(Checkout checkout, IList<ReturnLine> lines)
        {
            if (lines.Count == 0 || lines.Any(l => l == null)) return false;
            var groups = lines.ToLookup(line => line.EquipmentId);
            if (groups.Count != checkout.Items.Count) return false;
            foreach (var item in checkout.Items)
            {
                var numbers = groups[item.EquipmentId].Select(line => line.UnitNumber).OrderBy(n => n).ToArray();
                // Existing service clients can still apply one assessment to the whole line.
                if (numbers.Length == 1 && numbers[0] == 0 && item.OutstandingNumbers == null &&
                    !groups[item.EquipmentId].First().StillOut) continue;
                if (!numbers.SequenceEqual(item.OutstandingNumbers ?? Enumerable.Range(1, item.Quantity).ToArray())) return false;
            }
            return true;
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
            else if (lines == null || !CompleteAssessment(checkout, lines))
                error = "Review the condition of every checked-out item.";
            else if (lines.Any(line => line.LostStockNumber.HasValue && !checkout.Items.Single(
                i => i.EquipmentId == line.EquipmentId).StockNumbers(line.UnitNumber).Contains(line.LostStockNumber.Value)))
                error = "The missing unit must match the unit issued on this loan.";
            else if (lines.All(line => line.StillOut))
                error = "Return or report at least one unit.";
            else if (lines.Any(line => line.StillOut && line.Missing))
                error = "A unit cannot be both still out and lost.";
            else if (lines.Any(line => !line.StillOut && !line.Missing && line.Condition == EquipmentCondition.Missing))
                error = "Tick Missing for an item that was not brought back.";
            else if (lines.Any(line => line.Missing != (line.NewStatus == EquipmentStatus.Lost)))
                error = "A missing item must be set to Lost, and only a missing item can be Lost.";
            else if (lines.Any(line => !line.StillOut && !line.Missing && line.Condition == EquipmentCondition.Damaged &&
                line.NewStatus != EquipmentStatus.UnderMaintenance))
                error = "A damaged item must be set to Under Maintenance.";
            else if (lines.Any(line => line.NewStatus != EquipmentStatus.Available &&
                line.NewStatus != EquipmentStatus.UnderMaintenance && line.NewStatus != EquipmentStatus.Lost))
                error = "Set each item to Available, Under Maintenance, or Lost.";
            else if (lines.Any(line => !line.StillOut && !line.Missing && line.Accessories.Any(a => a.Result == AccessoryResult.NotChecked)))
                error = "Mark every issued accessory as Returned or Missing.";
            else if (string.IsNullOrWhiteSpace(notes) &&
                lines.Any(line => !line.StillOut && (line.Missing || line.Condition == EquipmentCondition.Damaged)))
                error = "Add a short note describing the damage or loss.";
            return error == null;
        }

        public bool RecordReturn(int checkoutId, DateTime returnedAt, IList<ReturnLine> lines, string notes,
            string photoPath, out decimal penalty, out string error)
        {
            penalty = 0m;
            Checkout current = ActiveCheckouts().FirstOrDefault(c => c.CheckoutId == checkoutId);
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
                    Checkout checkout = ActiveCheckouts().FirstOrDefault(c => c.CheckoutId == checkoutId);
                    string reason;
                    if (!Validate(checkout, returnedAt, lines, notes, out reason))
                    {
                        failure = reason;
                        return;
                    }
                    if (WorkflowData.Returns.GetAll().Any(r => r.CheckoutId == checkoutId && r.ReturnedAt.Date > returnedAt.Date))
                    {
                        failure = "Choose a date on or after the previous partial return.";
                        return;
                    }
                    charged = Save(WorkflowData.Checkouts.GetById(checkoutId), returnedAt, lines, (notes ?? string.Empty).Trim(), storedPhoto);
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
            var deferred = lines.Where(l => l.StillOut).ToLookup(l => l.EquipmentId);
            if (deferred.Count == 0)
            {
                checkout.ActualReturnDate = returnedAt;
                checkout.PenaltyAmount = Penalty(checkout, returnedAt);
                WorkflowData.Checkouts.Update(checkout);
            }
            lines = lines.Where(l => !l.StillOut).ToList();

            var missingList = new List<string>();
            var issues = new List<string>();
            var record = new ReturnRecord
            {
                CheckoutId = checkout.CheckoutId,
                ReceivedByUserId = Session.CurrentUserId,
                ReturnedAt = returnedAt,
                ReturnedCondition = lines.Max(line => line.Missing ? EquipmentCondition.Missing : line.Condition),
                Notes = notes,
                PhotoPath = photo,
                RequiresMaintenance = lines.Any(line => line.NewStatus == EquipmentStatus.UnderMaintenance)
            };

            var assets = checkout.Items.ToDictionary(i => i.EquipmentId, i => WorkflowData.Equipment.GetById(i.EquipmentId));
            foreach (ReturnLine line in lines)
            {
                CheckoutItem item = checkout.Items.First(entry => entry.EquipmentId == line.EquipmentId);
                Equipment equipment = assets[line.EquipmentId];
                if (equipment == null)
                    throw new InvalidOperationException("Equipment #" + line.EquipmentId + " was not found.");
                var physical = item.StockNumbers(line.UnitNumber);
                string unit = physical.Length > 0 ? UnitTracking.Labels(equipment.AssetTag, physical) + ". " :
                    line.UnitNumber > 0 ? "Loan row " + line.UnitNumber + ". " : "";
                EquipmentCondition condition = line.Missing ? EquipmentCondition.Missing : line.Condition;
                IList<string> lost = line.Missing ? new List<string>()
                    : line.Accessories.Where(a => a.Result == AccessoryResult.Missing).Select(a => a.Name).ToList();

                record.Items.Add(new ReturnItemAssessment
                {
                    EquipmentId = line.EquipmentId,
                    UnitNumber = line.UnitNumber,
                    ConditionAtReturn = condition,
                    Missing = line.Missing
                });

                var problems = new List<string>();
                if (line.Missing)
                {
                    problems.Add("Item not returned (" + (line.UnitNumber > 0 ? 1 : item.Quantity) + " unit(s)).");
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
                string detail = unit + string.Join(" ", problems);

                WorkflowData.ConditionReports.Add(new ConditionReport
                {
                    EquipmentId = line.EquipmentId,
                    CheckoutId = checkout.CheckoutId,
                    Condition = condition,
                    Notes = ("Returned. " + detail + " " + notes).Trim(),
                    ReportedAt = returnedAt
                });
                if (problems.Count > 0)
                {
                    var report = new DamageReport
                    {
                        EquipmentId = line.EquipmentId,
                        CheckoutId = checkout.CheckoutId,
                        Description = (detail + " " + notes).Trim(),
                        Status = Open,
                        Resolved = false,
                        ReportedAt = returnedAt
                    };
                    WorkflowData.DamageReports.Add(report);
                    EquipmentHistoryManager.Log(line.EquipmentId, "Damage reported", "Checkout #" + checkout.CheckoutId,
                        "Damage #" + report.DamageReportId + " • " + detail, notes);
                }

            }

            string borrower = EquipmentHistoryManager.BorrowerLabel(checkout.BorrowerId);
            foreach (var group in lines.GroupBy(line => line.EquipmentId))
            {
                var item = checkout.Items.Single(entry => entry.EquipmentId == group.Key);
                UpdateEquipment(assets[group.Key], item, group.ToList(), checkout.CheckoutId, borrower, returnedAt, notes, deferred[group.Key].Count());
            }
            record.IssueType = issues.Count == 0 ? "No issue" : string.Join(", ", issues.Distinct());
            record.MissingAccessories = string.Join("; ", missingList);
            record.ReceiptText = ReturnReceipt.BuildBody(record, checkout, lines);
            WorkflowData.Returns.Add(record);
            return checkout.PenaltyAmount;
        }

        private static void UpdateEquipment(Equipment equipment, CheckoutItem item, IList<ReturnLine> units,
            int checkoutId, string borrower, DateTime returnedAt, string notes, int deferred)
        {
            int id = equipment.EquipmentId;
            var oldStatus = equipment.Status;
            var oldCondition = equipment.Condition;
            int oldQuantity = equipment.Quantity;
            int multiplier = units[0].UnitNumber == 0 ? item.Quantity : 1;
            int lost = units.Count(u => u.Missing) * multiplier;
            int repair = units.Count(u => u.NewStatus == EquipmentStatus.UnderMaintenance) * multiplier;
            string why = "Return of checkout #" + checkoutId;
            string outcome = (units.Count * multiplier - lost - repair) + " to stock, " + repair + " for service, " + lost + " lost";
            EquipmentHistoryManager.Log(id, "Custody return", borrower, outcome, why);

            bool allLost = lost == oldQuantity;
            if (lost > 0)
            {
                var numbers = units.Where(u => u.Missing).SelectMany(u => item.StockNumbers(u.UnitNumber)).ToArray();
                if (!allLost && numbers.Length != lost)
                    throw new InvalidOperationException("Choose the permanent IDs of the missing units.");
                Repositories.UnitStock.Remove(equipment, lost, "Lost", allLost ? null : numbers);
            }
            var usable = units.Where(u => u.NewStatus == EquipmentStatus.Available).ToList();
            if (allLost) equipment.Condition = EquipmentCondition.Missing;
            else if (usable.Count > 0) equipment.Condition = usable.Max(u => u.Condition);
            else if (repair == equipment.Quantity) equipment.Condition = units.Where(u => !u.Missing).Max(u => u.Condition);

            int stillOut = deferred + WorkflowData.Checkouts.GetActive().Where(entry => entry.CheckoutId != checkoutId)
                .SelectMany(entry => entry.Items).Where(entry => entry.EquipmentId == id).Sum(entry => entry.Quantity);
            var normal = stillOut >= equipment.Quantity ? EquipmentStatus.CheckedOut : EquipmentStatus.Available;
            if (repair > 0)
            {
                string description = why + ", " + repair + " unit(s) for service. " + notes;
                var job = new MaintenanceRequest
                {
                    EquipmentId = id, AffectedUnits = repair,
                    UnitNumbers = units.Where(u => u.NewStatus == EquipmentStatus.UnderMaintenance)
                        .SelectMany(u => item.StockNumbers(u.UnitNumber)).ToArray(),
                    IssueDescription = description.Substring(0, Math.Min(1000, description.Length)),
                    EquipmentStatusBeforeMaintenance = normal,
                    Status = MaintenanceStatus.Reported, ReportedAt = returnedAt
                };
                WorkflowData.Maintenance.Add(job);
                EquipmentHistoryManager.Log(id, "Work order", "", "Reported", why + ", order #" + job.MaintenanceRequestId);
            }
            var open = WorkflowData.Maintenance.GetAll().Where(order => order.EquipmentId == id &&
                MaintenanceManager.Blocks(order, DateTime.Today)).ToList();
            bool blocked = open.Any(order => !order.AffectedUnits.HasValue) ||
                open.Sum(order => order.AffectedUnits ?? 0) >= equipment.Quantity;
            equipment.Status = allLost ? EquipmentStatus.Lost : blocked ? EquipmentStatus.UnderMaintenance : normal;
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
            return ServiceGuard.Save(() =>
            {
                var previous = WorkflowData.DamageReports.GetById(report.DamageReportId);
                string expected = report.Status == UnderReview ? Open : UnderReview;
                if (previous == null || previous.Status != expected)
                    throw new InvalidOperationException("The damage report has changed. Refresh the list.");
                WorkflowData.DamageReports.Update(report);
                string result = report.Status == Resolved ? $"{report.Status} • ₱{report.Charge:N2}" : report.Status;
                EquipmentHistoryManager.Log(report.EquipmentId, "Damage review #" + report.DamageReportId,
                    previous.Status, result, report.ResolutionNotes);
            }, "The report", out error);
        }
    }
}
