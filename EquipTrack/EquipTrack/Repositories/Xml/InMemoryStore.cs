using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack.Repositories
{
    /// <summary>Data behind the XML repositories. Nothing outside Repositories should read the lists.</summary>
    internal static class InMemoryStore
    {
        private static StoreSnapshot data;
        private static int transactionDepth;

        public static List<User> Users => data.Users;
        public static List<EquipmentCategory> Categories => data.Categories;
        public static List<Location> Locations => data.Locations;
        public static List<Department> Departments => data.Departments;
        public static List<Acquisition> Acquisitions => data.Acquisitions;
        public static List<Equipment> Equipment => data.Equipment;
        public static List<Borrower> Borrowers => data.Borrowers;
        public static List<Reservation> Reservations => data.Reservations;
        public static List<Checkout> Checkouts => data.Checkouts;
        public static List<ReturnRecord> ReturnRecords => data.ReturnRecords;
        public static List<ConditionReport> ConditionReports => data.ConditionReports;
        public static List<DamageReport> DamageReports => data.DamageReports;
        public static List<ReminderRecord> Reminders => data.Reminders;
        public static List<MaintenanceRequest> MaintenanceRequests => data.MaintenanceRequests;
        public static List<MaintenanceRecord> MaintenanceRecords => data.MaintenanceRecords;
        public static List<EquipmentHistory> History => data.History;
        public static Policy Policy
        {
            get { return data.Policy; }
            set { data.Policy = value; }
        }

        public static string StartupLoadError { get; private set; }

        private static readonly string DataDirectory = AppContext.GetData("EquipTrack.XmlDirectory") as string ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EquipTrack");

        public static string DataFilePath => Path.Combine(DataDirectory, "equipment-data.xml");

        static InMemoryStore()
        {
            data = SnapshotReader.Read(DataFilePath, out string warning) ?? CreateDemoData();
            StartupLoadError = warning;
            Upgrade(data);
        }

        public static T Clone<T>(T item)
        {
            var serializer = new XmlSerializer(item.GetType());
            using (var stream = new MemoryStream())
            {
                serializer.Serialize(stream, item);
                stream.Position = 0;
                return (T)serializer.Deserialize(stream);
            }
        }

        /// <summary>Runs the work, then saves once. Restores the previous data if anything fails.</summary>
        public static void RunInTransaction(Action work)
        {
            if (transactionDepth > 0)
            {
                work();
                return;
            }

            StoreSnapshot backup = Clone(data);
            transactionDepth++;
            try
            {
                work();
                Save();
            }
            catch
            {
                data = backup;
                throw;
            }
            finally
            {
                transactionDepth--;
            }
        }

        /// <summary>Removes every record, leaving only a default policy. Call inside RunInTransaction.</summary>
        public static void Clear()
        {
            data = new StoreSnapshot { Policy = new Policy { PolicyId = 1 }, DepartmentsSeeded = true };
        }

        private static void Save()
        {
            Directory.CreateDirectory(DataDirectory);
            string temporaryPath = DataFilePath + ".tmp";
            try
            {
                var serializer = new XmlSerializer(typeof(StoreSnapshot));
                using (var stream = File.Create(temporaryPath))
                    serializer.Serialize(stream, data);

                if (File.Exists(DataFilePath))
                    File.Replace(temporaryPath, DataFilePath, null);
                else
                    File.Move(temporaryPath, DataFilePath);
            }
            catch
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
                throw;
            }
        }

        /// <summary>Adds what older files do not have: categories, locations, users and a policy.</summary>
        private static void Upgrade(StoreSnapshot store)
        {
            foreach (Equipment item in store.Equipment)
            {
                if (item.CategoryId == 0 && !string.IsNullOrWhiteSpace(item.Category))
                {
                    EquipmentCategory category = store.Categories.FirstOrDefault(x =>
                        string.Equals(x.Name, item.Category.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (category == null)
                    {
                        category = new EquipmentCategory { EquipmentCategoryId = store.Categories.Count + 1, Name = item.Category.Trim() };
                        store.Categories.Add(category);
                    }
                    item.CategoryId = category.EquipmentCategoryId;
                }
                if (item.LocationId == 0 && !string.IsNullOrWhiteSpace(item.StorageLocation))
                {
                    Location location = store.Locations.FirstOrDefault(x =>
                        string.Equals(x.Name, item.StorageLocation.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (location == null)
                    {
                        location = new Location { LocationId = store.Locations.Count + 1, Name = item.StorageLocation.Trim() };
                        store.Locations.Add(location);
                    }
                    item.LocationId = location.LocationId;
                }
            }

            foreach (var item in store.Equipment)
            {
                var batches = store.Acquisitions.Where(b => b.EquipmentId == item.EquipmentId).ToList();
                if (batches.Count == 0)
                {
                    var opening = AcquisitionManager.Opening(item);
                    opening.AcquisitionId = store.Acquisitions.Select(b => b.AcquisitionId).DefaultIfEmpty().Max() + 1;
                    store.Acquisitions.Add(opening);
                    batches.Add(opening);
                }
                foreach (var b in batches)
                {
                    if (b.States == null || b.States.Length != b.Quantity)
                        b.States = Enumerable.Repeat("Active", b.Quantity).ToArray();
                    if (item.Status == EquipmentStatus.Lost || item.Status == EquipmentStatus.Retired)
                        for (int i = 0; i < b.Quantity; i++)
                            if (b.States[i] == "Active") b.States[i] = item.Status.ToString();
                }
                item.Quantity = batches.Sum(b => b.States.Count(x => x == "Active"));
            }

            foreach (var item in store.Equipment)
            {
                var ids = store.Acquisitions.Where(b => b.EquipmentId == item.EquipmentId)
                    .SelectMany(b => Enumerable.Range(b.FirstUnit, b.Quantity)).ToArray();
                if (ids.Length != 1 || item.Quantity != 1) continue;
                var loans = store.Checkouts.Where(c => !c.ActualReturnDate.HasValue).SelectMany(c => c.Items)
                    .Where(i => i.EquipmentId == item.EquipmentId).ToArray();
                if (loans.Length == 1 && loans[0].Quantity == 1 && loans[0].UnitNumbers.Length == 0)
                    loans[0].UnitNumbers = ids;
                foreach (var order in store.MaintenanceRequests.Where(o => o.EquipmentId == item.EquipmentId &&
                    MaintenanceManager.IsOpen(o.Status) && o.UnitNumbers.Length == 0))
                {
                    order.UnitNumbers = ids;
                    order.BlocksFromSchedule = !order.AffectedUnits.HasValue && order.Status == MaintenanceStatus.Scheduled;
                    order.AffectedUnits = 1;
                }
            }

            int nextHistoryId = store.History.Select(h => h.EquipmentHistoryId).DefaultIfEmpty().Max();
            foreach (var item in store.Equipment)
            {
                if (store.History.Any(h => h.EquipmentId == item.EquipmentId &&
                    (h.ChangeType == "Inventory snapshot" || h.ChangeType == "Acquisition"))) continue;
                var room = store.Locations.FirstOrDefault(l => l.LocationId == item.LocationId);
                store.History.Add(new EquipmentHistory {
                    EquipmentHistoryId = ++nextHistoryId, EquipmentId = item.EquipmentId,
                    ChangeType = "Inventory snapshot", Reason = "Existing stock recorded during inventory setup.",
                    NewValue = $"{item.Quantity} unit(s) at {room?.Name ?? item.StorageLocation} / {item.Condition} / {item.Status}"
                });
            }

            if (!store.DepartmentsSeeded)
            {
                // Standard departments first, then anything a borrower already uses so no record is orphaned.
                var names = new List<string>(DepartmentManager.DefaultNames);
                foreach (Borrower borrower in store.Borrowers)
                {
                    string used = (borrower.DepartmentOrClass ?? string.Empty).Trim();
                    if (used.Length > 0 && !names.Contains(used, StringComparer.OrdinalIgnoreCase))
                        names.Add(used);
                }
                foreach (string name in names)
                    store.Departments.Add(new Department { DepartmentId = store.Departments.Count + 1, Name = name });
                store.DepartmentsSeeded = true;
            }

            if (store.Users.Count == 0)
            {
                store.Users.Add(CreateUser(new Admin(), 1, "admin", "Administrator", "admin123"));
                store.Users.Add(CreateUser(new Staff(), 2, "staff", "Staff Member", "staff123"));
            }

            if (store.Policy == null)
                store.Policy = new Policy { PolicyId = 1 };
        }

        private static User CreateUser(User user, int id, string username, string fullName, string password)
        {
            string salt;
            user.UserId = id;
            user.Username = username;
            user.FullName = fullName;
            user.PasswordHash = PasswordHasher.Hash(password, out salt);
            user.PasswordSalt = salt;
            return user;
        }

        private static StoreSnapshot CreateDemoData()
        {
            var store = new StoreSnapshot();
            store.Equipment.AddRange(new[]
            {
                new Equipment { EquipmentId = 1, AssetTag = "CAM-001", Name = "Canon EOS Camera", Category = "Camera", Brand = "Canon", Model = "EOS 90D", StorageLocation = "Media Room", Status = EquipmentStatus.Available, Condition = EquipmentCondition.Excellent },
                new Equipment { EquipmentId = 2, AssetTag = "LAP-014", Name = "Dell Latitude Laptop", Category = "Laptop", Brand = "Dell", Model = "Latitude 5420", StorageLocation = "IT Room", Status = EquipmentStatus.CheckedOut, Condition = EquipmentCondition.Good },
                new Equipment { EquipmentId = 3, AssetTag = "PRO-008", Name = "Epson Projector", Category = "Projector", Brand = "Epson", Model = "EB-X06", StorageLocation = "AV Cabinet", Status = EquipmentStatus.UnderMaintenance, Condition = EquipmentCondition.Damaged },
                new Equipment { EquipmentId = 4, AssetTag = "MIC-021", Name = "Wireless Microphone", Category = "Audio", Brand = "Shure", Model = "BLX24", StorageLocation = "Media Room", Status = EquipmentStatus.Available, Condition = EquipmentCondition.Good }
            });
            store.Borrowers.AddRange(new[]
            {
                new Borrower { BorrowerId = 1, BorrowerCode = "BRW-1001", FullName = "Rivera, Jamie", DepartmentOrClass = "Department of Computing Education (DCE)", ContactNumber = "0917-555-0101", BorrowingLimit = 3 },
                new Borrower { BorrowerId = 2, BorrowerCode = "BRW-1002", FullName = "Santos, Morgan", DepartmentOrClass = "Department of Arts and Sciences Education (DASE)", ContactNumber = "0917-555-0102", BorrowingLimit = 2 },
                new Borrower { BorrowerId = 3, BorrowerCode = "BRW-1003", FullName = "Garcia, Lee", DepartmentOrClass = "Department of Computing Education (DCE)", ContactNumber = "0917-555-0103", BorrowingLimit = 2, IsEligible = false, SuspensionReason = "Unresolved damage report" }
            });
            store.Reservations.Add(new Reservation { ReservationId = 1, EquipmentId = 1, BorrowerId = 1, PickupDate = DateTime.Today.AddDays(2), ReturnDate = DateTime.Today.AddDays(4), Status = ReservationStatus.Pending, Notes = "Class presentation" });
            store.Checkouts.Add(new Checkout
            {
                CheckoutId = 1000,
                BorrowerId = 3,
                CheckoutDate = DateTime.Today.AddDays(-20),
                DueDate = DateTime.Today.AddDays(-13),
                ActualReturnDate = DateTime.Today.AddDays(-13),
                IssuedByUserId = 2,
                ConditionAtCheckout = EquipmentCondition.Good,
                Items = { new CheckoutItem { CheckoutItemId = 2, CheckoutId = 1000, EquipmentId = 3, ConditionAtCheckout = EquipmentCondition.Good } }
            });
            store.Checkouts.Add(new Checkout
            {
                CheckoutId = 1001,
                BorrowerId = 2,
                CheckoutDate = DateTime.Today.AddDays(-8),
                DueDate = DateTime.Today.AddDays(-1),
                IssuedByUserId = 1,
                ConditionAtCheckout = EquipmentCondition.Good,
                Items = { new CheckoutItem { CheckoutItemId = 1, CheckoutId = 1001, EquipmentId = 2, ConditionAtCheckout = EquipmentCondition.Good } }
            });
            store.DamageReports.Add(new DamageReport { DamageReportId = 1, EquipmentId = 3, CheckoutId = 1000, Description = "Cracked lens cover", ReportedAt = DateTime.Today.AddDays(-13) });
            return store;
        }
    }
    internal static class SnapshotReader
    {
        internal static StoreSnapshot Read(string path, out string warning)
        {
            warning = null;
            if (!File.Exists(path))
                return null;

            try
            {
                XDocument document = XDocument.Load(path);
                RenameLegacyBorrowerIds(document);
                var serializer = new XmlSerializer(typeof(StoreSnapshot));
                using (var reader = document.CreateReader())
                    return (StoreSnapshot)serializer.Deserialize(reader);
            }
            catch (Exception ex)
            {
                warning = "Saved data could not be loaded. The built-in demo data is being used. " + ex.Message;
                try
                {
                    // Keep the unreadable file: the next save would otherwise overwrite it.
                    string copy = path + ".unreadable-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
                    File.Copy(path, copy);
                    warning += Environment.NewLine + "A copy was kept at " + copy;
                }
                catch (Exception copyError)
                {
                    warning += Environment.NewLine + "A backup copy could not be made: " + copyError.Message;
                }
                return null;
            }
        }

        /// <summary>Files saved before borrowers stopped being users stored their id as UserId.</summary>
        private static void RenameLegacyBorrowerIds(XDocument document)
        {
            foreach (XElement borrower in document.Descendants("Borrower").ToList())
            {
                XElement oldId = borrower.Element("UserId");
                if (oldId != null && borrower.Element("BorrowerId") == null)
                    oldId.Name = "BorrowerId";
            }
        }

    }
}
