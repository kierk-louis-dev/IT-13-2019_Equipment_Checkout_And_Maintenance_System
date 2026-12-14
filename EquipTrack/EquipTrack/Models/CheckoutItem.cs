using System;

namespace EquipTrack.Models
{
    public sealed class CheckoutItem
    {
        // In issue order. Return assessments retain their original 1-based loan position.
        public int[] UnitNumbers { get; set; } = Array.Empty<int>();
        public int[] StockNumbers(int position = 0)
        {
            if (position > 0) return position <= UnitNumbers.Length ? new[] { UnitNumbers[position - 1] } : Array.Empty<int>();
            if (OutstandingNumbers == null) return UnitNumbers;
            return Array.ConvertAll(Array.FindAll(OutstandingNumbers, n => n <= UnitNumbers.Length), n => UnitNumbers[n - 1]);
        }

        public int CheckoutItemId { get; set; }
        public int CheckoutId { get; set; }
        public int EquipmentId { get; set; }
        // Only populated on active views. The stored checkout keeps its original quantity.
        internal int[] OutstandingNumbers { get; set; }
        public int Quantity { get; set; } = 1;
        public EquipmentCondition ConditionAtCheckout { get; set; }
    }
}
