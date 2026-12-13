namespace EquipTrack.Models
{
    public enum UserRole { Admin, Staff }

    public enum EquipmentStatus { Available, Reserved, CheckedOut, UnderMaintenance, Lost, Retired }

    public enum EquipmentCondition { Excellent, Good, Fair, Damaged, Missing }

    public enum ReservationStatus { Pending, [System.Xml.Serialization.XmlEnum("Approved")] Confirmed, Declined, Cancelled, Waitlisted, Fulfilled }

    public enum MaintenanceStatus { Reported, Scheduled, InProgress, Completed, Cancelled }
}
