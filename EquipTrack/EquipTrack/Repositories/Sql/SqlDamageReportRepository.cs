using System.Collections.Generic;
using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    // Resolved is not stored: it is derived from Status.
    public sealed class SqlDamageReportRepository : SqlRepository<DamageReport>, IDamageReportRepository
    {
        protected override string SelectSql =>
            "SELECT DamageReportId, EquipmentId, CheckoutId, Description, Charge, ReportedAt, Status, ResolutionNotes, ReviewedByUserId " +
            "FROM dbo.DamageReport";

        protected override string IdColumn => "DamageReportId";

        protected override DamageReport Map(SqlDataReader reader)
        {
            return new DamageReport
            {
                DamageReportId = reader.Int("DamageReportId"),
                EquipmentId = reader.Int("EquipmentId"),
                CheckoutId = reader.IntOrNull("CheckoutId"),
                Description = reader.Text("Description"),
                Charge = reader.MoneyOrNull("Charge"),
                ReportedAt = reader.Date("ReportedAt"),
                Status = reader.Text("Status"),
                ResolutionNotes = reader.Text("ResolutionNotes"),
                ReviewedByUserId = reader.IntOrNull("ReviewedByUserId")
            };
        }

        // Status wins. Resolved is used only when no status was given.
        private static string StatusOf(DamageReport item)
        {
            if (!string.IsNullOrWhiteSpace(item.Status))
                return item.Status;
            return item.Resolved ? "Resolved" : "Open";
        }

        protected override void LoadChildren(List<DamageReport> reports)
        {
            foreach (DamageReport report in reports)
                report.Resolved = report.Status == "Resolved";
        }

        public override void Add(DamageReport item)
        {
            item.DamageReportId = SqlDb.Insert(
                "INSERT INTO dbo.DamageReport (EquipmentId, CheckoutId, Description, Charge, ReportedAt, Status, ResolutionNotes, ReviewedByUserId) " +
                "OUTPUT INSERTED.DamageReportId VALUES (@EquipmentId, @CheckoutId, @Description, @Charge, @ReportedAt, @Status, @ResolutionNotes, @ReviewedByUserId)",
                Parameters(item));
        }

        public override void Update(DamageReport item)
        {
            ExecuteUpdate(
                "UPDATE dbo.DamageReport SET EquipmentId = @EquipmentId, CheckoutId = @CheckoutId, Description = @Description, Charge = @Charge, ReportedAt = @ReportedAt, Status = @Status, ResolutionNotes = @ResolutionNotes, ReviewedByUserId = @ReviewedByUserId " +
                "WHERE DamageReportId = @DamageReportId",
                Parameters(item));
        }

        private static SqlParameter[] Parameters(DamageReport item)
        {
            return new[]
            {
                SqlDb.P("@DamageReportId", item.DamageReportId),
                SqlDb.P("@EquipmentId", item.EquipmentId),
                SqlDb.P("@CheckoutId", SqlDb.Ref(item.CheckoutId)),
                SqlDb.P("@Description", item.Description),
                SqlDb.P("@Charge", item.Charge),
                SqlDb.P("@ReportedAt", item.ReportedAt),
                SqlDb.P("@Status", StatusOf(item)),
                SqlDb.P("@ResolutionNotes", item.ResolutionNotes),
                SqlDb.P("@ReviewedByUserId", SqlDb.Ref(item.ReviewedByUserId))
            };
        }
    }
}
