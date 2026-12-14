using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;

namespace EquipTrack.Repositories
{
    internal sealed class XmlEquipmentCategoryRepository : XmlRepository<EquipmentCategory>, IEquipmentCategoryRepository
    {
        public XmlEquipmentCategoryRepository() : base(() => InMemoryStore.Categories, x => x.EquipmentCategoryId, (x, id) => x.EquipmentCategoryId = id) { }
    }

    internal sealed class XmlLocationRepository : XmlRepository<Location>, ILocationRepository
    {
        public XmlLocationRepository() : base(() => InMemoryStore.Locations, x => x.LocationId, (x, id) => x.LocationId = id) { }
    }

    internal sealed class XmlDepartmentRepository : XmlRepository<Department>, IDepartmentRepository
    {
        public XmlDepartmentRepository() : base(() => InMemoryStore.Departments, x => x.DepartmentId, (x, id) => x.DepartmentId = id) { }

        public void Delete(int id)
        {
            InMemoryStore.RunInTransaction(() => InMemoryStore.Departments.RemoveAll(x => x.DepartmentId == id));
        }
    }

    internal sealed class XmlReservationRepository : XmlRepository<Reservation>, IReservationRepository
    {
        public XmlReservationRepository() : base(() => InMemoryStore.Reservations, x => x.ReservationId, (x, id) => x.ReservationId = id) { }
    }

    internal sealed class XmlReturnRepository : XmlRepository<ReturnRecord>, IReturnRepository
    {
        public XmlReturnRepository() : base(() => InMemoryStore.ReturnRecords, x => x.ReturnRecordId, (x, id) => x.ReturnRecordId = id) { }
    }

    internal sealed class XmlConditionReportRepository : XmlRepository<ConditionReport>, IConditionReportRepository
    {
        public XmlConditionReportRepository() : base(() => InMemoryStore.ConditionReports, x => x.ConditionReportId, (x, id) => x.ConditionReportId = id) { }
    }

    internal sealed class XmlDamageReportRepository : XmlRepository<DamageReport>, IDamageReportRepository
    {
        public XmlDamageReportRepository() : base(() => InMemoryStore.DamageReports, x => x.DamageReportId, (x, id) => x.DamageReportId = id) { }
    }

    internal sealed class XmlReminderRepository : XmlRepository<ReminderRecord>, IReminderRepository
    {
        public XmlReminderRepository() : base(() => InMemoryStore.Reminders, x => x.ReminderRecordId, (x, id) => x.ReminderRecordId = id) { }
    }

    internal sealed class XmlMaintenanceRepository : XmlRepository<MaintenanceRequest>, IMaintenanceRepository
    {
        public XmlMaintenanceRepository() : base(() => InMemoryStore.MaintenanceRequests, x => x.MaintenanceRequestId, (x, id) => x.MaintenanceRequestId = id) { }
    }

    internal sealed class XmlMaintenanceRecordRepository : XmlRepository<MaintenanceRecord>, IMaintenanceRecordRepository
    {
        public XmlMaintenanceRecordRepository() : base(() => InMemoryStore.MaintenanceRecords, x => x.MaintenanceRecordId, (x, id) => x.MaintenanceRecordId = id) { }
    }

    internal sealed class XmlUserRepository : XmlRepository<User>, IUserRepository
    {
        public XmlUserRepository() : base(() => InMemoryStore.Users, x => x.UserId, (x, id) => x.UserId = id) { }

