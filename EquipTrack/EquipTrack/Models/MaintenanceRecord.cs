using System;

namespace EquipTrack.Models
{
    public sealed class MaintenanceRecord
    {
        public int MaintenanceRecordId { get; set; }
        public int MaintenanceRequestId { get; set; }
        public int EquipmentId { get; set; }
        public DateTime CompletedDate { get; set; }
        public string Technician { get; set; }
        public string Vendor { get; set; }
        public decimal Cost { get; set; }
        public string WorkPerformed { get; set; }
    }
}
