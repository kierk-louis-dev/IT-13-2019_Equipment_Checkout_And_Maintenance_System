using System;
using System.Collections.Generic;
using System.Linq;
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

        /// <summary>
        /// Acquisition (isNew) or detail edit. Location, quantity and status of an existing item only change
        /// through Transfer, AdjustQuantity, WriteOff, Retire and the workflows.
        /// </summary>
        public bool SaveEquipment(Equipment edited, bool isNew, string reason, out string error)
        {
            if (!ServiceGuard.RequireAdmin(out error))
                return false;

            Equipment existing = isNew || edited == null ? null : GetById(edited.EquipmentId);
            if (!isNew && existing == null)
                error = "That equipment no longer exists.";
            else if (edited == null || string.IsNullOrWhiteSpace(edited.AssetTag) || string.IsNullOrWhiteSpace(edited.Name))
                error = "Asset tag and name are required.";
            else if (RepositoryFactory.EquipmentCategories.GetById(edited.CategoryId) == null)
                error = "Choose a category.";
            else if (isNew && RepositoryFactory.Locations.GetById(edited.LocationId) == null)
                error = "Choose a storage location.";
            else if (isNew && edited.Quantity < 1)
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
            if (error != null)
                return false;

            edited.AssetTag = edited.AssetTag.Trim();
            edited.Name = edited.Name.Trim();
            edited.Category = RepositoryFactory.EquipmentCategories.GetById(edited.CategoryId).Name;
            if (!isNew)
            {
                edited.LocationId = existing.LocationId;
                edited.StorageLocation = existing.StorageLocation;
                edited.Quantity = existing.Quantity;
                edited.Status = existing.Status;
            }
            else
            {
                edited.StorageLocation = RepositoryFactory.Locations.GetById(edited.LocationId).Name;
                edited.Status = EquipmentStatus.Available;
            }

            return ServiceGuard.Save(() =>
            {
                if (isNew)
                {
                    RepositoryFactory.Equipment.Add(edited);
                    EquipmentHistoryManager.Log(edited.EquipmentId, "Acquisition", string.Empty,
                        string.Format("{0} unit(s) at {1}, {2}, {3}", edited.Quantity, edited.StorageLocation, edited.Condition, edited.Status), reason.Trim());
                }
                else
                {
                    RepositoryFactory.Equipment.Update(edited);
                    if (edited.Condition != existing.Condition)
                        EquipmentHistoryManager.Log(edited.EquipmentId, "Condition", existing.Condition.ToString(), edited.Condition.ToString(), reason.Trim());
                }
            }, "The equipment", out error);
        }

        public bool Transfer(int equipmentId, int locationId, string reason, out string error)
        {
            Equipment item;
            if (!CanChange(equipmentId, reason, out item, out error))
                return false;
            Location location = RepositoryFactory.Locations.GetById(locationId);
            if (location == null || !location.IsActive)
                error = "Choose an active location.";
            else if (location.LocationId == item.LocationId)
                error = "The item is already at that location.";
            else if (IsCheckedOut(item))
                error = "A checked-out item cannot be transferred.";
            if (error != null)
                return false;

            string previous = item.StorageLocation;
            item.LocationId = location.LocationId;
            item.StorageLocation = location.Name;
            return ServiceGuard.Save(() =>
            {
                RepositoryFactory.Equipment.Update(item);
                EquipmentHistoryManager.Log(item.EquipmentId, "Location", previous, location.Name, reason.Trim());
            }, "The transfer", out error);
        }

        public bool AdjustQuantity(int equipmentId, int change, string reason, out string error)
        {
            Equipment item;
            if (!CanChange(equipmentId, reason, out item, out error))
                return false;
            if (change == 0 || item.Quantity + change < 1)
            {
                error = "The quantity must change and remain at one or more.";
                return false;
            }
            if (change < 0 && !CanReduce(item, -change, out error))
                return false;
            int previous = item.Quantity;
            item.Quantity += change;
            return ServiceGuard.Save(() =>
            {
                RepositoryFactory.Equipment.Update(item);
                EquipmentHistoryManager.Log(item.EquipmentId, "Quantity", previous.ToString(), item.Quantity.ToString(), reason.Trim());
            }, "The quantity change", out error);
        }

        /// <summary>Writes off some units, or retires the record when all of them are written off.</summary>
        public bool WriteOff(int equipmentId, int units, string reason, out string error)
        {
            Equipment item;
            if (!CanChange(equipmentId, reason, out item, out error))
                return false;
            if (units < 1 || units > item.Quantity)
                error = "Write off between 1 and " + item.Quantity + " unit(s).";
            else if (IsCheckedOut(item))
                error = "A checked-out item cannot be written off.";
            if (error != null)
                return false;

            if (units == item.Quantity)
                return RetireItem(item, "Write-off", "Written off: " + reason.Trim(), out error);

            if (!CanReduce(item, units, out error))
                return false;
            int previous = item.Quantity;
            item.Quantity -= units;
            return ServiceGuard.Save(() =>
            {
                RepositoryFactory.Equipment.Update(item);
                EquipmentHistoryManager.Log(item.EquipmentId, "Write-off", previous.ToString(), item.Quantity.ToString(), reason.Trim());
            }, "The write-off", out error);
        }

        public bool Retire(int equipmentId, string reason, out string error)
        {
            Equipment item;
            return CanChange(equipmentId, reason, out item, out error) && RetireItem(item, "Status", reason.Trim(), out error);
        }

        private static bool CanReduce(Equipment item, int units, out string error)
        {
            int free = new ReservationManager().FreeUnits(item, DateTime.Today, DateTime.MaxValue,
                0, out string reason);
            error = free < units ? reason ?? "Insufficient uncommitted stock." : null;
            return free >= units;
        }

        private bool RetireItem(Equipment item, string changeType, string reason, out string error)
        {
            error = null;
            if (IsCheckedOut(item))
                error = "A checked-out item cannot be retired.";
            else if (RepositoryFactory.Reservations.GetAll().Any(r => r.EquipmentId == item.EquipmentId &&
                r.ReturnDate.Date >= DateTime.Today && (r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Pending)))
                error = "Cancel the active or future reservation before retiring this item.";
            else if (RepositoryFactory.Maintenance.GetAll().Any(request => request.EquipmentId == item.EquipmentId &&
                MaintenanceManager.IsOpen(request.Status)))
                error = "Complete or cancel the open work order before retiring this item.";
            if (error != null)
                return false;

            EquipmentStatus previous = item.Status;
            item.Status = EquipmentStatus.Retired;
            return ServiceGuard.Save(() =>
            {
                RepositoryFactory.Equipment.Update(item);
                EquipmentHistoryManager.Log(item.EquipmentId, changeType, previous.ToString(), item.Status.ToString(), reason);
            }, "The retirement", out error);
        }

        private bool CanChange(int equipmentId, string reason, out Equipment item, out string error)
        {
            item = null;
            if (!ServiceGuard.RequireAdmin(out error))
                return false;
            item = GetById(equipmentId);
            if (item == null)
                error = "Select an equipment item first.";
            else if (item.Status == EquipmentStatus.Retired)
                error = "Retired items are kept for history and cannot be changed.";
            else if (string.IsNullOrWhiteSpace(reason))
                error = "A reason is required.";
            return error == null;
        }
    }
}