        public User FindByUsername(string username)
        {
            return GetAll().FirstOrDefault(x => string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase));
        }
    }

    internal sealed class XmlBorrowerRepository : XmlRepository<Borrower>, IBorrowerRepository
    {
        public XmlBorrowerRepository() : base(() => InMemoryStore.Borrowers, x => x.BorrowerId, (x, id) => x.BorrowerId = id) { }

        public void ChangeStanding(Borrower borrower, int userId, DateTime changedAt, string reason)
        {
            string entry = string.Format("{0:yyyy-MM-dd HH:mm} {1} by {2}: {3}", changedAt,
                borrower.IsEligible ? "Reinstated" : "Suspended", Services.ServiceGuard.UserName(userId), reason);
            borrower.SuspensionReason = (entry + Environment.NewLine + borrower.SuspensionReason).TrimEnd();
            Update(borrower);
        }

        public System.Collections.Generic.IList<string> StandingHistory(Borrower borrower)
        {
            return (borrower.SuspensionReason ?? "").Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        }

        public Borrower FindByCode(string borrowerCode)
        {
            return GetAll().FirstOrDefault(x => string.Equals(x.BorrowerCode, borrowerCode, StringComparison.OrdinalIgnoreCase));
        }
    }

    internal sealed class XmlEquipmentRepository : XmlRepository<Equipment>, IEquipmentRepository
    {
        public XmlEquipmentRepository() : base(() => InMemoryStore.Equipment, x => x.EquipmentId, (x, id) => x.EquipmentId = id) { }

        public Equipment FindByAssetTag(string assetTag)
        {
            return GetAll().FirstOrDefault(x => string.Equals(x.AssetTag, assetTag, StringComparison.OrdinalIgnoreCase));
        }

        protected override Equipment Fill(Equipment item)
        {
            EquipmentCategory category = InMemoryStore.Categories.FirstOrDefault(x => x.EquipmentCategoryId == item.CategoryId);
            Location location = InMemoryStore.Locations.FirstOrDefault(x => x.LocationId == item.LocationId);
            if (category != null) item.Category = category.Name;
            if (location != null) item.StorageLocation = location.Name;
            return item;
        }
    }

    internal sealed class XmlCheckoutRepository : XmlRepository<Checkout>, ICheckoutRepository
    {
        public XmlCheckoutRepository() : base(() => InMemoryStore.Checkouts, x => x.CheckoutId, (x, id) => x.CheckoutId = id) { }

        public IList<Checkout> GetActive()
        {
            return ActiveLoans.Remaining(GetAll().Where(x => !x.ActualReturnDate.HasValue).ToList(), InMemoryStore.ReturnRecords);
        }

        public override void Add(Checkout item)
        {
            InMemoryStore.RunInTransaction(() =>
            {
                int nextLine = InMemoryStore.Checkouts.SelectMany(x => x.Items).Select(x => x.CheckoutItemId).DefaultIfEmpty(0).Max();
                item.CheckoutId = InMemoryStore.Checkouts.Select(x => x.CheckoutId).DefaultIfEmpty(0).Max() + 1;
                foreach (CheckoutItem line in item.Items)
                {
                    line.CheckoutId = item.CheckoutId;
                    line.CheckoutItemId = ++nextLine;
                }
                InMemoryStore.Checkouts.Add(InMemoryStore.Clone(item));
            });
        }
    }

    internal sealed class XmlEquipmentHistoryRepository : XmlRepository<EquipmentHistory>, IEquipmentHistoryRepository
    {
        public XmlEquipmentHistoryRepository() : base(() => InMemoryStore.History, x => x.EquipmentHistoryId, (x, id) => x.EquipmentHistoryId = id) { }

        public IList<EquipmentHistory> GetByEquipment(int equipmentId)
        {
            return GetAll().Where(x => x.EquipmentId == equipmentId).OrderByDescending(x => x.ChangedAt)
                .ThenByDescending(x => x.EquipmentHistoryId).ToList();
        }
    }

    internal sealed class XmlPolicyRepository : IPolicyRepository
    {
        public Policy Get()
        {
            return InMemoryStore.Clone(InMemoryStore.Policy);
        }

        public void Save(Policy p)
        {
            InMemoryStore.RunInTransaction(() =>
            {
                p.PolicyId = 1;
                InMemoryStore.Policy = InMemoryStore.Clone(p);
            });
        }
    }
}
