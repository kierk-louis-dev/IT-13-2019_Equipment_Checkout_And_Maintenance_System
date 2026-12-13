using System;

namespace EquipTrack.Models
{
    public sealed class EquipmentHistory
    {
        public int EquipmentHistoryId { get; set; }
        public int EquipmentId { get; set; }
        public string ChangeType { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string Reason { get; set; }
        public int UserId { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.Now;
    }
}
