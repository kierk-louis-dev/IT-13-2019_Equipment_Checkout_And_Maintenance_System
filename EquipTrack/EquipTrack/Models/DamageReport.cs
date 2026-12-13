using System;

namespace EquipTrack.Models
{
    public sealed class DamageReport
    {
        public int DamageReportId { get; set; }
        public int EquipmentId { get; set; }
        public int? CheckoutId { get; set; }
        public string Description { get; set; }
        public decimal? Charge { get; set; }
        public bool Resolved { get; set; }
        /// <summary>Open, UnderReview or Resolved.</summary>
        public string Status { get; set; } = "Open";
        public string ResolutionNotes { get; set; }
        public int? ReviewedByUserId { get; set; }
        public DateTime ReportedAt { get; set; } = DateTime.Now;
    }
}
