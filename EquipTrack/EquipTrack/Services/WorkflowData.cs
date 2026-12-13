using System;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    /// <summary>
    /// The only place the reservation, checkout and return code touches RepositoryFactory.
    /// If a factory property has a different name in the main project, fix it here.
    /// </summary>
    internal static class WorkflowData
    {
        public static IUserRepository Users => RepositoryFactory.Users;
        public static IBorrowerRepository Borrowers => RepositoryFactory.Borrowers;
        public static IEquipmentRepository Equipment => RepositoryFactory.Equipment;
        public static IEquipmentCategoryRepository Categories => RepositoryFactory.EquipmentCategories;
        public static ILocationRepository Locations => RepositoryFactory.Locations;
        public static IReservationRepository Reservations => RepositoryFactory.Reservations;
        public static ICheckoutRepository Checkouts => RepositoryFactory.Checkouts;
        public static IReturnRepository Returns => RepositoryFactory.Returns;
        public static IConditionReportRepository ConditionReports => RepositoryFactory.ConditionReports;
        public static IDamageReportRepository DamageReports => RepositoryFactory.DamageReports;
        public static IReminderRepository Reminders => RepositoryFactory.Reminders;
        public static IMaintenanceRepository Maintenance => RepositoryFactory.Maintenance;
        public static IPolicyRepository Policies => RepositoryFactory.Policy;

        public static void RunInTransaction(Action work)
        {
            RepositoryFactory.RunInTransaction(work);
        }

        public static Policy CurrentPolicy()
        {
            return Policies.Get() ?? new Policy { DefaultBorrowingLimit = 3, DefaultLoanDays = 7, PenaltyPerDay = 0m, GraceDays = 0 };
        }
    }
}
