using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using EquipTrack.Models;

namespace EquipTrack.Repositories
{
    internal static class AcquisitionStore
    {
        public static List<Acquisition> For(int id)
        {
            if (!RepositoryFactory.IsUsingSql)
                return InMemoryStore.Acquisitions.Where(b => b.EquipmentId == id).Select(b => InMemoryStore.Clone(b)).ToList();

            var batches = SqlDb.Query("SELECT * FROM dbo.EquipmentAcquisition WHERE EquipmentId=@id ORDER BY AcquisitionId",
                r => new Acquisition {
                    IsCorrection = r.Bool("IsCorrection"), EquipmentId = id, AcquisitionId = r.Int("AcquisitionId"), Quantity = r.Int("Quantity"),
                    PurchaseDate = r.DateOrNull("PurchaseDate"), WarrantyExpiry = r.DateOrNull("WarrantyExpiry"),
                    UnitCost = r.MoneyOrNull("UnitCost"), Supplier = r.Text("Supplier"), Receipt = r.Text("Receipt"),
                    ReceivedAt = r.Text("ReceivedAt"), OpeningBalance = r.Bool("OpeningBalance")
                }, SqlDb.P("@id", id));
            var units = SqlDb.Query("SELECT AcquisitionId, UnitNumber, SerialNumber, StockState FROM dbo.EquipmentUnit WHERE EquipmentId=@id ORDER BY UnitNumber",
                r => new { Batch = r.Int("AcquisitionId"), Number = r.Int("UnitNumber"), State = r.Text("StockState"), Serial = r.Text("SerialNumber") },
                SqlDb.P("@id", id)).ToLookup(u => u.Batch);
            foreach (var batch in batches)
            {
                var rows = units[batch.AcquisitionId];
                batch.FirstUnit = rows.First().Number;
                batch.States = rows.Select(u => u.State).ToArray();
                batch.Serials = rows.Select(u => u.Serial).ToArray();
            }
            return batches;
        }

        // Called inside the same transaction as the inventory update.
        public static void Add(Acquisition b)
        {
            b.States = Enumerable.Repeat("Active", b.Quantity).ToArray();
            if (!RepositoryFactory.IsUsingSql)
            {
                b.AcquisitionId = InMemoryStore.Acquisitions.Select(x => x.AcquisitionId).DefaultIfEmpty().Max() + 1;
                InMemoryStore.Acquisitions.Add(InMemoryStore.Clone(b));
                return;
            }
            b.AcquisitionId = SqlDb.Insert(@"INSERT dbo.EquipmentAcquisition
                (EquipmentId, Quantity, PurchaseDate, WarrantyExpiry, UnitCost, Supplier, Receipt, ReceivedAt, OpeningBalance, IsCorrection)
                OUTPUT INSERTED.AcquisitionId VALUES (@id,@qty,@date,@expiry,@price,@supplier,@receipt,@room,@opening,@correction)",
                SqlDb.P("@id", b.EquipmentId), SqlDb.P("@qty", b.Quantity), SqlDb.P("@date", b.PurchaseDate),
                SqlDb.P("@expiry", b.WarrantyExpiry), SqlDb.P("@price", b.UnitCost), SqlDb.P("@supplier", b.Supplier),
                SqlDb.P("@receipt", b.Receipt), SqlDb.P("@room", b.ReceivedAt), SqlDb.P("@opening", b.OpeningBalance), SqlDb.P("@correction", b.IsCorrection));
            SqlDb.Execute(@"INSERT dbo.EquipmentUnit (EquipmentId, AcquisitionId, UnitNumber, SerialNumber)
                SELECT @id,@batch,@first+CONVERT(int,[key]),[value] FROM OPENJSON(@serials)",
                SqlDb.P("@id", b.EquipmentId), SqlDb.P("@batch", b.AcquisitionId), SqlDb.P("@first", b.FirstUnit),
                SqlDb.P("@serials", JsonSerializer.Serialize(b.Serials)));
        }
    }
}
