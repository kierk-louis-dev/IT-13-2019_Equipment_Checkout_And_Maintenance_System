namespace EquipTrack.Models
{
    /// <summary>A department or class a borrower can belong to. Managed from the Categories screen.</summary>
    public sealed class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
    }
}
