using System;
using System.Collections.Generic;
using System.Linq;

namespace EquipTrack.Models
{
    public enum UserRole
    {
        Admin,
        Staff,
        Borrower
    }

    public enum EquipmentStatus
    {
        Available,
        Reserved,
        CheckedOut,
        UnderMaintenance,
        Lost,
        Retired
    }

    public enum EquipmentCondition
    {
        Excellent,
        Good,
        Fair,
        Damaged,
        Missing
    }

    public enum ReservationStatus
    {
        Pending,
        Approved,
        Declined,
        Cancelled,
        Waitlisted
    }

    public enum MaintenanceStatus
    {
        Reported,
        Scheduled,
        InProgress,
        Completed,
        Cancelled
    }

    public abstract class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public UserRole Role { get; protected set; }
        public bool IsActive { get; set; } = true;

        public bool CanManageEquipment()
        {
            return Role == UserRole.Admin;
        }
    }

    public sealed class Admin : User
    {
        public Admin()
        {
            Role = UserRole.Admin;
        }
    }

    public sealed class Staff : User
    {
        public Staff()
        {
            Role = UserRole.Staff;
        }
    }

    public sealed class Borrower : User
    {
        public Borrower()
        {
            Role = UserRole.Borrower;
            BorrowingLimit = 3;
            IsEligible = true;
        }

        public string BorrowerCode { get; set; }
        public string DepartmentOrClass { get; set; }
        public string ContactNumber { get; set; }
        public int BorrowingLimit { get; set; }
        public bool IsEligible { get; set; }
        public string SuspensionReason { get; set; }

        public bool CanBorrow(int activeCheckoutCount)
        {
            return IsActive && IsEligible && activeCheckoutCount < BorrowingLimit;
        }
    }

    public sealed class EquipmentCategory
    {
        public int EquipmentCategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public sealed class Location
    {
        public int LocationId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public sealed class Equipment
    {
        public Equipment()
        {
            Status = EquipmentStatus.Available;
            Condition = EquipmentCondition.Good;
        }

        public int EquipmentId { get; set; }
        public string AssetTag { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal Cost { get; set; }
        public DateTime? WarrantyExpiry { get; set; }
        public string StorageLocation { get; set; }
        public EquipmentCondition Condition { get; set; }
        public EquipmentStatus Status { get; set; }
        public int Quantity { get; set; } = 1;
        public string PhotoPath { get; set; }

        public bool CanBeReserved()
        {
            return Status == EquipmentStatus.Available;
        }

        public bool CanBeCheckedOut()
        {
            return Status == EquipmentStatus.Available || Status == EquipmentStatus.Reserved;
        }
    }

    public sealed class Reservation
    {
        public int ReservationId { get; set; }
        public int EquipmentId { get; set; }
        public int BorrowerId { get; set; }
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Notes { get; set; }

        public bool HasValidDates()
        {
            return PickupDate.Date <= ReturnDate.Date;
        }

        public bool Overlaps(Reservation other)
        {
            if (other == null || IsNonBlocking(Status) || IsNonBlocking(other.Status))
                return false;

            return PickupDate.Date <= other.ReturnDate.Date && ReturnDate.Date >= other.PickupDate.Date;
        }

        private static bool IsNonBlocking(ReservationStatus status)
        {
            return status == ReservationStatus.Cancelled || status == ReservationStatus.Declined || status == ReservationStatus.Waitlisted;
        }
    }

    public sealed class CheckoutItem
    {
        public int CheckoutItemId { get; set; }
        public int CheckoutId { get; set; }
        public int EquipmentId { get; set; }
        public int Quantity { get; set; } = 1;
        public EquipmentCondition ConditionAtCheckout { get; set; }
    }

    public sealed class Checkout
    {
        public int CheckoutId { get; set; }
        public int BorrowerId { get; set; }
        public DateTime CheckoutDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public int IssuedByUserId { get; set; }
        public EquipmentCondition ConditionAtCheckout { get; set; }
        public List<CheckoutItem> Items { get; } = new List<CheckoutItem>();

        public bool IsOverdue(DateTime? asOf = null)
        {
            DateTime comparisonDate = ActualReturnDate ?? asOf ?? DateTime.Today;
            return ActualReturnDate == null && comparisonDate.Date > DueDate.Date;
        }

        public int OverdueDays(DateTime? asOf = null)
        {
            if (!IsOverdue(asOf))
                return 0;

            return ((asOf ?? DateTime.Today).Date - DueDate.Date).Days;
        }
    }

    public sealed class ReturnRecord
    {
        public int ReturnRecordId { get; set; }
        public int CheckoutId { get; set; }
        public DateTime ReturnedAt { get; set; } = DateTime.Now;
        public EquipmentCondition ReturnedCondition { get; set; }
        public string IssueType { get; set; }
        public string MissingAccessories { get; set; }
        public string Notes { get; set; }
        public string PhotoPath { get; set; }
        public bool RequiresMaintenance { get; set; }
        public List<ReturnItemAssessment> Items { get; set; } = new List<ReturnItemAssessment>();
    }

    public sealed class ReturnItemAssessment
    {
        public int EquipmentId { get; set; }
        public EquipmentCondition ConditionAtReturn { get; set; }
        public bool Missing { get; set; }
    }

    public sealed class ConditionReport
    {
        public int ConditionReportId { get; set; }
        public int EquipmentId { get; set; }
        public int? CheckoutId { get; set; }
        public EquipmentCondition Condition { get; set; }
        public string Notes { get; set; }
        public DateTime ReportedAt { get; set; } = DateTime.Now;
    }

    public sealed class DamageReport
    {
        public int DamageReportId { get; set; }
        public int EquipmentId { get; set; }
        public int? CheckoutId { get; set; }
        public string Description { get; set; }
        public decimal? Charge { get; set; }
        public bool Resolved { get; set; }
        public DateTime ReportedAt { get; set; } = DateTime.Now;
    }

    public class MaintenanceRequest
    {
        public int MaintenanceRequestId { get; set; }
        public int EquipmentId { get; set; }
        public string IssueDescription { get; set; }
        public string AssignedTechnician { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public decimal Cost { get; set; }
        public string WorkPerformed { get; set; }
        public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Reported;
        public EquipmentStatus? EquipmentStatusBeforeMaintenance { get; set; }
        public DateTime ReportedAt { get; set; } = DateTime.Now;
    }

    public sealed class MaintenanceRecord : MaintenanceRequest
    {
    }
}
