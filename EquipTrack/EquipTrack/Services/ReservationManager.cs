using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;

namespace EquipTrack.Services
{
    public sealed class EquipmentAvailability
    {
        public Equipment Equipment { get; set; }
        public int FreeUnits { get; set; }
        public int Borrowed { get; set; }
        public int Reserved { get; set; }
        public int Maintenance { get; set; }
        public string Reason { get; set; }
    }

    public sealed class ReservationManager
    {
        public IList<Reservation> GetAll()
        {
            return WorkflowData.Reservations.GetAll();
        }

        public static bool IsActiveMaintenance(MaintenanceRequest request)
        {
            return request.Status != MaintenanceStatus.Completed && request.Status != MaintenanceStatus.Cancelled;
        }

        /// <summary>Units of an item that are not committed on any day from <paramref name="from"/> to <paramref name="to"/>.</summary>
        public int FreeUnits(Equipment equipment, DateTime from, DateTime to, int excludeReservationId, out string reason)
        {
            return new Commitments().FreeUnits(equipment, from, to, excludeReservationId, out reason);
        }

        public IList<EquipmentAvailability> Search(int? categoryId, int? locationId, DateTime from, DateTime to,
            int quantity, bool includeUnavailable, int excludeReservationId = 0)
        {
            var results = new List<EquipmentAvailability>();
            if (to.Date < from.Date)
                return results;

            EquipmentCategory category = categoryId.HasValue ? WorkflowData.Categories.GetById(categoryId.Value) : null;
            var location = locationId.HasValue ? WorkflowData.Locations.GetById(locationId.Value) : null;
            var commitments = new Commitments();

            foreach (Equipment equipment in WorkflowData.Equipment.GetAll())
            {
                if (equipment.Status == EquipmentStatus.Retired || equipment.Status == EquipmentStatus.Lost)
                    continue;
                // The name comparison covers records saved before category and location ids existed.
                if (category != null && equipment.CategoryId != category.EquipmentCategoryId &&
                    !(equipment.CategoryId == 0 && string.Equals(equipment.Category, category.Name, StringComparison.OrdinalIgnoreCase)))
                    continue;
                if (location != null && equipment.LocationId != location.LocationId &&
                    !(equipment.LocationId == 0 && string.Equals(equipment.StorageLocation, location.Name, StringComparison.OrdinalIgnoreCase)))
                    continue;

                string reason;
                var result = new EquipmentAvailability { Equipment = equipment };
                int free = commitments.FreeUnits(equipment, from, to, excludeReservationId, out reason, result);
                result.FreeUnits = free;
                result.Reason = reason;
                if (free >= quantity || (includeUnavailable && equipment.Quantity >= quantity))
                    results.Add(result);
            }
            return results.OrderBy(item => item.Equipment.Name).ToList();
        }

