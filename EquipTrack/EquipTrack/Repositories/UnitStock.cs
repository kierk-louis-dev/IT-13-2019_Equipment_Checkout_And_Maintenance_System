using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack.Repositories
{
    // All mutations run inside the inventory operation's transaction.
    internal static class UnitStock
    {
        internal static void Initialize(Equipment item)
        {
            AcquisitionStore.Add(AcquisitionManager.Opening(item));
            if (item.Status == EquipmentStatus.Lost || item.Status == EquipmentStatus.Retired)
                Remove(item, item.Quantity, item.Status.ToString());
            else Refresh(item);
        }

        internal static void Refresh(Equipment item)
        {
            if (RepositoryFactory.IsUsingSql)
                item.Quantity = RepositoryFactory.Equipment.GetById(item.EquipmentId).Quantity;
            else
            {
                item.Quantity = InMemoryStore.Acquisitions.Where(b => b.EquipmentId == item.EquipmentId)
                    .Sum(b => b.States.Count(state => state == "Active"));
                InMemoryStore.Equipment.Single(e => e.EquipmentId == item.EquipmentId).Quantity = item.Quantity;
            }
        }

        internal static void Correct(Equipment item, int target, int[] selected = null)
        {
            if (target < item.Quantity)
                Remove(item, item.Quantity - target, "Count correction", selected);
            else if (target > item.Quantity)
            {
                int count = target - item.Quantity;
                if (count > 10000) throw new InvalidOperationException("Correct up to 10,000 units at a time.");
                var batches = AcquisitionStore.For(item.EquipmentId);
                AcquisitionStore.Add(new Acquisition { EquipmentId = item.EquipmentId, IsCorrection = true,
                    Quantity = count, ReceivedAt = item.StorageLocation, Serials = new string[count],
                    FirstUnit = checked(batches.Max(b => b.FirstUnit + b.Quantity)) });
                Refresh(item);
            }
            if (item.Quantity != target) throw new InvalidOperationException("Stock changed. Review the units again.");
        }

        internal static IEnumerable<(int Number, string Serial)> Active(int id)
        {
            foreach (var batch in AcquisitionStore.For(id))
                for (int i = 0; i < batch.Quantity; i++)
                    if (batch.States[i] == "Active") yield return (batch.FirstUnit + i, batch.Serials[i]);
        }

        internal static void Remove(Equipment item, int count, string state, int[] selected = null)
        {
            var active = Active(item.EquipmentId).ToList();
            var numbers = selected ?? active.OrderBy(u => !string.IsNullOrEmpty(u.Serial))
                .ThenByDescending(u => u.Number).Take(count).Select(u => u.Number).ToArray();
            if (active.Count != item.Quantity || numbers.Length != count ||
                numbers.Intersect(active.Select(u => u.Number)).Count() != count)
                throw new InvalidOperationException("Review the unit selection and current stock.");
            if (state != "Lost" && numbers.Any(UnitTracking.Busy(item.EquipmentId, DateTime.MaxValue).Contains))
                throw new InvalidOperationException("Borrowed units and units assigned to maintenance cannot be removed.");
            if (RepositoryFactory.IsUsingSql)
                SqlDb.Execute(@"UPDATE dbo.EquipmentUnit SET StockState=@state WHERE EquipmentId=@id
                    AND StockState='Active' AND UnitNumber IN (SELECT CONVERT(int,value) FROM OPENJSON(@ids))",
                    SqlDb.P("@state", state), SqlDb.P("@id", item.EquipmentId), SqlDb.P("@ids", JsonSerializer.Serialize(numbers)));
            else
            {
                var ids = new HashSet<int>(numbers);
                foreach (var batch in InMemoryStore.Acquisitions.Where(b => b.EquipmentId == item.EquipmentId))
                    for (int i = 0; i < batch.Quantity; i++)
                        if (ids.Contains(batch.FirstUnit + i)) batch.States[i] = state;
            }
            Refresh(item);
            if (item.Quantity != active.Count - count) throw new InvalidOperationException("Unit count changed. Try again.");
        }
    }
}
