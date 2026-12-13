using System;
using System.Collections.Generic;

namespace EquipTrack.Models
{
    public sealed class Checkout
    {
        public int CheckoutId { get; set; }
        public int BorrowerId { get; set; }
        public DateTime CheckoutDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public int IssuedByUserId { get; set; }
        public EquipmentCondition ConditionAtCheckout { get; set; }
        public int? ReservationId { get; set; }
        public decimal PenaltyAmount { get; set; }
        public List<CheckoutItem> Items { get; } = new List<CheckoutItem>();

        public bool IsOverdue(DateTime? asOf = null)
        {
            DateTime comparisonDate = ActualReturnDate ?? asOf ?? DateTime.Today;
            return ActualReturnDate == null && comparisonDate.Date > DueDate.Date;
        }

        public int OverdueDays(DateTime? asOf = null)
        {
            if (!IsOverdue(asOf))
                return 0;

            return ((asOf ?? DateTime.Today).Date - DueDate.Date).Days;
        }
    }
}
