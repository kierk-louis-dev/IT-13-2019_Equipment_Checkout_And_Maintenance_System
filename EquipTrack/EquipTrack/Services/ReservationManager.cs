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
            int quantity, bool includeUnavailable)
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
                int free = commitments.FreeUnits(equipment, from, to, 0, out reason);
                if (free >= quantity || (includeUnavailable && equipment.Quantity >= quantity))
                    results.Add(new EquipmentAvailability { Equipment = equipment, FreeUnits = free, Reason = reason });
            }
            return results.OrderBy(item => item.Equipment.Name).ToList();
        }

        /// <summary>
        /// Saves a new pending request. canWaitlist is true when the only problem is that the item is booked.
        /// </summary>
        public bool Submit(Reservation reservation, out bool canWaitlist, out string error)
        {
            return Create(reservation, ReservationStatus.Pending, out canWaitlist, out error);
        }

        public bool SubmitToWaitlist(Reservation reservation, out string error)
        {
            bool unused;
            return Create(reservation, ReservationStatus.Waitlisted, out unused, out error);
        }

        private bool Create(Reservation reservation, ReservationStatus status, out bool canWaitlist, out string error)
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

                    if (status == ReservationStatus.Pending)
                    {
                        Equipment equipment = WorkflowData.Equipment.GetById(reservation.EquipmentId);
                        string reason;
                        int free = new Commitments().FreeUnits(equipment, reservation.PickupDate, reservation.ReturnDate, 0, out reason);
                        if (free < reservation.Quantity)
                        {
                            failure = reason ?? "Not enough units are free for those dates.";
                            waitlistPossible = true;
                            return;
                        }
                    }

                    reservation.Status = status;
                    reservation.CreatedAt = DateTime.Now;
                    reservation.CheckoutId = null;
                    WorkflowData.Reservations.Add(reservation);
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
            if (reservation.PickupDate.Date < DateTime.Today)
                return "The pickup date cannot be in the past.";

            Borrower borrower = WorkflowData.Borrowers.GetById(reservation.BorrowerId);
            if (borrower == null || !borrower.IsActive || !borrower.IsEligible)
                return "This borrower is not eligible to make a reservation.";

            Equipment equipment = WorkflowData.Equipment.GetById(reservation.EquipmentId);
            if (equipment == null || equipment.Status == EquipmentStatus.Retired || equipment.Status == EquipmentStatus.Lost)
                return "This equipment cannot be reserved.";
            if (reservation.Quantity < 1 || reservation.Quantity > equipment.Quantity)
                return "Quantity must be between 1 and " + equipment.Quantity + ".";

            bool duplicate = WorkflowData.Reservations.GetAll().Any(other =>
                other.BorrowerId == reservation.BorrowerId && other.EquipmentId == reservation.EquipmentId &&
                IsOpen(other.Status) && other.PickupDate.Date <= reservation.ReturnDate.Date &&
                other.ReturnDate.Date >= reservation.PickupDate.Date);
            return duplicate ? "This borrower already has a request for this item on overlapping dates." : null;
        }

        private static bool IsOpen(ReservationStatus status)
        {
            return status == ReservationStatus.Pending || status == ReservationStatus.Approved ||
                status == ReservationStatus.Waitlisted;
        }

        public bool Approve(int reservationId, out string error)
        {
            return ChangeStatus(reservationId, ReservationStatus.Approved, reservation =>
            {
                if (reservation.Status != ReservationStatus.Pending)
                    return "Only pending reservations can be approved.";
                return CheckCanHold(reservation, new Commitments());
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
                IsOpen(reservation.Status) ? null : "Only pending, approved, or waitlisted reservations can be cancelled.", out error);
        }

        public bool Waitlist(int reservationId, out string error)
        {
            return ChangeStatus(reservationId, ReservationStatus.Waitlisted, reservation =>
                reservation.Status == ReservationStatus.Pending ? null : "Only pending reservations can be waitlisted.", out error);
        }

        /// <summary>Moves a waitlisted request back to pending once its dates are free.</summary>
        public bool Promote(int reservationId, out string error)
        {
            return ChangeStatus(reservationId, ReservationStatus.Pending, reservation =>
            {
                if (reservation.Status != ReservationStatus.Waitlisted)
                    return "Only waitlisted reservations can be promoted.";

                var commitments = new Commitments();
                string problem = CheckCanHold(reservation, commitments);
                if (problem != null)
                    return problem;

                Reservation ahead = commitments.Reservations
                    .Where(other => other.Status == ReservationStatus.Waitlisted && other.EquipmentId == reservation.EquipmentId &&
                        other.ReservationId != reservation.ReservationId && other.CreatedAt < reservation.CreatedAt &&
                        other.PickupDate.Date <= reservation.ReturnDate.Date && other.ReturnDate.Date >= reservation.PickupDate.Date)
                    .OrderBy(other => other.CreatedAt)
                    .FirstOrDefault(other => CheckCanHold(other, commitments) == null);
                return ahead == null ? null : "Reservation #" + ahead.ReservationId + " is ahead in the waitlist. Promote or decline it first.";
            }, out error);
        }

        /// <summary>Waitlisted requests that could be promoted now.</summary>
        public IList<Reservation> PromotableWaitlist()
        {
            var commitments = new Commitments();
            return commitments.Reservations
                .Where(item => item.Status == ReservationStatus.Waitlisted && CheckCanHold(item, commitments) == null)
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

                    reservation.Status = newStatus;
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
        private sealed class Commitments
        {
            public readonly IList<Reservation> Reservations = WorkflowData.Reservations.GetAll().ToList();
            private readonly IList<Checkout> activeCheckouts = WorkflowData.Checkouts.GetActive();
            private readonly IList<MaintenanceRequest> maintenance = WorkflowData.Maintenance.GetAll();

            public int FreeUnits(Equipment equipment, DateTime from, DateTime to, int excludeReservationId, out string reason)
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
                var open = maintenance.Where(item => item.EquipmentId == equipment.EquipmentId && IsActiveMaintenance(item)).ToList();
                bool blocked = open.Any(item => item.Status != MaintenanceStatus.Scheduled || !item.ScheduledDate.HasValue ||
                    item.ScheduledDate.Value.Date <= DateTime.Today || item.ScheduledDate.Value.Date <= to);
                if (equipment.Status == EquipmentStatus.UnderMaintenance || blocked)
                {
                    reason = equipment.Name + " is under or scheduled for maintenance.";
                    return 0;
                }

                var spans = new List<Tuple<DateTime, DateTime, int, string>>();
                foreach (Reservation item in Reservations)
                {
                    if (item.EquipmentId == equipment.EquipmentId && item.ReservationId != excludeReservationId &&
                        (item.Status == ReservationStatus.Pending || item.Status == ReservationStatus.Approved))
                        spans.Add(Tuple.Create(item.PickupDate.Date, item.ReturnDate.Date, item.Quantity,
                            item.Status.ToString().ToLowerInvariant() + " reservation #" + item.ReservationId));
                }
                foreach (Checkout checkout in activeCheckouts)
                {
                    int units = checkout.Items.Where(item => item.EquipmentId == equipment.EquipmentId).Sum(item => item.Quantity);
                    // An overdue item is still out today.
                    DateTime end = checkout.DueDate.Date < DateTime.Today ? DateTime.Today : checkout.DueDate.Date;
                    if (units > 0)
                        spans.Add(Tuple.Create(checkout.CheckoutDate.Date, end, units, "checkout #" + checkout.CheckoutId));
                }

                var overlapping = spans.Where(span => span.Item1 <= to && span.Item2 >= from).ToList();
                int peak = 0;
                foreach (DateTime day in overlapping.Select(span => span.Item1 > from ? span.Item1 : from))
                    peak = Math.Max(peak, overlapping.Where(span => span.Item1 <= day && span.Item2 >= day).Sum(span => span.Item3));

                if (overlapping.Count > 0)
                    reason = equipment.Name + " is held by " + string.Join(", ", overlapping.Select(span => span.Item4)) + ".";
                return Math.Max(0, equipment.Quantity - peak);
            }
        }
    }
}
