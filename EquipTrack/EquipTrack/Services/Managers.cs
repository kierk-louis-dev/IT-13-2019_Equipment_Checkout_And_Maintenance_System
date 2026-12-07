using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;

namespace EquipTrack.Services
{
    public static class InMemoryStore
    {
        public static readonly List<Equipment> Equipment = new List<Equipment>
        {
            new Equipment { EquipmentId = 1, AssetTag = "CAM-001", Name = "Canon EOS Camera", Category = "Camera", Brand = "Canon", Model = "EOS 90D", StorageLocation = "Media Room", Status = EquipmentStatus.Available, Condition = EquipmentCondition.Excellent },
            new Equipment { EquipmentId = 2, AssetTag = "LAP-014", Name = "Dell Latitude Laptop", Category = "Laptop", Brand = "Dell", Model = "Latitude 5420", StorageLocation = "IT Room", Status = EquipmentStatus.CheckedOut, Condition = EquipmentCondition.Good },
            new Equipment { EquipmentId = 3, AssetTag = "PRO-008", Name = "Epson Projector", Category = "Projector", Brand = "Epson", Model = "EB-X06", StorageLocation = "AV Cabinet", Status = EquipmentStatus.UnderMaintenance, Condition = EquipmentCondition.Damaged },
            new Equipment { EquipmentId = 4, AssetTag = "MIC-021", Name = "Wireless Microphone", Category = "Audio", Brand = "Shure", Model = "BLX24", StorageLocation = "Media Room", Status = EquipmentStatus.Available, Condition = EquipmentCondition.Good }
        };

        public static readonly List<Borrower> Borrowers = new List<Borrower>
        {
            new Borrower { UserId = 1, BorrowerCode = "BRW-1001", Username = "jrivera", FullName = "Jamie Rivera", DepartmentOrClass = "IT-13", ContactNumber = "0917-555-0101", BorrowingLimit = 3, IsEligible = true },
            new Borrower { UserId = 2, BorrowerCode = "BRW-1002", Username = "msantos", FullName = "Morgan Santos", DepartmentOrClass = "Media Studies", ContactNumber = "0917-555-0102", BorrowingLimit = 2, IsEligible = true },
            new Borrower { UserId = 3, BorrowerCode = "BRW-1003", Username = "lgarcia", FullName = "Lee Garcia", DepartmentOrClass = "IT-12", ContactNumber = "0917-555-0103", BorrowingLimit = 2, IsEligible = false, SuspensionReason = "Unresolved damage report" }
        };

        public static readonly List<Reservation> Reservations = new List<Reservation>
        {
            new Reservation { ReservationId = 1, EquipmentId = 1, BorrowerId = 1, PickupDate = DateTime.Today.AddDays(2), ReturnDate = DateTime.Today.AddDays(4), Status = ReservationStatus.Pending, Notes = "Class presentation" }
        };

        public static readonly List<Checkout> Checkouts = new List<Checkout>
        {
            new Checkout { CheckoutId = 1001, BorrowerId = 2, CheckoutDate = DateTime.Today.AddDays(-8), DueDate = DateTime.Today.AddDays(-1), IssuedByUserId = 1, ConditionAtCheckout = EquipmentCondition.Good }
        };
    }

    public sealed class EquipmentManager
    {
        public IList<Equipment> GetAll()
        {
            return InMemoryStore.Equipment;
        }

        public IList<Equipment> Search(string search, string category, EquipmentStatus? status)
        {
            IEnumerable<Equipment> query = InMemoryStore.Equipment;
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(item => item.AssetTag.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 || item.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            if (!string.IsNullOrWhiteSpace(category) && category != "All")
                query = query.Where(item => string.Equals(item.Category, category, StringComparison.OrdinalIgnoreCase));
            if (status.HasValue)
                query = query.Where(item => item.Status == status.Value);
            return query.ToList();
        }

        public Equipment FindByAssetTag(string assetTag)
        {
            return InMemoryStore.Equipment.FirstOrDefault(item => string.Equals(item.AssetTag, assetTag, StringComparison.OrdinalIgnoreCase));
        }

        public bool Retire(int equipmentId)
        {
            Equipment item = InMemoryStore.Equipment.FirstOrDefault(equipment => equipment.EquipmentId == equipmentId);
            if (item == null || item.Status == EquipmentStatus.CheckedOut)
                return false;
            item.Status = EquipmentStatus.Retired;
            return true;
        }
    }