        // Only confirmed bookings can be edited. Waitlist promotion follows queue order.
        public bool Save(Reservation reservation, bool waitlist, out bool canWaitlist, out string error)
        {
            bool waitlistPossible = false;
            string failure = null;
            try
            {
                WorkflowData.RunInTransaction(() =>
                {
                    failure = ValidateRequest(reservation);
                    if (failure != null)
                        return;

                    Reservation existing = null;
                    if (reservation.ReservationId != 0)
                    {
                        existing = WorkflowData.Reservations.GetById(reservation.ReservationId);
                        if (existing == null || existing.Status != ReservationStatus.Confirmed || waitlist)
                        {
                            failure = "Only confirmed reservations can be edited. Refresh the list and try again.";
                            return;
                        }
                    }

                    var commitments = new Commitments();
                    failure = CheckCanHold(reservation, commitments);
                    bool needsNewSlot = existing == null || existing.EquipmentId != reservation.EquipmentId ||
                        existing.BorrowerId != reservation.BorrowerId || existing.Quantity < reservation.Quantity ||
                        existing.PickupDate > reservation.PickupDate || existing.ReturnDate < reservation.ReturnDate;
                    if (failure == null && needsNewSlot && commitments.Reservations.Any(other =>
                        other.Status == ReservationStatus.Waitlisted && other.EquipmentId == reservation.EquipmentId &&
                        other.PickupDate.Date <= reservation.ReturnDate.Date && other.ReturnDate.Date >= reservation.PickupDate.Date &&
                        CheckCanHold(other, commitments) == null))
                        failure = "A waitlisted borrower is ready for these dates. Process the waitlist first.";

                    if (failure != null && !waitlist)
                    {
                        waitlistPossible = existing == null;
                        return;
                    }
                    if (failure == null && waitlist)
                    {
                        failure = "Equipment is now available. Confirm the reservation instead.";
                        return;
                    }

                    failure = null;
                    string before = EquipmentHistoryManager.Describe(existing);
                    // New requests start as Pending; an edit keeps the booking Confirmed.
                    reservation.Status = waitlist ? ReservationStatus.Waitlisted
                        : existing == null ? ReservationStatus.Pending : ReservationStatus.Confirmed;
                    reservation.CreatedAt = existing?.CreatedAt ?? DateTime.Now;
                    reservation.CheckoutId = null;
                    if (existing == null)
                        WorkflowData.Reservations.Add(reservation);
                    else
                        WorkflowData.Reservations.Update(reservation);
                    string after = EquipmentHistoryManager.Describe(reservation);
                    string action = existing == null ? "Reservation created" : "Reservation edited";
                    EquipmentHistoryManager.Log(reservation.EquipmentId, action, before, after, reservation.Notes);
                    if (existing != null && existing.EquipmentId != reservation.EquipmentId)
                        EquipmentHistoryManager.Log(existing.EquipmentId, action, before, after, "Moved to another asset");
                });
            }
            catch (Exception ex)
            {
                failure = "The reservation could not be saved: " + ex.Message;
            }
            canWaitlist = waitlistPossible;
            error = failure;
            return failure == null;
        }

        private string ValidateRequest(Reservation reservation)
        {
            if (reservation == null)
                return "Enter the reservation details.";
            if (reservation.ReturnDate.Date < reservation.PickupDate.Date)
                return "The return date must be on or after the pickup date.";
            if (reservation.PickupDate.Date < DateTime.Today && (reservation.ReservationId == 0 ||
                WorkflowData.Reservations.GetById(reservation.ReservationId)?.PickupDate.Date != reservation.PickupDate.Date))
                return "The pickup date cannot be in the past.";
            if (reservation.ReturnDate.Date < DateTime.Today)
                return "The reservation has already expired.";

            Borrower borrower = WorkflowData.Borrowers.GetById(reservation.BorrowerId);
            if (borrower == null || !borrower.IsActive || !borrower.IsEligible)
                return "This borrower is not eligible to make a reservation.";

            Equipment equipment = WorkflowData.Equipment.GetById(reservation.EquipmentId);
            if (equipment == null || equipment.Status == EquipmentStatus.Retired || equipment.Status == EquipmentStatus.Lost)
                return "This equipment cannot be reserved.";
            if (reservation.Quantity < 1 || reservation.Quantity > equipment.Quantity)
                return "Quantity must be between 1 and " + equipment.Quantity + ".";

            bool duplicate = WorkflowData.Reservations.GetAll().Any(other =>
                other.ReservationId != reservation.ReservationId && other.BorrowerId == reservation.BorrowerId && other.EquipmentId == reservation.EquipmentId &&
                IsOpen(other.Status) && other.PickupDate.Date <= reservation.ReturnDate.Date &&
                other.ReturnDate.Date >= reservation.PickupDate.Date);
            return duplicate ? "This borrower already has a request for this item on overlapping dates." : null;
        }

        private static bool IsOpen(ReservationStatus status)
        {
            return status == ReservationStatus.Pending || status == ReservationStatus.Confirmed ||
                status == ReservationStatus.Waitlisted;
        }

        /// <summary>Confirms a pending request, or a waitlisted one that is first in line and whose dates are free.</summary>
        public bool Confirm(int reservationId, out string error)
        {
            return ChangeStatus(reservationId, ReservationStatus.Confirmed, reservation =>
            {
                if (reservation.Status != ReservationStatus.Pending && reservation.Status != ReservationStatus.Waitlisted)
                    return "Only pending or waitlisted reservations can be confirmed.";

                var commitments = new Commitments();
                string problem = CheckCanHold(reservation, commitments);
                if (problem != null || reservation.Status == ReservationStatus.Pending)
                    return problem;

                Reservation ahead = FirstInLine(reservation, commitments);
                return ahead == null ? null : "Reservation #" + ahead.ReservationId + " is ahead in the waitlist. Confirm or decline it first.";
            }, out error);
        }

