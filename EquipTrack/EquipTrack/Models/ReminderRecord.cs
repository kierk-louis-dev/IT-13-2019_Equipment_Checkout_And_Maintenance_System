using System;

namespace EquipTrack.Models
{
    public sealed class ReminderRecord
    {
        public int ReminderRecordId { get; set; }
        public int CheckoutId { get; set; }
        public DateTime SentAt { get; set; } = DateTime.Now;
        public string Note { get; set; }
        public int UserId { get; set; }
    }
}
