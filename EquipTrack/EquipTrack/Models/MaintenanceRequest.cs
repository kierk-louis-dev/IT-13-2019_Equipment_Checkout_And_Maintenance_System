using System;

namespace EquipTrack.Models
{
    public sealed class MaintenanceRequest
    {
        public int MaintenanceRequestId { get; set; }
        public int[] UnitNumbers { get; set; } = Array.Empty<int>();
        public bool BlocksFromSchedule { get; set; }
        // Null means the order covers the whole asset.
        public int? AffectedUnits { get; set; }
        public int EquipmentId { get; set; }
        public string IssueDescription { get; set; }
        public string AssignedTechnician { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public decimal Cost { get; set; }
        public string Vendor { get; set; }
        public string WorkPerformed { get; set; }
        public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Reported;
        public EquipmentStatus? EquipmentStatusBeforeMaintenance { get; set; }
        public DateTime ReportedAt { get; set; } = DateTime.Now;
    }
}
