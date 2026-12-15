using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    internal static class UnitTracking
    {
        internal static string Labels(string tag, IEnumerable<int> numbers)
        {
            var ids = numbers.Select(n => $"{tag}-{n:D3}").ToArray();
            return ids.Length == 0 ? "Unit ID not recorded" : string.Join(", ", ids);
        }

        internal static Dictionary<int, string> UnitLabels(Equipment item)
        {
            var result = new Dictionary<int, string>();
            foreach (var batch in AcquisitionManager.History(item))
                for (int i = 0; i < batch.Quantity; i++)
                {
                    int number = batch.FirstUnit + i;
                    string serial = batch.Serials[i];
                    result[number] = $"{item.AssetTag}-{number:D3}" +
                        (string.IsNullOrWhiteSpace(serial) ? "" : " • S/N " + serial);
                }
            return result;
        }

        // A scheduled appointment allows an earlier loan ending before the appointment.
        // An unresolved legacy assignment must not be guessed.
        internal static HashSet<int> Busy(int id, DateTime through, int? exceptOrder = null)
        {
            var blocked = new HashSet<int>();
            foreach (var item in WorkflowData.Checkouts.GetActive().SelectMany(c => c.Items).Where(i => i.EquipmentId == id))
            {
                var outstanding = item.StockNumbers();
                if (outstanding.Length != item.Quantity) return UnitStock.Active(id).Select(u => u.Number).ToHashSet();
                blocked.UnionWith(outstanding);
            }
            foreach (var order in WorkflowData.Maintenance.GetAll().Where(m => m.EquipmentId == id &&
                m.MaintenanceRequestId != exceptOrder && MaintenanceManager.Blocks(m, through)))
            {
                if (order.UnitNumbers.Length == 0) return UnitStock.Active(id).Select(u => u.Number).ToHashSet();
                blocked.UnionWith(order.UnitNumbers);
            }
            return blocked;
        }

        internal static (int Number, string Serial)[] Available(int id, DateTime through)
        {
            var blocked = Busy(id, through);
            return UnitStock.Active(id).Where(u => !blocked.Contains(u.Number)).OrderBy(u => u.Number).ToArray();
        }

        internal static bool Valid(int[] chosen, int count, IEnumerable<int> free)
        {
            return chosen != null && count > 0 && chosen.Length == count && chosen.Intersect(free).Count() == count;
        }
    }
}
