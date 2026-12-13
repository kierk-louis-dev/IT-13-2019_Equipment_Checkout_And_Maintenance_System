namespace EquipTrack.Models
{
    public sealed class ReturnItemAssessment
    {
        public int EquipmentId { get; set; }
        public EquipmentCondition ConditionAtReturn { get; set; }
        public bool Missing { get; set; }
    }
}
