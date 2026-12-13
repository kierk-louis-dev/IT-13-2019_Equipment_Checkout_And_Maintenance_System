namespace EquipTrack.Models
{
    public sealed class Staff : User
    {
        public Staff()
        {
            Role = UserRole.Staff;
        }
    }
}
