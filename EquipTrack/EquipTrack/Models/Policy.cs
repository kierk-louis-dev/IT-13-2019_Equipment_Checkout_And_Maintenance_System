namespace EquipTrack.Models
{
    public sealed class Policy
    {
        public int PolicyId { get; set; }
        public int DefaultBorrowingLimit { get; set; } = 3;
        public int DefaultLoanDays { get; set; } = 7;
        public decimal PenaltyPerDay { get; set; } = 10m;
        public int ReminderIntervalDays { get; set; } = 1;
        public int GraceDays { get; set; }
    }
}