    public sealed class BorrowerManager
    {
        public IList<Borrower> GetAll()
        {
            return InMemoryStore.Borrowers;
        }

        public Borrower Find(string code)
        {
            return InMemoryStore.Borrowers.FirstOrDefault(item => string.Equals(item.BorrowerCode, code, StringComparison.OrdinalIgnoreCase));
        }

        public int ActiveCheckoutCount(int borrowerId)
        {
            return InMemoryStore.Checkouts.Count(checkout => checkout.BorrowerId == borrowerId && checkout.ActualReturnDate == null);
        }

        public bool IsEligibleForCheckout(Borrower borrower)
        {
            return borrower != null && borrower.CanBorrow(ActiveCheckoutCount(borrower.UserId));
        }
    }

    public sealed class ReservationManager
    {
        private readonly EquipmentManager equipmentManager = new EquipmentManager();

        public IList<Reservation> GetAll()
        {
            return InMemoryStore.Reservations;
        }

        public bool HasConflict(Reservation candidate)
        {
            return InMemoryStore.Reservations.Any(existing => existing.EquipmentId == candidate.EquipmentId && existing.Overlaps(candidate));
        }

        public bool Submit(Reservation reservation, out string error)
        {
            error = null;
            if (reservation == null || !reservation.HasValidDates())
            {
                error = "The return date must be on or after the pickup date.";
                return false;
            }

            Equipment equipment = equipmentManager.GetAll().FirstOrDefault(item => item.EquipmentId == reservation.EquipmentId);
            if (equipment == null || !equipment.CanBeReserved())
            {
                error = "This equipment is not available for reservation.";
                return false;
            }

            if (HasConflict(reservation))
            {
                error = "The selected equipment has an overlapping reservation.";
                return false;
            }

            reservation.ReservationId = InMemoryStore.Reservations.Count == 0 ? 1 : InMemoryStore.Reservations.Max(item => item.ReservationId) + 1;
            InMemoryStore.Reservations.Add(reservation);
            return true;
        }
    }

    public sealed class CheckoutManager
    {
        private readonly BorrowerManager borrowerManager = new BorrowerManager();
        private readonly EquipmentManager equipmentManager = new EquipmentManager();

        public bool Validate(Borrower borrower, Equipment equipment, DateTime checkoutDate, DateTime dueDate, out string error)
        {
            error = null;
            if (borrower == null)
                error = "Select a valid borrower.";
            else if (!borrowerManager.IsEligibleForCheckout(borrower))
                error = "This borrower is not eligible or has reached the borrowing limit.";
            else if (equipment == null || !equipment.CanBeCheckedOut())
                error = "This equipment is not available for checkout.";
            else if (dueDate.Date < checkoutDate.Date)
                error = "The due date cannot be earlier than the checkout date.";
            return error == null;
        }

        public void Add(Checkout checkout)
        {
            checkout.CheckoutId = InMemoryStore.Checkouts.Count == 0 ? 1 : InMemoryStore.Checkouts.Max(item => item.CheckoutId) + 1;
            InMemoryStore.Checkouts.Add(checkout);
            foreach (CheckoutItem item in checkout.Items)
            {
                Equipment equipment = equipmentManager.GetAll().FirstOrDefault(entry => entry.EquipmentId == item.EquipmentId);
                if (equipment != null)
                    equipment.Status = EquipmentStatus.CheckedOut;
            }
        }
    }

    public sealed class MaintenanceManager
    {
        public bool CanStart(MaintenanceRequest request)
        {
            return request != null && request.EquipmentId > 0 && !string.IsNullOrWhiteSpace(request.IssueDescription);
        }
    }

    public sealed class ReportManager
    {
        public int CountByStatus(EquipmentStatus status)
        {
            return InMemoryStore.Equipment.Count(item => item.Status == status);
        }

        public int OverdueCheckoutCount()
        {
            return InMemoryStore.Checkouts.Count(item => item.IsOverdue());
        }

        public int PendingReservationCount()
        {
            return InMemoryStore.Reservations.Count(item => item.Status == ReservationStatus.Pending);
        }
    }
}
