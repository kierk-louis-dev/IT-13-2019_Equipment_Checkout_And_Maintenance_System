using System;

namespace EquipTrack.Models
{
    public sealed class Borrower
    {
        public Borrower()
        {
            BorrowingLimit = 3;
            IsActive = true;
            IsEligible = true;
        }

        public int BorrowerId { get; set; }
        public string BorrowerCode { get; set; }
        public string FullName { get; set; }
        public string DepartmentOrClass { get; set; }
        public string ContactNumber { get; set; }
        public int BorrowingLimit { get; set; }
        public bool IsActive { get; set; }
        public bool IsEligible { get; set; }
        public string SuspensionReason { get; set; }
        public DateTime? SuspendedAt { get; set; }
        public int? SuspendedByUserId { get; set; }

        public bool CanBorrow(int activeCheckoutCount)
        {
            return IsActive && IsEligible && (BorrowingLimit == 0 || activeCheckoutCount < BorrowingLimit);
        }
    }
}
