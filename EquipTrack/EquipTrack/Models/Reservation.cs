using System;

namespace EquipTrack.Models
{
    public sealed class Reservation
    {
        public int ReservationId { get; set; }
        public int EquipmentId { get; set; }
        public int BorrowerId { get; set; }
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.Confirmed;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Notes { get; set; }
        public int Quantity { get; set; } = 1;
        public int? CheckoutId { get; set; }

        public bool HasValidDates()
        {
            return PickupDate.Date <= ReturnDate.Date;
        }

        public bool Overlaps(Reservation other)
        {
            if (other == null || IsNonBlocking(Status) || IsNonBlocking(other.Status))
                return false;

            return PickupDate.Date <= other.ReturnDate.Date && ReturnDate.Date >= other.PickupDate.Date;
        }

        private static bool IsNonBlocking(ReservationStatus status)
        {
            return status == ReservationStatus.Cancelled || status == ReservationStatus.Declined || status == ReservationStatus.Waitlisted || status == ReservationStatus.Fulfilled;
        }
    }
}