        private static Reservation FirstInLine(Reservation reservation, Commitments commitments)
        {
            return commitments.Reservations
                    .Where(other => other.Status == ReservationStatus.Waitlisted && other.EquipmentId == reservation.EquipmentId &&
                        other.ReservationId != reservation.ReservationId && (other.CreatedAt < reservation.CreatedAt ||
                            (other.CreatedAt == reservation.CreatedAt && other.ReservationId < reservation.ReservationId)) &&
                        other.PickupDate.Date <= reservation.ReturnDate.Date && other.ReturnDate.Date >= reservation.PickupDate.Date)
                    .OrderBy(other => other.CreatedAt)
                    .ThenBy(other => other.ReservationId)
                    .FirstOrDefault(other => CheckCanHold(other, commitments) == null);
        }

        /// <summary>
        /// Moves a reservation to any status the staff can set by hand. Fulfilled is excluded because it is
        /// set automatically when the reservation is checked out. Statuses that hold equipment re-check availability.
        /// </summary>
        public bool SetStatus(int reservationId, ReservationStatus target, out string error)
        {
            return ChangeStatus(reservationId, target, reservation =>
            {
                ReservationStatus current = reservation.Status;
                if (current == ReservationStatus.Fulfilled)
                    return "Fulfilled reservations were already picked up and cannot be changed.";
                if (target == ReservationStatus.Fulfilled)
                    return "A reservation becomes Fulfilled automatically when it is checked out.";
                if (target == current)
                    return "This reservation is already " + current + ".";
                if (!IsOpen(current) && !IsOpen(target))
                    return "A " + current + " reservation can only be reopened as Pending, Confirmed or Waitlisted.";

                if (!IsOpen(current))
                {
                    string invalid = ValidateRequest(reservation);
                    if (invalid != null)
                        return invalid;
                }

                if (target == ReservationStatus.Pending || target == ReservationStatus.Confirmed)
                {
                    bool alreadyHolding = current == ReservationStatus.Pending || current == ReservationStatus.Confirmed;
                    var commitments = new Commitments();
                    if (!alreadyHolding || target == ReservationStatus.Confirmed)
                    {
                        string problem = CheckCanHold(reservation, commitments);
                        if (problem != null)
                            return problem;
                    }
                    if (current == ReservationStatus.Waitlisted)
                    {
                        Reservation ahead = FirstInLine(reservation, commitments);
                        if (ahead != null)
                            return "Reservation #" + ahead.ReservationId + " is ahead in the waitlist. Confirm or decline it first.";
                    }
                }
                return null;
            }, out error);
        }

        public bool Decline(int reservationId, out string error)
        {
            return ChangeStatus(reservationId, ReservationStatus.Declined, reservation =>
                reservation.Status == ReservationStatus.Pending || reservation.Status == ReservationStatus.Waitlisted
                    ? null : "Only pending or waitlisted reservations can be declined.", out error);
        }

        public bool Cancel(int reservationId, out string error)
        {
            return ChangeStatus(reservationId, ReservationStatus.Cancelled, reservation =>
                IsOpen(reservation.Status) ? null : "Only pending, confirmed, or waitlisted reservations can be cancelled.", out error);
        }

        /// <summary>Waitlisted requests that could be confirmed now.</summary>
        public IList<Reservation> PromotableWaitlist()
        {
            var commitments = new Commitments();
            return commitments.Reservations
                .Where(item => item.Status == ReservationStatus.Waitlisted && CheckCanHold(item, commitments) == null &&
                    FirstInLine(item, commitments) == null)
                .OrderBy(item => item.CreatedAt)
                .ToList();
        }

