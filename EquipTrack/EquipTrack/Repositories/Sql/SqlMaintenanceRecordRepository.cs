using System;
using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    // EquipmentId comes from the parent request and is not stored on the record.
    public sealed class SqlMaintenanceRecordRepository : SqlRepository<MaintenanceRecord>, IMaintenanceRecordRepository
    {
        protected override string SelectSql =>
            "SELECT m.MaintenanceRecordId, m.MaintenanceRequestId, r.EquipmentId, m.CompletedDate, m.Technician, m.Vendor, m.Cost, m.WorkPerformed " +
            "FROM dbo.MaintenanceRecord m INNER JOIN dbo.MaintenanceRequest r ON r.MaintenanceRequestId = m.MaintenanceRequestId";

        protected override string IdColumn => "m.MaintenanceRecordId";

        protected override MaintenanceRecord Map(SqlDataReader reader)
        {
            return new MaintenanceRecord
            {
                MaintenanceRecordId = reader.Int("MaintenanceRecordId"),
                MaintenanceRequestId = reader.Int("MaintenanceRequestId"),
                EquipmentId = reader.Int("EquipmentId"),
                CompletedDate = reader.Date("CompletedDate"),
                Technician = reader.Text("Technician"),
                Vendor = reader.Text("Vendor"),
                Cost = reader.Money("Cost"),
                WorkPerformed = reader.Text("WorkPerformed")
            };
        }

        public override void Add(MaintenanceRecord item)
        {
            item.MaintenanceRecordId = SqlDb.Insert(
                "INSERT INTO dbo.MaintenanceRecord (MaintenanceRequestId, CompletedDate, Technician, Vendor, Cost, WorkPerformed) " +
                "OUTPUT INSERTED.MaintenanceRecordId VALUES (@MaintenanceRequestId, @CompletedDate, @Technician, @Vendor, @Cost, @WorkPerformed)",
                Parameters(item));
        }

        public override void Update(MaintenanceRecord item)
        {
            ExecuteUpdate(
                "UPDATE dbo.MaintenanceRecord SET MaintenanceRequestId = @MaintenanceRequestId, CompletedDate = @CompletedDate, Technician = @Technician, Vendor = @Vendor, Cost = @Cost, WorkPerformed = @WorkPerformed " +
                "WHERE MaintenanceRecordId = @MaintenanceRecordId",
                Parameters(item));
        }

        private static SqlParameter[] Parameters(MaintenanceRecord item)
        {
            return new[]
            {
                SqlDb.P("@MaintenanceRecordId", item.MaintenanceRecordId),
                SqlDb.P("@MaintenanceRequestId", item.MaintenanceRequestId),
                SqlDb.P("@CompletedDate", (object)item.CompletedDate ?? DateTime.Today),
                SqlDb.P("@Technician", item.Technician),
                SqlDb.P("@Vendor", item.Vendor),
                SqlDb.P("@Cost", item.Cost),
                SqlDb.P("@WorkPerformed", item.WorkPerformed)
            };
        }
    }
}
