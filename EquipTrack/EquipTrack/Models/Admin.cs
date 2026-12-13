namespace EquipTrack.Models
{
    public sealed class Admin : User
    {
        public override bool CanManageEquipment() => true;

        public Admin()
        {
            Role = UserRole.Admin;
        }
    }
}
