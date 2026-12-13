using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlReminderRepository : SqlRepository<ReminderRecord>, IReminderRepository
    {
        protected override string SelectSql =>
            "SELECT ReminderRecordId, CheckoutId, SentAt, Note, UserId " +
            "FROM dbo.ReminderRecord";

        protected override string IdColumn => "ReminderRecordId";

        protected override ReminderRecord Map(SqlDataReader reader)
        {
            return new ReminderRecord
            {
                ReminderRecordId = reader.Int("ReminderRecordId"),
                CheckoutId = reader.Int("CheckoutId"),
                SentAt = reader.Date("SentAt"),
                Note = reader.Text("Note"),
                UserId = reader.Int("UserId")
            };
        }

        public override void Add(ReminderRecord item)
        {
            item.ReminderRecordId = SqlDb.Insert(
                "INSERT INTO dbo.ReminderRecord (CheckoutId, SentAt, Note, UserId) " +
                "OUTPUT INSERTED.ReminderRecordId VALUES (@CheckoutId, @SentAt, @Note, @UserId)",
                Parameters(item));
        }

        public override void Update(ReminderRecord item)
        {
            ExecuteUpdate(
                "UPDATE dbo.ReminderRecord SET CheckoutId = @CheckoutId, SentAt = @SentAt, Note = @Note, UserId = @UserId " +
                "WHERE ReminderRecordId = @ReminderRecordId",
                Parameters(item));
        }

        private static SqlParameter[] Parameters(ReminderRecord item)
        {
            return new[]
            {
                SqlDb.P("@ReminderRecordId", item.ReminderRecordId),
                SqlDb.P("@CheckoutId", item.CheckoutId),
                SqlDb.P("@SentAt", item.SentAt),
                SqlDb.P("@Note", item.Note),
                SqlDb.P("@UserId", SqlDb.Ref(item.UserId))
            };
        }
    }
}
