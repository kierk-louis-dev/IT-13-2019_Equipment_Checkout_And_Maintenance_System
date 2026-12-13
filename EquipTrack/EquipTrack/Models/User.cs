using System.Xml.Serialization;

namespace EquipTrack.Models
{
    [XmlInclude(typeof(Admin))]
    [XmlInclude(typeof(Staff))]
    public abstract class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        // Set by the Admin and Staff constructors; XmlSerializer cannot handle a non-public setter.
        [XmlIgnore]
        public UserRole Role { get; protected set; }
        public bool IsActive { get; set; } = true;
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }

        public bool CanManageEquipment()
        {
            return Role == UserRole.Admin;
        }
    }
}
