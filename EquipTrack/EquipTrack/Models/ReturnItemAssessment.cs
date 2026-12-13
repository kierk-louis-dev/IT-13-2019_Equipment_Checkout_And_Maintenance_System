namespace EquipTrack.Models
{
    public sealed class ReturnItemAssessment
    {
        // Zero denotes an older whole-line assessment.
        public int UnitNumber { get; set; }
        public int EquipmentId { get; set; }
        public EquipmentCondition ConditionAtReturn { get; set; }
        public bool Missing { get; set; }
    }
}
