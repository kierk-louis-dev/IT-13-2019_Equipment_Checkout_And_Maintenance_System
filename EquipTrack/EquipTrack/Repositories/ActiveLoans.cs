using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;

namespace EquipTrack.Repositories
{
    internal static class ActiveLoans
    {
        // Project detached checkout rows. Never save this view back over the issued quantities.
        public static IList<Checkout> Remaining(IList<Checkout> loans, IEnumerable<ReturnRecord> receipts)
        {
            var closed = receipts.SelectMany(receipt => receipt.Items.Select(item =>
                new { receipt.CheckoutId, item.EquipmentId, item.UnitNumber }))
                .ToLookup(x => (x.CheckoutId, x.EquipmentId), x => x.UnitNumber);
            foreach (var loan in loans)
            {
                foreach (var item in loan.Items)
                {
                    var done = new HashSet<int>(closed[(loan.CheckoutId, item.EquipmentId)]);
                    if (done.Count == 0) continue;
                    item.OutstandingNumbers = Enumerable.Range(1, item.Quantity)
                        .Where(number => !done.Contains(0) && !done.Contains(number)).ToArray();
                    item.Quantity = item.OutstandingNumbers.Length;
                }
                loan.Items.RemoveAll(item => item.Quantity == 0);
            }
            return loans;
        }
    }
}
