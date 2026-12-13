using System;

namespace EquipTrack.Models
{
    public sealed class CheckoutItem
    {
        public int CheckoutItemId { get; set; }
        public int CheckoutId { get; set; }
        public int EquipmentId { get; set; }
        // Only populated on active views. The stored checkout keeps its original quantity.
        internal int[] OutstandingNumbers { get; set; }
        public int Quantity { get; set; } = 1;
        public EquipmentCondition ConditionAtCheckout { get; set; }
    }
}
