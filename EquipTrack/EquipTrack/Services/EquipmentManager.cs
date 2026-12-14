using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Drawing;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    public sealed class EquipmentManager
    {
        public IList<Equipment> GetAll()
        {
            return RepositoryFactory.Equipment.GetAll();
        }

        public Equipment GetById(int equipmentId)
        {
            return RepositoryFactory.Equipment.GetById(equipmentId);
        }

        public Equipment FindByAssetTag(string assetTag)
        {
            return RepositoryFactory.Equipment.FindByAssetTag(assetTag);
        }

        public IList<Equipment> Search(string search, string category, string location, EquipmentStatus? status)
        {
            IEnumerable<Equipment> query = GetAll();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(item => (item.AssetTag ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (item.Name ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            if (category != null)
                query = query.Where(item => string.Equals(item.Category, category, StringComparison.OrdinalIgnoreCase));
            if (location != null)
                query = query.Where(item => string.Equals(item.StorageLocation, location, StringComparison.OrdinalIgnoreCase));
            query = ReservationManager.InventoryToday(query);
            if (status.HasValue)
                query = query.Where(item => item.Status == status.Value);
            return query.ToList();
        }

        public bool IsCheckedOut(Equipment item)
        {
            return item.Status == EquipmentStatus.CheckedOut || RepositoryFactory.Checkouts.GetActive()
                .Any(checkout => checkout.Items.Any(line => line.EquipmentId == item.EquipmentId));
        }

        // Re-read the record inside the transaction. Only the fields named here can be changed.
        internal bool UpdateDetails(Equipment original, string description, EquipmentCondition condition,
            Image replacement, bool removePhoto, string reason, out string error)
        {
            error = null;
            if (!Session.IsSignedIn || original == null)
                error = "Sign in and select equipment first.";
            else if (!Session.IsAdmin && condition != original.Condition)
                error = "Staff can change condition through assessment only.";
            else if ((description ?? "").Length > 1000 || (reason ?? "").Length > 1000)
                error = "Use up to 1,000 characters per field.";
            else if (condition != original.Condition && string.IsNullOrWhiteSpace(reason))
                error = "Enter a reason for the condition change.";
            if (error != null) return false;

            string created = null;
            bool saved = ServiceGuard.Save(() =>
            {
                var current = GetById(original.EquipmentId);
                if (current == null || current.Status == EquipmentStatus.Retired || current.Status == EquipmentStatus.Lost)
                    throw new InvalidOperationException("This item is no longer editable.");
                if (current.Description != original.Description || current.PhotoPath != original.PhotoPath ||
                    current.Condition != original.Condition)
                    throw new InvalidOperationException("Details changed. Reopen the editor to review the current record.");

                string next = description?.Trim() ?? "";
                string note = reason?.Trim();
                string photo = removePhoto ? null : current.PhotoPath;
                if (replacement != null)
                {
                    string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "EquipTrack", "Photos");
                    Directory.CreateDirectory(folder);
                    created = Path.Combine(folder, $"equipment-{current.EquipmentId}-{Guid.NewGuid():N}.png");
                    replacement.Save(created, System.Drawing.Imaging.ImageFormat.Png);
                    photo = created;
                }
                if ((current.Description ?? "") != next)
                    EquipmentHistoryManager.Log(current.EquipmentId, "Description", current.Description, next, note);
                if (current.PhotoPath != photo)
                    EquipmentHistoryManager.Log(current.EquipmentId, "Photo", current.PhotoPath, photo, note);
                if (current.Condition != condition)
                    EquipmentHistoryManager.Log(current.EquipmentId, "Condition", current.Condition.ToString(), condition.ToString(), note);
                current.Description = next;
                current.PhotoPath = photo;
                current.Condition = condition;
                RepositoryFactory.Equipment.Update(current);
            }, "Equipment details", out error);
            if (!saved && created != null)
            {
                try { File.Delete(created); }
                catch (IOException) { error += " Could not remove the unused photo."; }
                catch (UnauthorizedAccessException) { error += " Could not remove the unused photo."; }
            }
            return saved;
        }

        // Pass the original full record from the editor to change stock or location.
        // Detail-only callers may have a status row with just a subset of the units.
        public bool SaveEquipment(Equipment edited, bool isNew, string reason, out string error, Equipment original = null)
        {
            if (!ServiceGuard.RequireAdmin(out error))
                return false;

            string validation = null;
            if (!ServiceGuard.Save(() => SaveValidated(edited, isNew, original, reason, out validation),
                "The equipment", out error))
                return false;
            error = validation;
            return error == null;
        }

        private void SaveValidated(Equipment edited, bool isNew, Equipment original, string reason, out string error)
        {
            error = null;
            Equipment existing = isNew || edited == null ? null : GetById(edited.EquipmentId);
            if (!isNew && existing == null)
                error = "That equipment no longer exists.";
            else if (!isNew && existing.Status == EquipmentStatus.Retired)
                error = "Retired equipment is kept for history.";
            else if (!isNew && (edited.AssetTag != existing.AssetTag || edited.Name != existing.Name ||
                edited.CategoryId != existing.CategoryId || edited.Brand != existing.Brand || edited.Model != existing.Model ||
                edited.SerialNumber != existing.SerialNumber || edited.PurchaseDate != existing.PurchaseDate ||
                edited.WarrantyExpiry != existing.WarrantyExpiry || edited.Cost != existing.Cost || edited.PhotoPath != existing.PhotoPath))
                error = "Identity and purchase details are locked. Use the Photo tab to change photos.";
            else if (!isNew && original != null && (original.EquipmentId != existing.EquipmentId ||
                original.Quantity != existing.Quantity || original.LocationId != existing.LocationId ||
                original.Condition != existing.Condition))
                error = "Stock, location or condition changed. Reopen the editor to review the latest values.";
            else if (edited == null || string.IsNullOrWhiteSpace(edited.AssetTag) || string.IsNullOrWhiteSpace(edited.Name))
                error = "Asset tag and name are required.";
            else if (RepositoryFactory.EquipmentCategories.GetById(edited.CategoryId) == null)
                error = "Choose a category.";
            else if (isNew && RepositoryFactory.Locations.GetById(edited.LocationId) == null)
                error = "Choose a storage location.";
            else if ((isNew || original != null) && edited.Quantity < 1)
                error = "Quantity must be at least one.";
            else if (edited.Cost < 0)
                error = "Cost cannot be negative.";
            else if (edited.PurchaseDate.HasValue && edited.WarrantyExpiry.HasValue && edited.WarrantyExpiry.Value.Date < edited.PurchaseDate.Value.Date)
                error = "Warranty expiry cannot be earlier than the purchase date.";
            else if (isNew && string.IsNullOrWhiteSpace(reason))
                error = "Give a reason or reference for this acquisition.";
            else if (!isNew && edited.Condition != existing.Condition && string.IsNullOrWhiteSpace(reason))
                error = "Give a reason for the condition change.";
            else
            {
                Equipment duplicate = FindByAssetTag(edited.AssetTag.Trim());
                if (duplicate != null && (isNew || duplicate.EquipmentId != edited.EquipmentId))
                    error = "That asset tag is already in use.";
            }
            if (error != null) return;

            bool adjust = !isNew && original != null && edited.Quantity != existing.Quantity;
            bool move = !isNew && original != null && edited.LocationId != existing.LocationId;
            if ((adjust || move) && string.IsNullOrWhiteSpace(reason))
            {
                error = "Enter a reason for the stock or location change.";
                return;
            }
            if (adjust && edited.Quantity < existing.Quantity &&
                !CanReduce(existing, existing.Quantity - edited.Quantity, out error))
                return;
            if (move && !ValidateTransfer(existing, edited.LocationId, out error))
                return;

            edited.AssetTag = edited.AssetTag.Trim();
            edited.Name = edited.Name.Trim();
            edited.Category = RepositoryFactory.EquipmentCategories.GetById(edited.CategoryId).Name;
            if (!isNew)
            {
                if (!move) edited.LocationId = existing.LocationId;
                edited.StorageLocation = move ? RepositoryFactory.Locations.GetById(edited.LocationId).Name : existing.StorageLocation;
                if (!adjust) edited.Quantity = existing.Quantity;
                edited.Status = existing.Status;
            }
            else
            {
                edited.StorageLocation = RepositoryFactory.Locations.GetById(edited.LocationId).Name;
                edited.Status = EquipmentStatus.Available;
            }

            if (isNew)
            {
                RepositoryFactory.Equipment.Add(edited);
                UnitStock.Initialize(edited);
                EquipmentHistoryManager.Log(edited.EquipmentId, "Acquisition", string.Empty,
                    string.Format("{0} unit(s) at {1}, {2}, {3}", edited.Quantity, edited.StorageLocation, edited.Condition, edited.Status), reason.Trim());
                return;
            }

            int previousQuantity = existing.Quantity;
            if (adjust) UnitStock.Correct(existing, edited.Quantity);
            RepositoryFactory.Equipment.Update(edited);
            if ((existing.Description ?? "") != (edited.Description ?? ""))
                EquipmentHistoryManager.Log(edited.EquipmentId, "Description", existing.Description, edited.Description, reason?.Trim());
            if (adjust)
                EquipmentHistoryManager.Log(edited.EquipmentId, "Quantity", previousQuantity.ToString(), edited.Quantity.ToString(), reason.Trim());
            if (move)
                EquipmentHistoryManager.Log(edited.EquipmentId, "Location", existing.StorageLocation, edited.StorageLocation, reason.Trim());
            if (edited.Condition != existing.Condition)
                EquipmentHistoryManager.Log(edited.EquipmentId, "Condition", existing.Condition.ToString(), edited.Condition.ToString(), reason.Trim());
        }

        private bool ValidateTransfer(Equipment item, int locationId, out string error)
        {
            error = null;
            Location location = RepositoryFactory.Locations.GetById(locationId);
            if (location == null || !location.IsActive)
                error = "Choose an active location.";
            else if (location.LocationId == item.LocationId)
                error = "The item is already at that location.";
            else if (IsCheckedOut(item))
                error = "A checked-out item cannot be transferred.";
            return error == null;
        }

        // Validate the current record and commitments under the same lock as the unit changes.
        private bool Change(int id, string reason, int? expected, Func<Equipment, string> apply, out string error, bool transfer = false)
        {
            string validation = null;
            if (!ServiceGuard.Save(() =>
            {
                if (!CanChange(id, reason, transfer, out Equipment item, out validation)) return;
                if (expected.HasValue && expected.Value != item.Quantity)
                    validation = "Stock changed. Reopen this dialog to review the units.";
                else
                    validation = apply(item);
            }, "The inventory change", out error)) return false;
            error = validation;
            return error == null;
        }

        public bool Transfer(int equipmentId, int locationId, string reason, out string error, int? expected = null)
        {
            return Change(equipmentId, reason, expected, item =>
            {
                if (!ValidateTransfer(item, locationId, out string failure)) return failure;
                Location location = RepositoryFactory.Locations.GetById(locationId);
                string previous = item.StorageLocation;
                item.LocationId = location.LocationId;
                item.StorageLocation = location.Name;
                RepositoryFactory.Equipment.Update(item);
                EquipmentHistoryManager.Log(item.EquipmentId, "Location", previous, location.Name, reason.Trim());
                return null;
            }, out error, transfer: true);
        }

        public bool AdjustQuantity(int equipmentId, int change, string reason, out string error,
            int[] selected = null, int? expected = null)
        {
            return Change(equipmentId, reason, expected, item =>
            {
                if (change == 0 || (long)item.Quantity + change < 1)
                    return "Keep at least one unit or retire the equipment.";
                if (change < 0 && !CanReduce(item, -change, out string failure)) return failure;
                int previous = item.Quantity;
                UnitStock.Correct(item, checked(previous + change), selected);
                EquipmentHistoryManager.Log(item.EquipmentId, "Quantity", previous.ToString(), item.Quantity.ToString(), reason.Trim());
                return null;
            }, out error);
        }

        public bool WriteOff(int equipmentId, int units, string reason, out string error,
            int[] selected = null, int? expected = null)
        {
            return Change(equipmentId, reason, expected, item =>
            {
                if (units < 1 || units > item.Quantity) return "Choose valid units to write off.";
                if (IsCheckedOut(item)) return "A checked-out item cannot be written off.";
                if (units == item.Quantity) return RetireItem(item, "Write-off", "Written off: " + reason.Trim(), selected);
                if (!CanReduce(item, units, out string failure)) return failure;
                int previous = item.Quantity;
                UnitStock.Remove(item, units, "Written off", selected);
                EquipmentHistoryManager.Log(item.EquipmentId, "Write-off", previous.ToString(), item.Quantity.ToString(), reason.Trim());
                return null;
            }, out error);
        }

        public bool Retire(int equipmentId, string reason, out string error, int? expected = null)
        {
            return Change(equipmentId, reason, expected, item => RetireItem(item, "Status", reason.Trim(), null), out error);
        }

        private static bool CanReduce(Equipment item, int units, out string error)
        {
            int free = new ReservationManager().FreeUnits(item, DateTime.Today, DateTime.MaxValue,
                0, out string reason);
            error = free < units ? reason ?? "Insufficient uncommitted stock." : null;
            return free >= units;
        }

        private string RetireItem(Equipment item, string changeType, string reason, int[] selected)
        {
            string error = null;
            if (IsCheckedOut(item))
                error = "A checked-out item cannot be retired.";
            else if (RepositoryFactory.Reservations.GetAll().Any(r => r.EquipmentId == item.EquipmentId &&
                r.ReturnDate.Date >= DateTime.Today && (r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Pending)))
                error = "Cancel the active or future reservation before retiring this item.";
            else if (RepositoryFactory.Maintenance.GetAll().Any(request => request.EquipmentId == item.EquipmentId &&
                MaintenanceManager.IsOpen(request.Status)))
                error = "Complete or cancel the open work order before retiring this item.";
            if (error != null) return error;
            EquipmentStatus previous = item.Status;
            item.Status = EquipmentStatus.Retired;
            UnitStock.Remove(item, item.Quantity, changeType == "Write-off" ? "Written off" : "Retired", selected);
            RepositoryFactory.Equipment.Update(item);
            EquipmentHistoryManager.Log(item.EquipmentId, changeType, previous.ToString(), item.Status.ToString(), reason);
            return null;
        }

        private bool CanChange(int equipmentId, string reason, bool transfer, out Equipment item, out string error)
        {
            item = null;
            error = null;
            if (!(transfer && Session.IsSignedIn) && !ServiceGuard.RequireAdmin(out error))
                return false;
            item = GetById(equipmentId);
            if (item == null)
                error = "Select an equipment item first.";
            else if (item.Status == EquipmentStatus.Retired || item.Status == EquipmentStatus.Lost)
                error = "Retired or lost items are kept for history and cannot be changed.";
            else if (string.IsNullOrWhiteSpace(reason))
                error = "A reason is required.";
            return error == null;
        }
    }
}
