using System;

namespace EquipTrack.Models
{
    public sealed class Equipment
    {
        public Equipment()
        {
            Status = EquipmentStatus.Available;
            Condition = EquipmentCondition.Good;
        }

        public int EquipmentId { get; set; }
        public string AssetTag { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public int LocationId { get; set; }
        /// <summary>Display name, filled in by the repository.</summary>
        public string Category { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal Cost { get; set; }
        public DateTime? WarrantyExpiry { get; set; }
        /// <summary>Display name, filled in by the repository.</summary>
        public string StorageLocation { get; set; }
        public EquipmentCondition Condition { get; set; }
        public EquipmentStatus Status { get; set; }
        public int Quantity { get; set; } = 1;
        public string PhotoPath { get; set; }

        // Reporting slices must never change the persisted asset or its total quantity.
        internal Equipment ForStatus(EquipmentStatus status, int units)
        {
            var copy = (Equipment)MemberwiseClone();
            copy.Status = status;
            copy.Quantity = units;
            return copy;
        }

        public bool CanBeReserved()
        {
            return Status == EquipmentStatus.Available;
        }

        public bool CanBeCheckedOut()
        {
            return Status == EquipmentStatus.Available || Status == EquipmentStatus.Reserved;
        }
    }
}