        private static string CheckCanHold(Reservation reservation, Commitments commitments)
        {
            if (reservation.ReturnDate.Date < DateTime.Today)
                return "These reservation dates have already passed.";

            Borrower borrower = WorkflowData.Borrowers.GetById(reservation.BorrowerId);
            if (borrower == null || !borrower.IsActive || !borrower.IsEligible)
                return "This borrower is no longer eligible.";

            Equipment equipment = WorkflowData.Equipment.GetById(reservation.EquipmentId);
            if (equipment == null)
                return "The equipment could not be found.";

            DateTime from = reservation.PickupDate.Date < DateTime.Today ? DateTime.Today : reservation.PickupDate.Date;
            string reason;
            int free = commitments.FreeUnits(equipment, from, reservation.ReturnDate, reservation.ReservationId, out reason);
            return free >= reservation.Quantity ? null : reason ?? "Not enough units are free for those dates.";
        }

        private bool ChangeStatus(int reservationId, ReservationStatus newStatus, Func<Reservation, string> check, out string error)
        {
            string failure = null;
            try
            {
                WorkflowData.RunInTransaction(() =>
                {
                    Reservation reservation = WorkflowData.Reservations.GetById(reservationId);
                    failure = reservation == null ? "Select an existing reservation." : check(reservation);
                    if (failure != null)
                        return;

                    string before = EquipmentHistoryManager.Describe(reservation);
                    reservation.Status = newStatus;
                    EquipmentHistoryManager.Log(reservation.EquipmentId, "Reservation " + newStatus, before,
                        EquipmentHistoryManager.Describe(reservation), "Reservation #" + reservationId);
                    WorkflowData.Reservations.Update(reservation);
                    if (newStatus == ReservationStatus.Cancelled || newStatus == ReservationStatus.Declined)
                        ReleaseLegacyHold(reservation);
                });
            }
            catch (Exception ex)
            {
                failure = "The reservation could not be updated: " + ex.Message;
            }
            error = failure;
            return failure == null;
        }

        // The previous version marked items Reserved on approval. Clear that flag when such a request ends.
        private static void ReleaseLegacyHold(Reservation reservation)
        {
            Equipment equipment = WorkflowData.Equipment.GetById(reservation.EquipmentId);
            if (equipment == null || equipment.Status != EquipmentStatus.Reserved)
                return;

            equipment.Status = EquipmentStatus.Available;
            WorkflowData.Equipment.Update(equipment);
            EquipmentHistoryManager.Log(equipment.EquipmentId, "Status", EquipmentStatus.Reserved.ToString(),
                EquipmentStatus.Available.ToString(), "Reservation #" + reservation.ReservationId + " closed.");
        }

        /// <summary>Everything that can occupy an item, loaded once per operation.</summary>
        internal static IEnumerable<Equipment> InventoryToday(IEnumerable<Equipment> assets)
        {
            var commitments = new Commitments();
            DateTime today = DateTime.Today;
            foreach (Equipment asset in assets)
                foreach (Equipment part in commitments.Split(asset, today))
                    yield return part;
        }

        private sealed class Commitments
        {
            public readonly IList<Reservation> Reservations = WorkflowData.Reservations.GetAll().ToList();
            private readonly IList<Checkout> activeCheckouts = WorkflowData.Checkouts.GetActive();
            private readonly IList<MaintenanceRequest> maintenance = WorkflowData.Maintenance.GetAll();

            // Physical custody takes priority if an overdue loan conflicts with a booking.
            public IEnumerable<Equipment> Split(Equipment asset, DateTime day)
            {
                if (asset.Status == EquipmentStatus.Retired || asset.Status == EquipmentStatus.Lost)
                {
                    yield return asset;
                    yield break;
                }

                int issued = activeCheckouts.SelectMany(c => c.Items)
                    .Where(line => line.EquipmentId == asset.EquipmentId).Sum(line => line.Quantity);
                issued = Math.Min(issued, asset.Quantity);
                if (issued > 0)
                    yield return asset.ForStatus(EquipmentStatus.CheckedOut, issued);

                int remaining = asset.Quantity - issued;
                if (remaining == 0) yield break;
                int held = Math.Min(remaining, MaintenanceUnits(asset, day));
                if (held > 0)
                {
                    yield return asset.ForStatus(EquipmentStatus.UnderMaintenance, held);
                    remaining -= held;
                    if (remaining == 0) yield break;
                }

                int free = Math.Min(remaining, FreeUnits(asset, day, day, 0, out _));
                if (remaining > free)
                    yield return asset.ForStatus(EquipmentStatus.Reserved, remaining - free);
                if (free > 0)
                    yield return asset.ForStatus(EquipmentStatus.Available, free);
            }

