using System.Collections.Generic;
using EquipTrack.Models;

namespace EquipTrack.Repositories
{
    /// <summary>Shape of the XML data file. Public because XmlSerializer requires it.</summary>
    public sealed class StoreSnapshot
    {
        public List<User> Users { get; set; } = new List<User>();
        public List<EquipmentCategory> Categories { get; set; } = new List<EquipmentCategory>();
        public List<Location> Locations { get; set; } = new List<Location>();
        public List<Department> Departments { get; set; } = new List<Department>();
        /// <summary>False in files saved before departments existed; the default list is added once.</summary>
        public bool DepartmentsSeeded { get; set; }
        public List<Acquisition> Acquisitions { get; set; } = new List<Acquisition>();
        public List<Equipment> Equipment { get; set; } = new List<Equipment>();
        public List<Borrower> Borrowers { get; set; } = new List<Borrower>();
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();
        public List<Checkout> Checkouts { get; set; } = new List<Checkout>();
        public List<ReturnRecord> ReturnRecords { get; set; } = new List<ReturnRecord>();
        public List<ConditionReport> ConditionReports { get; set; } = new List<ConditionReport>();
        public List<DamageReport> DamageReports { get; set; } = new List<DamageReport>();
        public List<ReminderRecord> Reminders { get; set; } = new List<ReminderRecord>();
        public List<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
        public List<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
        public List<EquipmentHistory> History { get; set; } = new List<EquipmentHistory>();
        public Policy Policy { get; set; }
    }
}
