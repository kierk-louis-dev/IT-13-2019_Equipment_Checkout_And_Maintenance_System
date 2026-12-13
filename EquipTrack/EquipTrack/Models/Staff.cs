namespace EquipTrack.Models
{
    public sealed class Staff : User
    {
        public override bool CanManageEquipment() => false;

        public Staff()
        {
            Role = UserRole.Staff;
        }
    }
}