            private int MaintenanceUnits(Equipment asset, DateTime through)
            {
                var open = maintenance.Where(order => order.EquipmentId == asset.EquipmentId &&
                    IsActiveMaintenance(order)).ToList();
                if (open.Count == 0)
                    return asset.Status == EquipmentStatus.UnderMaintenance ? asset.Quantity : 0;

                var blocking = open.Where(order => MaintenanceManager.Blocks(order, through)).ToList();
                if (blocking.Any(order => !order.AffectedUnits.HasValue)) return asset.Quantity;
                return Math.Min(asset.Quantity, blocking.SelectMany(order => order.UnitNumbers).Distinct().Count() +
                    blocking.Where(order => order.UnitNumbers.Length == 0).Sum(order => order.AffectedUnits.Value));
            }

            public int FreeUnits(Equipment equipment, DateTime from, DateTime to, int excludeReservationId, out string reason,
                EquipmentAvailability breakdown = null)
            {
                reason = null;
                from = from.Date;
                to = to.Date;
                if (equipment.Status == EquipmentStatus.Retired || equipment.Status == EquipmentStatus.Lost)
                {
                    reason = equipment.Name + " is " + equipment.Status.ToString().ToLowerInvariant() + ".";
                    return 0;
                }

                // Maintenance has no end date, so it blocks from its start onward.
                int held = MaintenanceUnits(equipment, to);
                if (breakdown != null) breakdown.Maintenance = held;
                if (held >= equipment.Quantity && breakdown == null)
                {
                    reason = equipment.Name + " is under or scheduled for maintenance.";
                    return 0;
                }

                var spans = new List<Tuple<DateTime, DateTime, int, string, bool>>();
                foreach (Reservation item in Reservations)
                {
                    if (item.EquipmentId == equipment.EquipmentId && item.ReservationId != excludeReservationId &&
                        (item.Status == ReservationStatus.Pending || item.Status == ReservationStatus.Confirmed))
                        spans.Add(Tuple.Create(item.PickupDate.Date, item.ReturnDate.Date, item.Quantity,
                            item.Status.ToString().ToLowerInvariant() + " reservation #" + item.ReservationId, false));
                }
                foreach (Checkout checkout in activeCheckouts)
                {
                    int units = checkout.Items.Where(item => item.EquipmentId == equipment.EquipmentId).Sum(item => item.Quantity);
                    // An overdue item is still out today.
                    DateTime end = checkout.DueDate.Date < DateTime.Today ? DateTime.Today : checkout.DueDate.Date;
                    if (units > 0)
                        spans.Add(Tuple.Create(checkout.CheckoutDate.Date, end, units, "checkout #" + checkout.CheckoutId, true));
                }

                var overlapping = spans.Where(span => span.Item1 <= to && span.Item2 >= from).ToList();
                int peak = 0;
                // Use the same day for both counts, even if a later booking replaces a loan.
                foreach (DateTime day in overlapping.Select(span => span.Item1 > from ? span.Item1 : from).Distinct().OrderBy(d => d))
                {
                    var onDay = overlapping.Where(span => span.Item1 <= day && span.Item2 >= day).ToList();
                    int committed = onDay.Sum(span => span.Item3);
                    if (committed <= peak) continue;
                    peak = committed;
                    if (breakdown != null)
                    {
                        breakdown.Borrowed = onDay.Where(span => span.Item5).Sum(span => span.Item3);
                        breakdown.Reserved = peak - breakdown.Borrowed;
                    }
                }

                if (held >= equipment.Quantity)
                    reason = equipment.Name + " is under or scheduled for maintenance.";
                else if (overlapping.Count > 0)
                    reason = equipment.Name + " is held by " + string.Join(", ", overlapping.Select(span => span.Item4)) + ".";
                return Math.Max(0, equipment.Quantity - held - peak);
            }
        }
    }
}
