using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;

namespace EquipTrack.Services
{
    public sealed class CheckoutLine
    {
        public int[] UnitNumbers { get; set; }
        public int EquipmentId { get; set; }
        public int Quantity { get; set; } = 1;
        public EquipmentCondition Condition { get; set; } = EquipmentCondition.Good;
        public IList<string> Accessories { get; set; } = new List<string>();
    }

    public sealed class CheckoutManager
    {
        // CheckoutItem has no accessory field, so the issued list is kept on a condition report.
        private const string AccessoryNotePrefix = "Accessories issued: ";

        private readonly BorrowerManager borrowerManager = new BorrowerManager();
        private readonly ReservationManager reservationManager = new ReservationManager();

        public IList<Reservation> ConfirmedReservations()
        {
            return WorkflowData.Reservations.GetAll()
                .Where(item => item.Status == ReservationStatus.Confirmed && item.ReturnDate.Date >= DateTime.Today)
                .OrderBy(item => item.PickupDate)
                .ToList();
        }

        public static IList<string> SuggestedAccessories(string category)
        {
            switch ((category ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "camera": return new[] { "Battery", "Charger", "Memory card", "Lens cap", "Camera bag" };
                case "laptop": return new[] { "Charger", "Power cord", "Laptop bag" };
                case "projector": return new[] { "Power cord", "HDMI cable", "Remote", "Carrying case" };
                case "audio": return new[] { "Receiver", "Batteries", "Audio cable", "Case" };
                default: return new string[0];
            }
        }

        public static IList<string> ParseAccessories(string text)
        {
            return (text ?? string.Empty).Split(';').Select(item => item.Trim()).Where(item => item.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <summary>Accessories recorded at checkout, or null when nothing was recorded for this item.</summary>
        public IList<string> IssuedAccessories(int checkoutId, int equipmentId)
        {
            ConditionReport report = WorkflowData.ConditionReports.GetAll().FirstOrDefault(item =>
                item.CheckoutId == checkoutId && item.EquipmentId == equipmentId &&
                item.Notes != null && item.Notes.StartsWith(AccessoryNotePrefix, StringComparison.Ordinal));
            return report == null ? null : ParseAccessories(report.Notes.Substring(AccessoryNotePrefix.Length));
        }

        public bool ValidateItem(Equipment equipment, int quantity, DateTime from, DateTime to, int reservationId, out string error)
        {
            error = null;
            if (equipment == null)
                error = "The equipment could not be found.";
            else if (equipment.Status == EquipmentStatus.Retired ||
                equipment.Status == EquipmentStatus.Lost)
                error = equipment.Name + " is " + Describe(equipment.Status) + " and cannot be checked out.";
            else if (quantity < 1)
                error = "Quantity for " + equipment.Name + " must be at least 1.";
            else
            {
                string reason;
                int free = reservationManager.FreeUnits(equipment, from, to, reservationId, out reason);
                if (quantity > free)
                    error = "Only " + free + " unit(s) of " + equipment.Name + " are free until " + to.ToShortDateString() + ". " + reason;
            }
            return error == null;
        }

        private static string Describe(EquipmentStatus status)
        {
            return status == EquipmentStatus.UnderMaintenance ? "under maintenance" : status.ToString().ToLowerInvariant();
        }

        public bool Validate(int borrowerId, IList<CheckoutLine> lines, DateTime checkoutDate, DateTime dueDate,
            int? reservationId, out string error)
        {
            error = null;
            Borrower borrower = WorkflowData.Borrowers.GetById(borrowerId);
            if (Session.CurrentUserId <= 0)
                error = "Sign in again before issuing equipment.";
            else if (borrower == null)
                error = "Select a valid borrower.";
            else if (!borrowerManager.IsEligibleForCheckout(borrower))
                error = borrower.IsEligible ? "This borrower is inactive or has reached the borrowing limit."
                    : "Borrowing suspended. " + borrowerManager.StandingHistory(borrower).FirstOrDefault();
            else if (lines == null || lines.Count == 0)
                error = "Add at least one item.";
            else if (lines.Select(line => line.EquipmentId).Distinct().Count() != lines.Count)
                error = "Each item can be listed only once. Change its quantity instead.";
            else if (lines.Any(line => line.Condition == EquipmentCondition.Missing))
                error = "A missing item cannot be checked out.";
            else if (checkoutDate.Date > DateTime.Today)
                error = "The checkout date cannot be in the future. Make a reservation instead.";
            else if (dueDate.Date < checkoutDate.Date || dueDate.Date < DateTime.Today)
                error = "The due date cannot be earlier than the checkout date or today.";
            if (error != null)
                return false;

            if (reservationId.HasValue)
            {
                Reservation reservation = WorkflowData.Reservations.GetById(reservationId.Value);
                if (reservation == null || reservation.Status != ReservationStatus.Confirmed)
                    error = "That reservation is no longer confirmed.";
                else if (reservation.BorrowerId != borrowerId)
                    error = "That reservation belongs to another borrower.";
                else if (DateTime.Today < reservation.PickupDate.Date || DateTime.Today > reservation.ReturnDate.Date)
                    error = "Reservation #" + reservation.ReservationId + " can only be picked up from " +
                        reservation.PickupDate.ToShortDateString() + " to " + reservation.ReturnDate.ToShortDateString() + ".";
                else if (!lines.Any(line => line.EquipmentId == reservation.EquipmentId))
                    error = "The reserved item must be on this checkout.";
                else if (!lines.Any(line => line.EquipmentId == reservation.EquipmentId && line.Quantity == reservation.Quantity))
                    error = "Use the confirmed quantity or edit the reservation first.";
                if (error != null)
                    return false;
            }

            foreach (CheckoutLine line in lines)
            {
                if (!ValidateItem(WorkflowData.Equipment.GetById(line.EquipmentId), line.Quantity, checkoutDate, dueDate,
                    reservationId ?? 0, out error))
                    return false;
                var free = UnitTracking.Available(line.EquipmentId, dueDate).Select(u => u.Number).ToArray();
                if (free.Length < line.Quantity || (line.UnitNumbers != null &&
                    !UnitTracking.Valid(line.UnitNumbers, line.Quantity, free)))
                {
                    error = "The chosen units are unavailable. Review the physical IDs and due date.";
                    return false;
                }
            }
            return true;
        }

        public bool CompleteCheckout(int borrowerId, IList<CheckoutLine> lines, DateTime checkoutDate, DateTime dueDate,
            int? reservationId, out Checkout saved, out string error)
        {
            Checkout checkout = null;
            string failure = null;
            try
            {
                WorkflowData.RunInTransaction(() =>
                {
                    string reason;
                    if (!Validate(borrowerId, lines, checkoutDate, dueDate, reservationId, out reason))
                    {
                        failure = reason;
                        return;
                    }
                    checkout = Save(borrowerId, lines, checkoutDate, dueDate, reservationId);
                });
            }
            catch (Exception ex)
            {
                failure = "The checkout could not be saved: " + ex.Message;
            }
            saved = failure == null ? checkout : null;
            error = failure;
            return failure == null;
        }

        private static Checkout Save(int borrowerId, IList<CheckoutLine> lines, DateTime checkoutDate, DateTime dueDate,
            int? reservationId)
        {
            var checkout = new Checkout
            {
                BorrowerId = borrowerId,
                CheckoutDate = checkoutDate.Date,
                DueDate = dueDate.Date,
                IssuedByUserId = Session.CurrentUserId,
                ReservationId = reservationId,
                // The enum runs from best to worst, so Max is the worst condition issued.
                ConditionAtCheckout = lines.Max(line => line.Condition)
            };
            foreach (CheckoutLine line in lines)
                checkout.Items.Add(new CheckoutItem
                {
                    EquipmentId = line.EquipmentId,
                    Quantity = line.Quantity,
                    UnitNumbers = line.UnitNumbers?.ToArray() ?? UnitTracking.Available(line.EquipmentId, dueDate)
                        .Take(line.Quantity).Select(u => u.Number).ToArray(),
                    ConditionAtCheckout = line.Condition
                });
            WorkflowData.Checkouts.Add(checkout);
            foreach (CheckoutItem item in checkout.Items)
                item.CheckoutId = checkout.CheckoutId;

            IList<Checkout> active = WorkflowData.Checkouts.GetActive();
            foreach (CheckoutLine line in lines)
            {
                WorkflowData.ConditionReports.Add(new ConditionReport
                {
                    EquipmentId = line.EquipmentId,
                    CheckoutId = checkout.CheckoutId,
                    Condition = line.Condition,
                    Notes = AccessoryNotePrefix + string.Join("; ", line.Accessories),
                    ReportedAt = DateTime.Now
                });

                Equipment equipment = WorkflowData.Equipment.GetById(line.EquipmentId);
                EquipmentStatus oldStatus = equipment.Status;
                EquipmentCondition oldCondition = equipment.Condition;
                int unitsOut = active.SelectMany(item => item.Items)
                    .Where(item => item.EquipmentId == line.EquipmentId).Sum(item => item.Quantity);
                equipment.Status = unitsOut >= equipment.Quantity ? EquipmentStatus.CheckedOut : EquipmentStatus.Available;
                equipment.Condition = line.Condition;
                WorkflowData.Equipment.Update(equipment);

                string why = "Checkout #" + checkout.CheckoutId;
                EquipmentHistoryManager.Log(line.EquipmentId, "Custody issued", "Stock",
                    EquipmentHistoryManager.BorrowerLabel(borrowerId), why + ", " + line.Quantity + " unit(s)");
                if (oldStatus != equipment.Status)
                    EquipmentHistoryManager.Log(equipment.EquipmentId, "Status", oldStatus.ToString(), equipment.Status.ToString(), why);
                if (oldCondition != equipment.Condition)
                    EquipmentHistoryManager.Log(equipment.EquipmentId, "Condition", oldCondition.ToString(), equipment.Condition.ToString(), why);
            }

            if (reservationId.HasValue)
            {
                Reservation reservation = WorkflowData.Reservations.GetById(reservationId.Value);
                string before = EquipmentHistoryManager.Describe(reservation);
                reservation.Status = ReservationStatus.Fulfilled;
                EquipmentHistoryManager.Log(reservation.EquipmentId, "Reservation fulfilled", before,
                    EquipmentHistoryManager.Describe(reservation), "Checkout #" + checkout.CheckoutId);
                reservation.CheckoutId = checkout.CheckoutId;
                WorkflowData.Reservations.Update(reservation);
            }
            return checkout;
        }
    }
}
