namespace EquipTrack.Models
{
    public sealed class EquipmentCategory
    {
        public int EquipmentCategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
