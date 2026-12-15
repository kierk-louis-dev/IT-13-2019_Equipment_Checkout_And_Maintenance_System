using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using EquipTrack.Services;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    /// <summary>
    /// Hands out SQL repositories when UseSqlDatabase is true and the database is ready, otherwise the XML ones.
    /// The choice is made once, on first use.
    /// </summary>
    public static class RepositoryFactory
    {
        private static readonly object sync = new object();
        private static readonly Dictionary<Type, object> instances = new Dictionary<Type, object>();
        private static bool initialized;
        private static bool usingSql;
        private static string startupWarning;

        public static bool IsUsingSql
        {
            get { Initialize(); return usingSql; }
        }

        /// <summary>A message to show once when SQL was requested but cannot be used; otherwise null.</summary>
        public static string StartupWarning
        {
            get { Initialize(); return startupWarning; }
        }

        public static IUserRepository Users => Get<IUserRepository>();
        public static IBorrowerRepository Borrowers => Get<IBorrowerRepository>();
        public static IEquipmentRepository Equipment => Get<IEquipmentRepository>();
        public static IEquipmentCategoryRepository EquipmentCategories => Get<IEquipmentCategoryRepository>();
        public static ILocationRepository Locations => Get<ILocationRepository>();
        public static IDepartmentRepository Departments => Get<IDepartmentRepository>();
        public static IReservationRepository Reservations => Get<IReservationRepository>();
        public static ICheckoutRepository Checkouts => Get<ICheckoutRepository>();
        public static IReturnRepository Returns => Get<IReturnRepository>();
        public static IConditionReportRepository ConditionReports => Get<IConditionReportRepository>();
        public static IDamageReportRepository DamageReports => Get<IDamageReportRepository>();
        public static IReminderRepository Reminders => Get<IReminderRepository>();
        public static IMaintenanceRepository Maintenance => Get<IMaintenanceRepository>();
        public static IMaintenanceRecordRepository MaintenanceRecords => Get<IMaintenanceRecordRepository>();
        public static IEquipmentHistoryRepository EquipmentHistory => Get<IEquipmentHistoryRepository>();
        public static IPolicyRepository Policy => Get<IPolicyRepository>();

        public static void RunInTransaction(Action work)
        {
            if (work == null)
                throw new ArgumentNullException(nameof(work));

            if (IsUsingSql)
            {
                SqlDb.RunInTransaction(work);
                return;
            }

            // XML path: the store snapshots its data, saves once, and restores the snapshot if work throws.
            InMemoryStore.RunInTransaction(work);
        }

        /// <summary>Removes every record, including users. Call inside RunInTransaction.</summary>
        public static void DeleteAllData()
        {
            if (IsUsingSql)
                SqlDataReset.DeleteAll();
            else
                InMemoryStore.Clear();
        }

        public static void Initialize()
        {
            lock (sync)
            {
                if (initialized)
                    return;

                if (SqlRequested())
                {
                    string problem = CheckDatabase();
                    if (problem == null)
                    {
                        RegisterSql();
                        usingSql = true;
                    }
                    else
                    {
                        startupWarning = "The SQL Server database cannot be used, so EquipTrack is using the local XML file " +
                            "instead. Changes made now will not appear in the database later." +
                            Environment.NewLine + Environment.NewLine + problem;
                    }
                }
                initialized = true;
            }
        }

        private static bool SqlRequested()
        {
            try
            {
                bool requested;
                return bool.TryParse(ConfigurationManager.AppSettings["UseSqlDatabase"], out requested) && requested;
            }
            catch (ConfigurationErrorsException ex)
            {
                startupWarning = "App.config could not be read, so the local XML file is being used. " + ex.Message;
                return false;
            }
        }

        // Returns null when the server is reachable and the tables exist.
        private static string CheckDatabase()
        {
            try
            {
                using (SqlConnection connection = SqlConnectionFactory.Open())
                using (var command = new SqlCommand(
                    "SELECT COUNT(*) FROM sys.tables WHERE COL_LENGTH('dbo.EquipmentUnit','StockState') IS NOT NULL AND COL_LENGTH('dbo.ReturnItemAssessment', 'UnitNumber') IS NOT NULL " +
                    "AND COL_LENGTH('dbo.MaintenanceRequest', 'AffectedUnits') IS NOT NULL AND COL_LENGTH('dbo.Policy', 'ReminderIntervalDays') IS NOT NULL " +
                    "AND schema_id = SCHEMA_ID(N'dbo') AND name IN (N'Users', N'Borrowers', " +
                    "N'BorrowerStandingEvent', N'Equipment', N'EquipmentCategory', N'Location', N'Department', N'Reservation', N'Checkout', N'CheckoutItem', " +
                    "N'ReturnRecord', N'ReturnItemAssessment', N'ConditionReport', N'DamageReport', N'ReminderRecord', " +
                    "N'MaintenanceRequest', N'MaintenanceRecord', N'EquipmentHistory', N'EquipmentAcquisition', N'EquipmentUnit', N'CheckoutUnit', N'MaintenanceUnit', N'Policy')", connection))
                {
                    // The department-aware schema also requires the four acquisition and unit tables.
                    return (int)command.ExecuteScalar() == 23
                        ? null
                        : "The SQL schema needs an update. Run Database\\EquipTrack.sql (see Database\\README.md).";
                }
            }
            catch (Exception ex)
            {
                return "Check that SQL Server is running, that Database\\EquipTrack.sql has been run, and that the " +
                    "connection string in App.config is correct." + Environment.NewLine + "Details: " + ex.Message;
            }
        }

        private static void RegisterSql()
        {
            instances[typeof(IUserRepository)] = new SqlUserRepository();
            instances[typeof(IBorrowerRepository)] = new SqlBorrowerRepository();
            instances[typeof(IEquipmentRepository)] = new SqlEquipmentRepository();
            instances[typeof(IEquipmentCategoryRepository)] = new SqlEquipmentCategoryRepository();
            instances[typeof(ILocationRepository)] = new SqlLocationRepository();
            instances[typeof(IDepartmentRepository)] = new SqlDepartmentRepository();
            instances[typeof(IReservationRepository)] = new SqlReservationRepository();
            instances[typeof(ICheckoutRepository)] = new SqlCheckoutRepository();
            instances[typeof(IReturnRepository)] = new SqlReturnRepository();
            instances[typeof(IConditionReportRepository)] = new SqlConditionReportRepository();
            instances[typeof(IDamageReportRepository)] = new SqlDamageReportRepository();
            instances[typeof(IReminderRepository)] = new SqlReminderRepository();
            instances[typeof(IMaintenanceRepository)] = new SqlMaintenanceRepository();
            instances[typeof(IMaintenanceRecordRepository)] = new SqlMaintenanceRecordRepository();
            instances[typeof(IEquipmentHistoryRepository)] = new SqlEquipmentHistoryRepository();
            instances[typeof(IPolicyRepository)] = new SqlPolicyRepository();
        }

        private static T Get<T>() where T : class
        {
            Initialize();
            lock (sync)
            {
                object instance;
                if (!instances.TryGetValue(typeof(T), out instance))
                {
                    instance = CreateXmlRepository(typeof(T));
                    instances[typeof(T)] = instance;
                }
                return (T)instance;
            }
        }

        // The XML classes belong to the main project. They are located by interface, so their names do not matter.
        // Each needs a parameterless constructor and must live outside this file.
        private static object CreateXmlRepository(Type contract)
        {
            Type implementation = contract.Assembly.GetTypes()
                .Where(type => type.IsClass && !type.IsAbstract && !type.ContainsGenericParameters &&
                    contract.IsAssignableFrom(type) && !typeof(SqlRepositoryBase).IsAssignableFrom(type))
                .OrderByDescending(type => type.Name.StartsWith("Xml", StringComparison.Ordinal))
                .FirstOrDefault();

            if (implementation == null)
                throw new InvalidOperationException("No local XML storage was found for " + contract.Name + ".");

            return Activator.CreateInstance(implementation, true);
        }
    }
}
