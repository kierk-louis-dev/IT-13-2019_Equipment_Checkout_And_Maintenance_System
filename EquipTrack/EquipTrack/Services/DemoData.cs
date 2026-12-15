using System;
using System.Linq;
using System.Collections.Generic;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    /// <summary>
    /// Sample records for demonstrations. All dates are relative to today, so re-seed on the day of the demo.
    /// Works with both SQL Server and the XML file.
    /// </summary>
    public static class DemoData
    {
        public static void RemoveAll()
        {
            RepositoryFactory.RunInTransaction(() =>
            {
                RepositoryFactory.DeleteAllData();
                RepositoryFactory.Policy.Save(new Policy
                {
                    DefaultBorrowingLimit = 3, DefaultLoanDays = 7, PenaltyPerDay = 10m, GraceDays = 0
                });
                DatabaseSeeder.Seed();
            });
        }

        /// <param name="damagePhotoPath">Picture for the sample damaged return; may be null.</param>
        public static void Reseed(string damagePhotoPath)
        {
            RepositoryFactory.RunInTransaction(() =>
            {
                RemoveAll();
                Load(damagePhotoPath);
            });
        }

        private static DateTime Day(int offset)
        {
            return DateTime.Today.AddDays(offset);
        }

        // A working-hours time on a past or present day, never later than now.
        private static DateTime At(int offset)
        {
            DateTime value = Day(offset).AddHours(9);
            return value > DateTime.Now ? DateTime.Now : value;
        }

        private static void Load(string photo)
        {
            // ---------- accounts ----------
            int admin = RepositoryFactory.Users.FindByUsername("admin").UserId;
            int staff = RepositoryFactory.Users.FindByUsername("staff").UserId;
            AddStaff("assistant", "Cruz, Ana", "assist123", true);
            AddStaff("intern", "Lim, Paolo", "intern123", false);

            // ---------- categories and locations ----------
            int camera = Category("Camera", "Still and video cameras", true);
            int laptop = Category("Laptop", "Portable computers", true);
            int projector = Category("Projector", "Projectors and display equipment", true);
            int audio = Category("Audio", "Microphones, speakers and recorders", true);
            int accessory = Category("Accessories", "Tripods, cables and lights", true);
            Category("Film Equipment", "No longer stocked", false);

            int media = Place("Media Room", "Media production room", true);
            int itRoom = Place("IT Room", "IT office storage", true);
            int cabinet = Place("AV Cabinet", "Audio-visual cabinet", true);
            int store = Place("Main Storeroom", "Ground floor storeroom", true);
            Place("Old Annex", "Closed for renovation", false);

            // ---------- equipment: every status and condition ----------
            int canon = Item("CAM-001", "Canon EOS Camera", camera, media, "Canon", "EOS 90D", 62000m, EquipmentStatus.Available, EquipmentCondition.Excellent);
            int sony = Item("CAM-002", "Sony Video Camera", camera, media, "Sony", "FDR-AX43", 48000m, EquipmentStatus.CheckedOut, EquipmentCondition.Good);
            int nikon = Item("CAM-003", "Nikon DSLR", camera, store, "Nikon", "D3500", 28000m, EquipmentStatus.Lost, EquipmentCondition.Missing);
            int dell = Item("LAP-014", "Dell Latitude Laptop", laptop, itRoom, "Dell", "Latitude 5420", 55000m, EquipmentStatus.CheckedOut, EquipmentCondition.Good);
            int lenovo = Item("LAP-015", "Lenovo ThinkPad", laptop, itRoom, "Lenovo", "E14", 47000m, EquipmentStatus.Available, EquipmentCondition.Good);
            int acer = Item("LAP-002", "Acer Aspire Laptop", laptop, store, "Acer", "Aspire 5", 30000m, EquipmentStatus.Retired, EquipmentCondition.Fair);
            int epson = Item("PRO-008", "Epson Projector", projector, cabinet, "Epson", "EB-X06", 26000m, EquipmentStatus.UnderMaintenance, EquipmentCondition.Damaged);
            int benq = Item("PRO-009", "BenQ Projector", projector, cabinet, "BenQ", "MX550", 24000m, EquipmentStatus.Available, EquipmentCondition.Good);
            int acerProjector = Item("PRO-010", "Acer Projector", projector, cabinet, "Acer", "X1128H", 21000m, EquipmentStatus.UnderMaintenance, EquipmentCondition.Fair);
            int mic = Item("MIC-021", "Wireless Microphone", audio, media, "Shure", "BLX24", 18000m, EquipmentStatus.Available, EquipmentCondition.Good);
            int speaker = Item("SPK-003", "Portable PA Speaker", audio, store, "JBL", "EON ONE", 32000m, EquipmentStatus.Reserved, EquipmentCondition.Good);
            int recorder = Item("REC-004", "Audio Recorder", audio, media, "Zoom", "H4n Pro", 12000m, EquipmentStatus.UnderMaintenance, EquipmentCondition.Fair);
            int tripod = Item("TRI-001", "Camera Tripod", accessory, media, "Manfrotto", "Compact", 3500m, EquipmentStatus.Available, EquipmentCondition.Good, 5);
            int light = Item("LGT-001", "LED Light Panel", accessory, media, "Godox", "SL60W", 7500m, EquipmentStatus.Available, EquipmentCondition.Fair, 3);

            // ---------- borrowers: active, suspended and inactive ----------
            int jamie = Person("BRW-1001", "Rivera, Jamie", "Department of Computing Education (DCE)", "0917-555-0101", 3);
            int morgan = Person("BRW-1002", "Santos, Morgan", "Department of Arts and Sciences Education (DASE)", "0917-555-0102", 2);
            int lee = Person("BRW-1003", "Garcia, Lee", "Department of Computing Education (DCE)", "0917-555-0103", 2, true, "Unresolved damage report", admin);
            int alex = Person("BRW-1004", "Reyes, Alex", "Department of Computing Education (DCE)", "0917-555-0104", 3);
            int sam = Person("BRW-1005", "Dela Cruz, Sam", "Department of Teacher Education (DTE)", "0917-555-0105", 5);
            int kim = Person("BRW-1006", "Tan, Kim", "Department of Business Administration Education (DBAE)", "0917-555-0106", 3);
            int robin = Person("BRW-1007", "Flores, Robin", "Graduate School (GS)", "0917-555-0107", 2, false);

            // ---------- reservations: every status ----------
            Reserve(benq, jamie, 0, 2, ReservationStatus.Confirmed, "Ready for pickup today");
            Reserve(speaker, kim, 3, 4, ReservationStatus.Confirmed, "Foundation day program");
            Reserve(canon, alex, 5, 6, ReservationStatus.Confirmed, "Documentary project");
            Reserve(speaker, sam, 3, 4, ReservationStatus.Waitlisted, "Department seminar");
            Reserve(mic, morgan, 2, 2, ReservationStatus.Declined, "Request arrived too late");
            Reserve(lenovo, jamie, 7, 8, ReservationStatus.Cancelled, "Class moved online");
            int fulfilled = Reserve(mic, sam, -6, -4, ReservationStatus.Fulfilled, "Faculty meeting");

            // ---------- active loans ----------
            // Due in the future.
            Loan(sam, staff, -2, 5, null, 0m, null, EquipmentCondition.Good,
                Line(sony, 1, "Battery; Charger; Memory card"), Line(tripod, 2, ""));
            // Overdue, with a reminder already recorded.
            int overdue = Loan(morgan, admin, -10, -3, null, 0m, null, EquipmentCondition.Good,
                Line(dell, 1, "Charger; Laptop bag"));
            RepositoryFactory.Reminders.Add(new ReminderRecord
            {
                CheckoutId = overdue, SentAt = At(-2), Note = "Called the borrower; promised to return this week.", UserId = staff
            });
            // Overdue, no reminder yet.
            Loan(kim, staff, -8, -1, null, 0m, null, EquipmentCondition.Fair, Line(light, 1, ""));

            // ---------- returned loans ----------
            // On time, picked up from a reservation.
            int meeting = Loan(sam, staff, -6, -4, -4, 0m, fulfilled, EquipmentCondition.Good, Line(mic, 1, "Receiver; Batteries"));
            Return(meeting, -4, mic, EquipmentCondition.Good, "No issue", null, "Returned complete.");
            Reservation linked = RepositoryFactory.Reservations.GetById(fulfilled);
            linked.CheckoutId = meeting;
            RepositoryFactory.Reservations.Update(linked);

            // Three days late: penalty of 3 x 10.
            int late = Loan(alex, staff, -20, -13, -10, 30m, null, EquipmentCondition.Excellent, Line(canon, 1, "Battery; Charger; Lens cap"));
            Return(late, -10, canon, EquipmentCondition.Excellent, "No issue", null, "Returned three days late.");

            // Damaged: open report and a new work order.
            int broken = Loan(lee, staff, -9, -5, -5, 0m, null, EquipmentCondition.Good, Line(epson, 1, "Power cord; HDMI cable; Remote"));
            Return(broken, -5, epson, EquipmentCondition.Damaged, "Damage", null, "Lens cracked.", photo, true);
            Damage(epson, broken, -5, "Returned damaged; was Good at checkout. Lens cracked.", ReturnManager.Open, null, null, null);

            // Missing accessory: under review.
            int cable = Loan(jamie, admin, -15, -12, -12, 0m, null, EquipmentCondition.Good, Line(lenovo, 1, "Charger; Power cord; Laptop bag"));
            Return(cable, -12, lenovo, EquipmentCondition.Good, "Missing accessory", "Lenovo ThinkPad: Laptop bag", "Bag not returned.");
            Damage(lenovo, cable, -12, "Missing accessories: Laptop bag.", ReturnManager.UnderReview, null, null, admin);

            // Damaged and already resolved with a charge.
            int stand = Loan(morgan, staff, -30, -25, -25, 0m, null, EquipmentCondition.Good, Line(tripod, 1, ""));
            Return(stand, -25, tripod, EquipmentCondition.Fair, "Damage", null, "Leg lock loose.");
            Damage(tripod, stand, -25, "Leg lock loose.", ReturnManager.Resolved, 250m, "Repaired; borrower paid the charge.", admin);

            // Item never came back.
            int gone = Loan(lee, admin, -45, -40, -35, 50m, null, EquipmentCondition.Good, Line(nikon, 1, "Battery; Camera bag"));
            Return(gone, -35, nikon, EquipmentCondition.Missing, "Loss", "Nikon DSLR", "Reported lost by the borrower.", null, false, true);
            Damage(nikon, gone, -35, "Item not returned (1 unit(s)).", ReturnManager.Open, null, null, null);

            // ---------- maintenance: every status ----------
            Work(epson, "Lens cracked.", MaintenanceStatus.Reported, -5, null, null, null, 0m, null, EquipmentStatus.Available);
            Work(recorder, "Input jack is noisy.", MaintenanceStatus.Scheduled, -2, 3, "R. Mendoza", "AudioFix Davao", 800m, null, EquipmentStatus.Available);
            Work(acerProjector, "Lamp flickers.", MaintenanceStatus.InProgress, -6, -1, "J. Uy", "TechCare Services", 1500m, null, EquipmentStatus.Available);
            Work(canon, "Sensor cleaning.", MaintenanceStatus.Completed, -60, -58, "R. Mendoza", "CamCenter", 1200m, "Cleaned sensor and updated firmware.", EquipmentStatus.Available);
            Work(dell, "Battery drains quickly.", MaintenanceStatus.Completed, -40, -37, "J. Uy", "TechCare Services", 3200m, "Replaced battery.", EquipmentStatus.Available);
            Work(benq, "Remote not responding.", MaintenanceStatus.Cancelled, -20, -18, null, null, 0m, null, EquipmentStatus.Available);

            // ---------- equipment history ----------
            foreach (Equipment item in RepositoryFactory.Equipment.GetAll())
                History(item.EquipmentId, "Acquisition", "", item.Quantity + " unit(s) at " + item.StorageLocation, "Initial purchase", admin, -200);
            History(speaker, "Location", "Media Room", "Main Storeroom", "Moved to larger storage", admin, -90);
            History(tripod, "Quantity", "4", "5", "Stock adjustment after count", admin, -75);
            History(light, "Write-off", "4", "3", "Broken panel discarded", admin, -50);
            History(acer, "Status", "Available", "Retired", "Too old for class use", admin, -30);
            History(nikon, "Status", "CheckedOut", "Lost", "Return of checkout #" + gone, admin, -35);
            History(epson, "Condition", "Good", "Damaged", "Return of checkout #" + broken, staff, -5);
            History(sony, "Status", "Available", "CheckedOut", "Loan to faculty", staff, -2);
        }

        private static void AddStaff(string username, string fullName, string password, bool active)
        {
            string salt;
            var user = new Staff { Username = username, FullName = fullName, IsActive = active };
            user.PasswordHash = PasswordHasher.Hash(password, out salt);
            user.PasswordSalt = salt;
            RepositoryFactory.Users.Add(user);
        }

        private static int Category(string name, string description, bool active)
        {
            var item = new EquipmentCategory { Name = name, Description = description, IsActive = active };
            RepositoryFactory.EquipmentCategories.Add(item);
            return item.EquipmentCategoryId;
        }

        private static int Place(string name, string description, bool active)
        {
            var item = new Location { Name = name, Description = description, IsActive = active };
            RepositoryFactory.Locations.Add(item);
            return item.LocationId;
        }

        private static int Item(string tag, string name, int categoryId, int locationId, string brand, string model, decimal cost,
            EquipmentStatus status, EquipmentCondition condition, int quantity = 1)
        {
            var item = new Equipment
            {
                AssetTag = tag, Name = name, Description = brand + " " + model + " for school use",
                CategoryId = categoryId, Category = RepositoryFactory.EquipmentCategories.GetById(categoryId).Name,
                LocationId = locationId, StorageLocation = RepositoryFactory.Locations.GetById(locationId).Name,
                Brand = brand, Model = model, SerialNumber = "SN-" + tag, Cost = cost, PurchaseDate = Day(-200),
                WarrantyExpiry = Day(165), Status = status, Condition = condition, Quantity = quantity
            };
            RepositoryFactory.Equipment.Add(item);
            UnitStock.Initialize(item);
            return item.EquipmentId;
        }

        private static int Person(string code, string name, string group, string contact, int limit,
            bool active = true, string suspension = null, int? suspendedBy = null)
        {
            var item = new Borrower
            {
                BorrowerCode = code, FullName = name, DepartmentOrClass = group, ContactNumber = contact,
                BorrowingLimit = limit, IsActive = active, IsEligible = suspension == null,
                SuspensionReason = suspension, SuspendedByUserId = suspendedBy,
                SuspendedAt = suspension == null ? (DateTime?)null : At(-5)
            };
            RepositoryFactory.Borrowers.Add(item);
            return item.BorrowerId;
        }

        private static int Reserve(int equipmentId, int borrowerId, int from, int to, ReservationStatus status, string notes)
        {
            var item = new Reservation
            {
                EquipmentId = equipmentId, BorrowerId = borrowerId, PickupDate = Day(from), ReturnDate = Day(to),
                Status = status, Notes = notes, CreatedAt = At(Math.Min(from, 0) - 2)
            };
            RepositoryFactory.Reservations.Add(item);
            return item.ReservationId;
        }

        private static KeyValuePair<CheckoutItem, string> Line(int equipmentId, int quantity, string accessories)
        {
            return new KeyValuePair<CheckoutItem, string>(
                new CheckoutItem { EquipmentId = equipmentId, Quantity = quantity }, accessories);
        }

        private static int Loan(int borrowerId, int userId, int from, int due, int? returned, decimal penalty,
            int? reservationId, EquipmentCondition condition, params KeyValuePair<CheckoutItem, string>[] lines)
        {
            var checkout = new Checkout
            {
                BorrowerId = borrowerId, IssuedByUserId = userId, CheckoutDate = Day(from), DueDate = Day(due),
                ActualReturnDate = returned.HasValue ? Day(returned.Value) : (DateTime?)null,
                PenaltyAmount = penalty, ReservationId = reservationId, ConditionAtCheckout = condition
            };
            foreach (var line in lines)
            {
                line.Key.UnitNumbers = Enumerable.Range(1, line.Key.Quantity).ToArray();
                line.Key.ConditionAtCheckout = condition;
                checkout.Items.Add(line.Key);
            }
            RepositoryFactory.Checkouts.Add(checkout);

            // The return screen reads the issued accessories from this note.
            foreach (var line in lines)
                Report(line.Key.EquipmentId, checkout.CheckoutId, condition, "Accessories issued: " + line.Value, from);
            return checkout.CheckoutId;
        }

        private static void Report(int equipmentId, int checkoutId, EquipmentCondition condition, string notes, int offset)
        {
            RepositoryFactory.ConditionReports.Add(new ConditionReport
            {
                EquipmentId = equipmentId, CheckoutId = checkoutId, Condition = condition, Notes = notes, ReportedAt = At(offset)
            });
        }

        private static void Return(int checkoutId, int offset, int equipmentId, EquipmentCondition condition, string issue,
            string missing, string notes, string photo = null, bool maintenance = false, bool lost = false)
        {
            var record = new ReturnRecord
            {
                CheckoutId = checkoutId, ReturnedAt = Day(offset), ReturnedCondition = condition, IssueType = issue,
                MissingAccessories = missing ?? string.Empty, Notes = notes, PhotoPath = photo, RequiresMaintenance = maintenance
            };
            record.Items.Add(new ReturnItemAssessment { EquipmentId = equipmentId, ConditionAtReturn = condition, Missing = lost });
            RepositoryFactory.Returns.Add(record);
            Report(equipmentId, checkoutId, condition, "Returned. " + notes, offset);
        }

        private static void Damage(int equipmentId, int checkoutId, int offset, string description, string status,
            decimal? charge, string resolution, int? reviewer)
        {
            RepositoryFactory.DamageReports.Add(new DamageReport
            {
                EquipmentId = equipmentId, CheckoutId = checkoutId, Description = description, ReportedAt = At(offset),
                Status = status, Resolved = status == ReturnManager.Resolved, Charge = charge,
                ResolutionNotes = resolution, ReviewedByUserId = reviewer
            });
        }

        private static void Work(int equipmentId, string issue, MaintenanceStatus status, int reported, int? scheduled,
            string technician, string vendor, decimal cost, string performed, EquipmentStatus before)
        {
            bool completed = status == MaintenanceStatus.Completed;
            var request = new MaintenanceRequest
            {
                EquipmentId = equipmentId, IssueDescription = issue, Status = status, ReportedAt = At(reported),
                ScheduledDate = scheduled.HasValue ? Day(scheduled.Value) : (DateTime?)null,
                CompletedDate = completed ? Day(scheduled.Value) : (DateTime?)null,
                AssignedTechnician = technician, Vendor = vendor, Cost = cost, WorkPerformed = performed,
                EquipmentStatusBeforeMaintenance = before
            };
            request.UnitNumbers = UnitStock.Active(equipmentId).Select(u => u.Number).ToArray();
            request.AffectedUnits = request.UnitNumbers.Length;
            request.BlocksFromSchedule = status == MaintenanceStatus.Scheduled;
            RepositoryFactory.Maintenance.Add(request);
            History(equipmentId, "Work order", "", status.ToString(), issue, null, reported);

            if (completed)
                RepositoryFactory.MaintenanceRecords.Add(new MaintenanceRecord
                {
                    MaintenanceRequestId = request.MaintenanceRequestId, EquipmentId = equipmentId,
                    CompletedDate = Day(scheduled.Value), Technician = technician, Vendor = vendor, Cost = cost,
                    WorkPerformed = performed
                });
        }

        private static void History(int equipmentId, string type, string oldValue, string newValue, string reason,
            int? userId, int offset)
        {
            RepositoryFactory.EquipmentHistory.Add(new EquipmentHistory
            {
                EquipmentId = equipmentId, ChangeType = type, OldValue = oldValue, NewValue = newValue, Reason = reason,
                UserId = userId ?? RepositoryFactory.Users.FindByUsername("staff").UserId, ChangedAt = At(offset)
            });
        }
    }
}
