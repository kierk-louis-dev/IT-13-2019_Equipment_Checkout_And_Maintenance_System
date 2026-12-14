using System;

namespace EquipTrack.Models
{
    public sealed class Acquisition
    {
        public int AcquisitionId { get; set; }
        public int EquipmentId { get; set; }
        public int FirstUnit { get; set; }
        public int Quantity { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? WarrantyExpiry { get; set; }
        public decimal? UnitCost { get; set; }
        public string Supplier { get; set; }
        public string Receipt { get; set; }
        public string ReceivedAt { get; set; }
        public bool OpeningBalance { get; set; }
        public bool IsCorrection { get; set; }
        public string[] States { get; set; }
        public string[] Serials { get; set; }
        public string BatchCode => $"BAT-{AcquisitionId:D4}";
    }
}
