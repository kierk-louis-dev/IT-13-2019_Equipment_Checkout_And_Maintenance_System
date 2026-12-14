using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    internal static class AcquisitionManager
    {
        private static string Key(string value) => Regex.Replace((value ?? "").ToUpperInvariant(), @"[\s\p{P}]+", "");

        internal static IEnumerable<Equipment> Search(IEnumerable<Equipment> catalog, string query)
        {
            var words = query.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            return catalog.Where(e => e.Status != EquipmentStatus.Retired && e.Status != EquipmentStatus.Lost &&
                words.All(w => Key($"{e.AssetTag} {e.Name} {e.Category} {e.Brand} {e.Model}").Contains(Key(w))));
        }

        internal static Equipment Similar(IEnumerable<Equipment> catalog, Equipment candidate)
        {
            string model = Key(candidate.Model);
            return catalog.FirstOrDefault(e => e.CategoryId == candidate.CategoryId &&
                Key(e.Brand) == Key(candidate.Brand) && Key(e.Model) == model &&
                (model.Length > 0 || Key(e.Name) == Key(candidate.Name)));
        }

        internal static string NextTag(IEnumerable<Equipment> catalog, string category)
        {
            string prefix;
            switch (Key(category))
            {
                case "NETWORKING": prefix = "NET"; break;
                case "DISPLAY": prefix = "DSP"; break;
                case "LIGHTING": prefix = "LGT"; break;
                default:
                    prefix = new string(Key(category).Where(char.IsLetterOrDigit).Take(3).ToArray());
                    if (prefix.Length == 0) prefix = "EQP";
                    break;
            }
            prefix += "-";
            int highest = 0;
            foreach (var item in catalog)
                if (item.AssetTag.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(item.AssetTag.Substring(prefix.Length), out int n))
                    highest = Math.Max(highest, n);
            return prefix + checked(highest + 1).ToString("D3");
        }

        internal static Acquisition Opening(Equipment e)
        {
            var serials = new string[e.Quantity];
            if (e.Quantity == 1) serials[0] = e.SerialNumber;
            return new Acquisition { EquipmentId = e.EquipmentId, Quantity = e.Quantity, FirstUnit = 1,
                States = Enumerable.Repeat("Active", e.Quantity).ToArray(), Serials = serials, PurchaseDate = e.PurchaseDate, WarrantyExpiry = e.WarrantyExpiry,
                UnitCost = e.Cost > 0 ? e.Cost : (decimal?)null, OpeningBalance = true, ReceivedAt = e.StorageLocation };
        }

        internal static List<Acquisition> History(Equipment item)
        {
            var batches = AcquisitionStore.For(item.EquipmentId);
            if (batches.Count == 0) batches.Add(Opening(item));
            return batches;
        }

        internal static bool Receive(Equipment candidate, Acquisition batch, bool separate, out string error)
        {
            if (!ServiceGuard.RequireAdmin(out error)) return false;
            if (batch.Quantity < 1 || batch.Quantity > 10000 || batch.Serials.Length > batch.Quantity)
                error = "Enter 1 to 10,000 units and at most one serial per unit.";
            else if (!batch.PurchaseDate.HasValue || batch.PurchaseDate.Value.Date > DateTime.Today ||
                batch.WarrantyExpiry < batch.PurchaseDate)
                error = "Check the purchase date and warranty expiry.";
            else if (!batch.UnitCost.HasValue || batch.UnitCost < 0)
                error = "Enter a nonnegative unit price.";
            else if (candidate.EquipmentId == 0 && string.IsNullOrWhiteSpace(candidate.Name))
                error = "Enter an equipment name.";
            if (error != null) return false;

            var serials = batch.Serials.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToArray();
            if (serials.Any(x => x.Length > 100) || serials.Distinct(StringComparer.OrdinalIgnoreCase).Count() != serials.Length)
            {
                error = "Use distinct serial numbers of up to 100 characters each.";
                return false;
            }
            batch.Serials = new string[batch.Quantity];
            Array.Copy(serials, batch.Serials, serials.Length);
            return ServiceGuard.Save(() =>
            {
                var catalog = RepositoryFactory.Equipment.GetAll();
                var room = RepositoryFactory.Locations.GetById(candidate.LocationId);
                if (room == null || !room.IsActive) throw new InvalidOperationException("Choose an active location.");
                batch.ReceivedAt = room.Name;
                Equipment item;
                int prior = 0;
                batch.FirstUnit = 1;
                if (candidate.EquipmentId == 0)
                {
                    var category = RepositoryFactory.EquipmentCategories.GetById(candidate.CategoryId);
                    if (category == null || !category.IsActive) throw new InvalidOperationException("Choose an active category.");
                    if (!separate && Similar(catalog, candidate) != null)
                        throw new InvalidOperationException("A matching model was registered. Review the match and try again.");
                    item = new Equipment { AssetTag = NextTag(catalog, category.Name), CategoryId = category.EquipmentCategoryId,
                        Name = candidate.Name.Trim(), Brand = candidate.Brand, Model = candidate.Model, Description = candidate.Description,
                        Quantity = batch.Quantity, LocationId = room.LocationId, StorageLocation = room.Name,
                        PurchaseDate = batch.PurchaseDate, WarrantyExpiry = batch.WarrantyExpiry, Cost = batch.UnitCost.Value,
                        SerialNumber = batch.Quantity == 1 ? batch.Serials[0] : null };
                    RepositoryFactory.Equipment.Add(item);
                }
                else
                {
                    item = catalog.Single(e => e.EquipmentId == candidate.EquipmentId);
                    if (item.Status == EquipmentStatus.Retired || item.Status == EquipmentStatus.Lost || item.LocationId != room.LocationId)
                        throw new InvalidOperationException("Recheck the equipment status and current storage location.");
                    var batches = AcquisitionStore.For(item.EquipmentId);
                    if (batches.Count == 0)
                    {
                        var opening = Opening(item);
                        AcquisitionStore.Add(opening);
                        batches.Add(opening);
                    }
                    if (serials.Intersect(batches.SelectMany(b => b.Serials).Append(item.SerialNumber), StringComparer.OrdinalIgnoreCase).Any())
                        throw new InvalidOperationException("A serial number already belongs to this model.");
                    prior = item.Quantity;
                    batch.FirstUnit = checked(batches.Max(b => b.FirstUnit + b.Quantity));

                }
                batch.EquipmentId = item.EquipmentId;
                AcquisitionStore.Add(batch);
                UnitStock.Refresh(item);
                EquipmentHistoryManager.Log(item.EquipmentId, "Acquisition", prior.ToString(), item.Quantity.ToString(),
                    $"{batch.BatchCode} • {batch.Quantity} units • {batch.Supplier} {batch.Receipt}".Trim());
            }, "The purchase", out error);
        }
    }
}
