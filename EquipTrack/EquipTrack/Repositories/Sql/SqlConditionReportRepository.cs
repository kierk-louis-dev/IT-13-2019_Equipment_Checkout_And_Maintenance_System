using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlConditionReportRepository : SqlRepository<ConditionReport>, IConditionReportRepository
    {
        protected override string SelectSql =>
            "SELECT ConditionReportId, EquipmentId, CheckoutId, Condition, Notes, ReportedAt " +
            "FROM dbo.ConditionReport";

        protected override string IdColumn => "ConditionReportId";

        protected override ConditionReport Map(SqlDataReader reader)
        {
            return new ConditionReport
            {
                ConditionReportId = reader.Int("ConditionReportId"),
                EquipmentId = reader.Int("EquipmentId"),
                CheckoutId = reader.IntOrNull("CheckoutId"),
                Condition = reader.Enum<EquipmentCondition>("Condition"),
                Notes = reader.Text("Notes"),
                ReportedAt = reader.Date("ReportedAt")
            };
        }

        public override void Add(ConditionReport item)
        {
            item.ConditionReportId = SqlDb.Insert(
                "INSERT INTO dbo.ConditionReport (EquipmentId, CheckoutId, Condition, Notes, ReportedAt) " +
                "OUTPUT INSERTED.ConditionReportId VALUES (@EquipmentId, @CheckoutId, @Condition, @Notes, @ReportedAt)",
                Parameters(item));
        }

        public override void Update(ConditionReport item)
        {
            ExecuteUpdate(
                "UPDATE dbo.ConditionReport SET EquipmentId = @EquipmentId, CheckoutId = @CheckoutId, Condition = @Condition, Notes = @Notes, ReportedAt = @ReportedAt " +
                "WHERE ConditionReportId = @ConditionReportId",
                Parameters(item));
        }

        private static SqlParameter[] Parameters(ConditionReport item)
        {
            return new[]
            {
                SqlDb.P("@ConditionReportId", item.ConditionReportId),
                SqlDb.P("@EquipmentId", item.EquipmentId),
                SqlDb.P("@CheckoutId", SqlDb.Ref(item.CheckoutId)),
                SqlDb.P("@Condition", item.Condition.ToString()),
                SqlDb.P("@Notes", item.Notes),
                SqlDb.P("@ReportedAt", item.ReportedAt)
            };
        }
    }
}
