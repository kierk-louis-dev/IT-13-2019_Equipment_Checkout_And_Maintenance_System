namespace EquipTrack.Models
{
    public sealed class Admin : User
    {
        public Admin()
        {
            Role = UserRole.Admin;
        }
    }
}
