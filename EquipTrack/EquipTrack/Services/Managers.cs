using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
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
            new Checkout
            {
                CheckoutId = 1001,
                BorrowerId = 2,
                CheckoutDate = DateTime.Today.AddDays(-8),
                DueDate = DateTime.Today.AddDays(-1),
                IssuedByUserId = 1,
                ConditionAtCheckout = EquipmentCondition.Good,
                Items = { new CheckoutItem { CheckoutItemId = 1, CheckoutId = 1001, EquipmentId = 2, ConditionAtCheckout = EquipmentCondition.Good } }
            }
        };

        public static readonly List<ReturnRecord> ReturnRecords = new List<ReturnRecord>();
        public static readonly List<MaintenanceRequest> MaintenanceRequests = new List<MaintenanceRequest>();

        private static readonly string dataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EquipTrack");

        public static string DataFilePath => Path.Combine(dataDirectory, "equipment-data.xml");

        static InMemoryStore()
        {
            Load();
        }

        public static void Save()
        {
            Directory.CreateDirectory(dataDirectory);
            string temporaryPath = DataFilePath + ".tmp";
            try
            {
                var serializer = new XmlSerializer(typeof(StoreSnapshot));
                var snapshot = new StoreSnapshot
                {
                    Equipment = Equipment,
                    Borrowers = Borrowers,
                    Reservations = Reservations,
                    Checkouts = Checkouts,
                    ReturnRecords = ReturnRecords,
                    MaintenanceRequests = MaintenanceRequests
                };

                using (var stream = File.Create(temporaryPath))
                    serializer.Serialize(stream, snapshot);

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

        private static void Load()
        {
            if (!File.Exists(DataFilePath))
                return;

            try
            {
                var serializer = new XmlSerializer(typeof(StoreSnapshot));
                StoreSnapshot snapshot;
                using (var stream = File.OpenRead(DataFilePath))
                    snapshot = (StoreSnapshot)serializer.Deserialize(stream);

                Replace(Equipment, snapshot.Equipment);
                Replace(Borrowers, snapshot.Borrowers);
                Replace(Reservations, snapshot.Reservations);
                Replace(Checkouts, snapshot.Checkouts);
                Replace(ReturnRecords, snapshot.ReturnRecords);
                Replace(MaintenanceRequests, snapshot.MaintenanceRequests);
            }
            catch (Exception ex)
            {
                StartupLoadError = "Saved data could not be loaded. The built-in demo data is being used. " + ex.Message;
            }
        }

        private static void Replace<T>(List<T> target, List<T> source)
        {
            if (source == null)
                return;
            target.Clear();
            target.AddRange(source);
        }

        public static string StartupLoadError { get; private set; }

        public sealed class StoreSnapshot
        {
            public List<Equipment> Equipment { get; set; } = new List<Equipment>();
            public List<Borrower> Borrowers { get; set; } = new List<Borrower>();
            public List<Reservation> Reservations { get; set; } = new List<Reservation>();
            public List<Checkout> Checkouts { get; set; } = new List<Checkout>();
            public List<ReturnRecord> ReturnRecords { get; set; } = new List<ReturnRecord>();
            public List<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
        }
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
                query = query.Where(item => (item.AssetTag ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (item.Name ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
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

        public bool SaveEquipment(Equipment edited, bool isNew, out string error)
        {
            error = null;
            if (edited == null || string.IsNullOrWhiteSpace(edited.AssetTag) ||
                string.IsNullOrWhiteSpace(edited.Name) || string.IsNullOrWhiteSpace(edited.Category) ||
                string.IsNullOrWhiteSpace(edited.StorageLocation))
                error = "Asset tag, name, category, and storage location are required.";
            else if (edited.Quantity < 1)
                error = "Quantity must be at least one.";
            else if (edited.PurchaseDate.HasValue && edited.WarrantyExpiry.HasValue && edited.WarrantyExpiry.Value.Date < edited.PurchaseDate.Value.Date)
                error = "Warranty expiry cannot be earlier than the purchase date.";
            else if (InMemoryStore.Equipment.Any(item => item.EquipmentId != edited.EquipmentId &&
                string.Equals(item.AssetTag, edited.AssetTag.Trim(), StringComparison.OrdinalIgnoreCase)))
                error = "That asset tag is already in use.";
            if (error != null)
                return false;

            edited.AssetTag = edited.AssetTag.Trim();
            edited.Name = edited.Name.Trim();
            edited.Category = edited.Category.Trim();
            edited.StorageLocation = edited.StorageLocation.Trim();

            Equipment existing = InMemoryStore.Equipment.FirstOrDefault(item => item.EquipmentId == edited.EquipmentId);
            if (isNew || existing == null)
            {
                edited.EquipmentId = InMemoryStore.Equipment.Count == 0 ? 1 : InMemoryStore.Equipment.Max(item => item.EquipmentId) + 1;
                InMemoryStore.Equipment.Add(edited);
                try
                {
                    InMemoryStore.Save();
                }
                catch (Exception ex)
                {
                    InMemoryStore.Equipment.Remove(edited);
                    error = "The equipment could not be saved: " + ex.Message;
                    return false;
                }
                return true;
            }

            Equipment previous = Copy(existing);
            CopyInto(edited, existing);
            try
            {
                InMemoryStore.Save();
            }
            catch (Exception ex)
            {
                CopyInto(previous, existing);
                error = "The equipment changes could not be saved: " + ex.Message;
                return false;
            }
            return true;
        }

        public bool AdjustQuantity(int equipmentId, int change, out string error)
        {
            Equipment equipment = InMemoryStore.Equipment.FirstOrDefault(item => item.EquipmentId == equipmentId);
            if (equipment == null)
            {
                error = "Select an equipment item first.";
                return false;
            }
            int newQuantity = equipment.Quantity + change;
            if (change == 0 || newQuantity < 1)
            {
                error = "The quantity must remain at one or more.";
                return false;
            }
            int previousQuantity = equipment.Quantity;
            equipment.Quantity = newQuantity;
            try
            {
                InMemoryStore.Save();
            }
            catch (Exception ex)
            {
                equipment.Quantity = previousQuantity;
                error = "The quantity change could not be saved: " + ex.Message;
                return false;
            }
            error = null;
            return true;
        }

        private static Equipment Copy(Equipment source)
        {
            return new Equipment
            {
                EquipmentId = source.EquipmentId,
                AssetTag = source.AssetTag,
                Name = source.Name,
                Description = source.Description,
                Category = source.Category,
                Brand = source.Brand,
                Model = source.Model,
                SerialNumber = source.SerialNumber,
                PurchaseDate = source.PurchaseDate,
                Cost = source.Cost,
                WarrantyExpiry = source.WarrantyExpiry,
                StorageLocation = source.StorageLocation,
                Condition = source.Condition,
                Status = source.Status,
                Quantity = source.Quantity,
                PhotoPath = source.PhotoPath
            };
        }

        private static void CopyInto(Equipment source, Equipment target)
        {
            target.AssetTag = source.AssetTag;
            target.Name = source.Name;
            target.Description = source.Description;
            target.Category = source.Category;
            target.Brand = source.Brand;
            target.Model = source.Model;
            target.SerialNumber = source.SerialNumber;
            target.PurchaseDate = source.PurchaseDate;
            target.Cost = source.Cost;
            target.WarrantyExpiry = source.WarrantyExpiry;
            target.StorageLocation = source.StorageLocation;
            target.Condition = source.Condition;
            target.Status = source.Status;
            target.Quantity = source.Quantity;
            target.PhotoPath = source.PhotoPath;
        }

        public bool Retire(int equipmentId)
        {
            Equipment item = InMemoryStore.Equipment.FirstOrDefault(equipment => equipment.EquipmentId == equipmentId);
            if (item == null || item.Status == EquipmentStatus.CheckedOut)
                return false;
            EquipmentStatus previousStatus = item.Status;
            item.Status = EquipmentStatus.Retired;
            try
            {
                InMemoryStore.Save();
            }
            catch
            {
                item.Status = previousStatus;
                throw;
            }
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

        public bool UpdateStatus(int reservationId, ReservationStatus newStatus, out string error)
        {
            error = null;
            Reservation reservation = InMemoryStore.Reservations.FirstOrDefault(item => item.ReservationId == reservationId);
            if (reservation == null)
                error = "Select an existing reservation.";
            else if (reservation.Status != ReservationStatus.Pending)
                error = "Only pending reservations can be changed.";
            else if (newStatus != ReservationStatus.Approved && newStatus != ReservationStatus.Declined && newStatus != ReservationStatus.Cancelled)
                error = "Choose approve, decline, or cancel.";
            else if (newStatus == ReservationStatus.Cancelled && string.Equals(FormNavigation.CurrentRole, "Borrower", StringComparison.OrdinalIgnoreCase) &&
                (!FormNavigation.CurrentBorrowerId.HasValue || reservation.BorrowerId != FormNavigation.CurrentBorrowerId.Value))
                error = "You can only cancel your own reservation.";
            else if (newStatus != ReservationStatus.Cancelled && string.Equals(FormNavigation.CurrentRole, "Borrower", StringComparison.OrdinalIgnoreCase))
                error = "Borrowers cannot approve or decline reservations.";

            Equipment equipment = reservation == null ? null : equipmentManager.GetAll().FirstOrDefault(item => item.EquipmentId == reservation.EquipmentId);
            if (error == null && newStatus == ReservationStatus.Approved && (equipment == null || equipment.Status != EquipmentStatus.Available))
                error = "The equipment is no longer available.";
            if (error == null && newStatus == ReservationStatus.Approved && InMemoryStore.Reservations.Any(other =>
                other.ReservationId != reservation.ReservationId && other.EquipmentId == reservation.EquipmentId &&
                (other.Status == ReservationStatus.Pending || other.Status == ReservationStatus.Approved) && reservation.Overlaps(other)))
                error = "Another pending or approved reservation overlaps these dates.";
            if (error != null)
                return false;

            ReservationStatus previousStatus = reservation.Status;
            EquipmentStatus previousEquipmentStatus = equipment.Status;
            reservation.Status = newStatus;
            if (newStatus == ReservationStatus.Approved)
                equipment.Status = EquipmentStatus.Reserved;
            try
            {
                InMemoryStore.Save();
            }
            catch (Exception ex)
            {
                reservation.Status = previousStatus;
                equipment.Status = previousEquipmentStatus;
                error = "The reservation status could not be saved: " + ex.Message;
                return false;
            }
            return true;
        }

        public bool Submit(Reservation reservation, out string error)
        {
            error = null;
            if (reservation == null || !reservation.HasValidDates())
            {
                error = "The return date must be on or after the pickup date.";
                return false;
            }
            if (reservation.PickupDate.Date < DateTime.Today)
            {
                error = "The pickup date cannot be in the past.";
                return false;
            }

            Equipment equipment = equipmentManager.GetAll().FirstOrDefault(item => item.EquipmentId == reservation.EquipmentId);
            if (equipment == null || !equipment.CanBeReserved())
            {
                error = "This equipment is not available for reservation.";
                return false;
            }

            Borrower borrower = InMemoryStore.Borrowers.FirstOrDefault(item => item.UserId == reservation.BorrowerId);
            if (borrower == null || !borrower.IsActive || !borrower.IsEligible)
            {
                error = "This borrower is not eligible to make a reservation.";
                return false;
            }

            if (HasConflict(reservation))
            {
                error = "The selected equipment has an overlapping reservation.";
                return false;
            }

            reservation.ReservationId = InMemoryStore.Reservations.Count == 0 ? 1 : InMemoryStore.Reservations.Max(item => item.ReservationId) + 1;
            InMemoryStore.Reservations.Add(reservation);
            try
            {
                InMemoryStore.Save();
            }
            catch (Exception ex)
            {
                InMemoryStore.Reservations.Remove(reservation);
                error = "The reservation could not be saved: " + ex.Message;
                return false;
            }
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
            else if (equipment.Status == EquipmentStatus.Reserved && !InMemoryStore.Reservations.Any(item =>
                item.EquipmentId == equipment.EquipmentId && item.BorrowerId == borrower.UserId &&
                item.Status == ReservationStatus.Approved && checkoutDate.Date >= item.PickupDate.Date && checkoutDate.Date <= item.ReturnDate.Date))
                error = "This equipment is reserved for another borrower or date.";
            else if (InMemoryStore.Checkouts.Any(item => !item.ActualReturnDate.HasValue && item.Items.Any(checkoutItem => checkoutItem.EquipmentId == equipment.EquipmentId)))
                error = "This equipment is already on an active checkout.";
            else if (dueDate.Date < checkoutDate.Date)
                error = "The due date cannot be earlier than the checkout date.";
            return error == null;
        }

        public void Add(Checkout checkout)
        {
            checkout.CheckoutId = InMemoryStore.Checkouts.Count == 0 ? 1 : InMemoryStore.Checkouts.Max(item => item.CheckoutId) + 1;
            var previousStatuses = new Dictionary<Equipment, EquipmentStatus>();
            InMemoryStore.Checkouts.Add(checkout);
            foreach (CheckoutItem item in checkout.Items)
            {
                Equipment equipment = equipmentManager.GetAll().FirstOrDefault(entry => entry.EquipmentId == item.EquipmentId);
                if (equipment != null)
                {
                    previousStatuses[equipment] = equipment.Status;
                    equipment.Status = EquipmentStatus.CheckedOut;
                }
            }
            try
            {
                InMemoryStore.Save();
            }
            catch
            {
                InMemoryStore.Checkouts.Remove(checkout);
                foreach (KeyValuePair<Equipment, EquipmentStatus> previous in previousStatuses)
                    previous.Key.Status = previous.Value;
                throw;
            }
        }

        public bool RecordReturn(Checkout checkout, DateTime returnedAt, EquipmentStatus requestedStatus, string issueType,
            string notes, string photoPath, IList<ReturnItemAssessment> assessments, out string error)
        {
            error = null;
            if (checkout == null || !InMemoryStore.Checkouts.Contains(checkout))
                error = "Find an active checkout before recording a return.";
            else if (checkout.ActualReturnDate.HasValue)
                error = "This checkout has already been returned.";
            else if (returnedAt.Date < checkout.CheckoutDate.Date)
                error = "The return date cannot be earlier than the checkout date.";
            else if (assessments == null || assessments.Count != checkout.Items.Count)
                error = "Review the condition of every checked-out item.";
            else if (!checkout.Items.Select(item => item.EquipmentId).OrderBy(item => item)
                .SequenceEqual(assessments.Select(item => item.EquipmentId).OrderBy(item => item)))
                error = "The return assessment does not match the items on this checkout.";
            else if (!string.Equals(issueType, "No issue", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(notes) &&
                !(string.Equals(issueType, "Missing accessory", StringComparison.OrdinalIgnoreCase) && assessments.Any(item => item.Missing)))
                error = "Add a short note describing the reported issue.";

            if (error != null)
                return false;

            var record = new ReturnRecord
            {
                ReturnRecordId = InMemoryStore.ReturnRecords.Count == 0 ? 1 : InMemoryStore.ReturnRecords.Max(item => item.ReturnRecordId) + 1,
                CheckoutId = checkout.CheckoutId,
                ReturnedAt = returnedAt,
                IssueType = issueType,
                Notes = notes,
                PhotoPath = photoPath,
                ReturnedCondition = assessments.Count == 0 ? EquipmentCondition.Good : assessments[0].ConditionAtReturn,
                MissingAccessories = string.Join(", ", assessments.Where(item => item.Missing).Select(item =>
                {
                    Equipment missingItem = equipmentManager.GetAll().FirstOrDefault(equipment => equipment.EquipmentId == item.EquipmentId);
                    return missingItem == null ? "Equipment #" + item.EquipmentId : missingItem.Name;
                })),
                RequiresMaintenance = requestedStatus == EquipmentStatus.UnderMaintenance ||
                    assessments.Any(item => item.Missing || item.ConditionAtReturn == EquipmentCondition.Damaged)
            };

            var previousEquipment = new Dictionary<Equipment, Tuple<EquipmentStatus, EquipmentCondition>>();
            int oldMaintenanceCount = InMemoryStore.MaintenanceRequests.Count;

            foreach (ReturnItemAssessment assessment in assessments)
            {
                record.Items.Add(assessment);
                Equipment equipment = equipmentManager.GetAll().FirstOrDefault(item => item.EquipmentId == assessment.EquipmentId);
                if (equipment == null)
                    continue;

                previousEquipment[equipment] = Tuple.Create(equipment.Status, equipment.Condition);
                equipment.Condition = assessment.Missing ? EquipmentCondition.Missing : assessment.ConditionAtReturn;
                equipment.Status = assessment.Missing ? EquipmentStatus.Lost :
                    (assessment.ConditionAtReturn == EquipmentCondition.Damaged ? EquipmentStatus.UnderMaintenance : requestedStatus);

                if (!assessment.Missing && (assessment.ConditionAtReturn == EquipmentCondition.Damaged || requestedStatus == EquipmentStatus.UnderMaintenance))
                {
                    InMemoryStore.MaintenanceRequests.Add(new MaintenanceRequest
                    {
                        MaintenanceRequestId = NextMaintenanceId(),
                        EquipmentId = equipment.EquipmentId,
                        IssueDescription = string.IsNullOrWhiteSpace(notes)
                            ? (assessment.ConditionAtReturn == EquipmentCondition.Damaged ? "Damage reported during return." : "Sent to maintenance during return.")
                            : notes,
                        EquipmentStatusBeforeMaintenance = EquipmentStatus.Available,
                        Status = MaintenanceStatus.Reported,
                        ReportedAt = returnedAt
                    });
                }
            }

            checkout.ActualReturnDate = returnedAt;
            InMemoryStore.ReturnRecords.Add(record);
            try
            {
                InMemoryStore.Save();
            }
            catch (Exception ex)
            {
                checkout.ActualReturnDate = null;
                InMemoryStore.ReturnRecords.Remove(record);
                InMemoryStore.MaintenanceRequests.RemoveRange(oldMaintenanceCount, InMemoryStore.MaintenanceRequests.Count - oldMaintenanceCount);
                foreach (KeyValuePair<Equipment, Tuple<EquipmentStatus, EquipmentCondition>> previous in previousEquipment)
                {
                    previous.Key.Status = previous.Value.Item1;
                    previous.Key.Condition = previous.Value.Item2;
                }
                error = "The return could not be saved: " + ex.Message;
                return false;
            }
            return true;
        }

        private static int NextMaintenanceId()
        {
            return InMemoryStore.MaintenanceRequests.Count == 0 ? 1 : InMemoryStore.MaintenanceRequests.Max(item => item.MaintenanceRequestId) + 1;
        }
    }

    public sealed class MaintenanceManager
    {
        public bool CanStart(MaintenanceRequest request)
        {
            return request != null && request.EquipmentId > 0 && !string.IsNullOrWhiteSpace(request.IssueDescription);
        }

        public bool Create(MaintenanceRequest request, out string error)
        {
            error = null;
            if (!CanStart(request))
                error = "Select equipment and describe the maintenance issue.";
            else if (!InMemoryStore.Equipment.Any(item => item.EquipmentId == request.EquipmentId))
                error = "The selected equipment could not be found.";
            if (error != null)
                return false;

            request.MaintenanceRequestId = InMemoryStore.MaintenanceRequests.Count == 0 ? 1 : InMemoryStore.MaintenanceRequests.Max(item => item.MaintenanceRequestId) + 1;
            request.Status = request.ScheduledDate.HasValue ? MaintenanceStatus.Scheduled : MaintenanceStatus.Reported;
            InMemoryStore.MaintenanceRequests.Add(request);
            Equipment equipment = InMemoryStore.Equipment.First(item => item.EquipmentId == request.EquipmentId);
            EquipmentStatus previousStatus = equipment.Status;
            if (previousStatus == EquipmentStatus.CheckedOut || previousStatus == EquipmentStatus.Retired || previousStatus == EquipmentStatus.Lost)
            {
                InMemoryStore.MaintenanceRequests.Remove(request);
                error = "This equipment cannot be sent to maintenance in its current status.";
                return false;
            }
            request.EquipmentStatusBeforeMaintenance = previousStatus;
            equipment.Status = EquipmentStatus.UnderMaintenance;
            try
            {
                InMemoryStore.Save();
            }
            catch (Exception ex)
            {
                InMemoryStore.MaintenanceRequests.Remove(request);
                equipment.Status = previousStatus;
                error = "The work order could not be saved: " + ex.Message;
                return false;
            }
            return true;
        }

        public bool UpdateStatus(int requestId, MaintenanceStatus status, out string error)
        {
            error = null;
            MaintenanceRequest request = InMemoryStore.MaintenanceRequests.FirstOrDefault(item => item.MaintenanceRequestId == requestId);
            if (request == null)
            {
                error = "Select a work order first.";
                return false;
            }

            MaintenanceStatus previousStatus = request.Status;
            DateTime? previousCompletedDate = request.CompletedDate;
            request.Status = status;
            request.CompletedDate = status == MaintenanceStatus.Completed ? DateTime.Today : (DateTime?)null;
            Equipment equipment = InMemoryStore.Equipment.FirstOrDefault(item => item.EquipmentId == request.EquipmentId);
            EquipmentStatus previousEquipmentStatus = equipment == null ? EquipmentStatus.Available : equipment.Status;
            if (equipment != null)
                equipment.Status = status == MaintenanceStatus.Completed || status == MaintenanceStatus.Cancelled
                    ? request.EquipmentStatusBeforeMaintenance ?? EquipmentStatus.Available
                    : EquipmentStatus.UnderMaintenance;
            try
            {
                InMemoryStore.Save();
            }
            catch (Exception ex)
            {
                request.Status = previousStatus;
                request.CompletedDate = previousCompletedDate;
                if (equipment != null)
                    equipment.Status = previousEquipmentStatus;
                error = "The work order update could not be saved: " + ex.Message;
                return false;
            }
            return true;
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
