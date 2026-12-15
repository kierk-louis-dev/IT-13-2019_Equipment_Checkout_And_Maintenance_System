using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlMaintenanceRepository : SqlRepository<MaintenanceRequest>, IMaintenanceRepository
    {
        protected override string SelectSql =>
            "SELECT MaintenanceRequestId, EquipmentId, IssueDescription, AssignedTechnician, ScheduledDate, CompletedDate, Cost, WorkPerformed, Status, EquipmentStatusBeforeMaintenance, ReportedAt, AffectedUnits, BlocksFromSchedule, Vendor " +
            "FROM dbo.MaintenanceRequest";

        protected override string IdColumn => "MaintenanceRequestId";

        protected override MaintenanceRequest Map(SqlDataReader reader)
        {
            return new MaintenanceRequest
            {
                MaintenanceRequestId = reader.Int("MaintenanceRequestId"),
                EquipmentId = reader.Int("EquipmentId"),
                IssueDescription = reader.Text("IssueDescription"),
                AssignedTechnician = reader.Text("AssignedTechnician"),
                ScheduledDate = reader.DateOrNull("ScheduledDate"),
                CompletedDate = reader.DateOrNull("CompletedDate"),
                Cost = reader.Money("Cost"),
                WorkPerformed = reader.Text("WorkPerformed"),
                Status = reader.Enum<MaintenanceStatus>("Status"),
                EquipmentStatusBeforeMaintenance = StatusOrNull(reader),
                ReportedAt = reader.Date("ReportedAt"),
                AffectedUnits = reader.IntOrNull("AffectedUnits"),
                BlocksFromSchedule = reader.Bool("BlocksFromSchedule"),
                Vendor = reader.Text("Vendor")
            };
        }

        protected override void LoadChildren(List<MaintenanceRequest> orders)
        {
            if (orders.Count == 0) return;
            var links = SqlDb.Query("SELECT MaintenanceRequestId,UnitNumber FROM dbo.MaintenanceUnit " +
                (orders.Count == 1 ? "WHERE MaintenanceRequestId=@id " : "") + "ORDER BY UnitNumber",
                r => new { Id = r.Int("MaintenanceRequestId"), Number = r.Int("UnitNumber") },
                SqlDb.P("@id", orders[0].MaintenanceRequestId)).ToLookup(x => x.Id, x => x.Number);
            foreach (var order in orders) order.UnitNumbers = links[order.MaintenanceRequestId].ToArray();
        }

        private static EquipmentStatus? StatusOrNull(SqlDataReader reader)
        {
            string value = reader.Text("EquipmentStatusBeforeMaintenance");
            return value == null ? (EquipmentStatus?)null : (EquipmentStatus)Enum.Parse(typeof(EquipmentStatus), value);
        }

        public override void Add(MaintenanceRequest item)
        {
            item.MaintenanceRequestId = SqlDb.Insert(
                "INSERT INTO dbo.MaintenanceRequest (EquipmentId, IssueDescription, AssignedTechnician, ScheduledDate, CompletedDate, Cost, WorkPerformed, Status, EquipmentStatusBeforeMaintenance, ReportedAt, AffectedUnits, BlocksFromSchedule, Vendor) " +
                "OUTPUT INSERTED.MaintenanceRequestId VALUES (@EquipmentId, @IssueDescription, @AssignedTechnician, @ScheduledDate, @CompletedDate, @Cost, @WorkPerformed, @Status, @EquipmentStatusBeforeMaintenance, @ReportedAt, @Units, @scheduledOnly, @Vendor)",
                Parameters(item));
            if (item.UnitNumbers.Length > 0)
                SqlDb.Execute(@"INSERT dbo.MaintenanceUnit (MaintenanceRequestId,EquipmentId,UnitNumber)
                    SELECT @id,@asset,CONVERT(int,[value]) FROM OPENJSON(@numbers)",
                    SqlDb.P("@id",item.MaintenanceRequestId), SqlDb.P("@asset",item.EquipmentId),
                    SqlDb.P("@numbers",System.Text.Json.JsonSerializer.Serialize(item.UnitNumbers)));
        }

        public override void Update(MaintenanceRequest item)
        {
            ExecuteUpdate(
                "UPDATE dbo.MaintenanceRequest SET EquipmentId = @EquipmentId, IssueDescription = @IssueDescription, AssignedTechnician = @AssignedTechnician, ScheduledDate = @ScheduledDate, CompletedDate = @CompletedDate, Cost = @Cost, WorkPerformed = @WorkPerformed, Status = @Status, EquipmentStatusBeforeMaintenance = @EquipmentStatusBeforeMaintenance, ReportedAt = @ReportedAt, AffectedUnits = @Units, Vendor = @Vendor " +
                "WHERE MaintenanceRequestId = @MaintenanceRequestId",
                Parameters(item));
        }

        private static SqlParameter[] Parameters(MaintenanceRequest item)
        {
            return new[]
            {
                SqlDb.P("@MaintenanceRequestId", item.MaintenanceRequestId),
                SqlDb.P("@EquipmentId", item.EquipmentId),
                SqlDb.P("@IssueDescription", item.IssueDescription),
                SqlDb.P("@AssignedTechnician", item.AssignedTechnician),
                SqlDb.P("@ScheduledDate", item.ScheduledDate),
                SqlDb.P("@CompletedDate", item.CompletedDate),
                SqlDb.P("@Cost", item.Cost),
                SqlDb.P("@WorkPerformed", item.WorkPerformed),
                SqlDb.P("@Status", item.Status.ToString()),
                SqlDb.P("@EquipmentStatusBeforeMaintenance", item.EquipmentStatusBeforeMaintenance?.ToString()),
                SqlDb.P("@ReportedAt", item.ReportedAt),
                SqlDb.P("@scheduledOnly", item.BlocksFromSchedule),
                SqlDb.P("@Units", item.AffectedUnits),
                SqlDb.P("@Vendor", item.Vendor)
            };
        }
    }
}
