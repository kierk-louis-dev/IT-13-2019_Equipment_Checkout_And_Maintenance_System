using System;

namespace EquipTrack.Models
{
    public sealed class ConditionReport
    {
        public int ConditionReportId { get; set; }
        public int EquipmentId { get; set; }
        public int? CheckoutId { get; set; }
        public EquipmentCondition Condition { get; set; }
        public string Notes { get; set; }
        public DateTime ReportedAt { get; set; } = DateTime.Now;
    }
}
