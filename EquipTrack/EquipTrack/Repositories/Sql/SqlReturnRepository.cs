using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlReturnRepository : SqlRepository<ReturnRecord>, IReturnRepository
    {
        protected override string SelectSql =>
            "SELECT ReturnRecordId, CheckoutId, ReturnedAt, ReturnedCondition, IssueType, MissingAccessories, Notes, " +
            "PhotoPath, RequiresMaintenance, ReceivedByUserId, ReceiptText FROM dbo.ReturnRecord";

        protected override string IdColumn => "ReturnRecordId";

        protected override ReturnRecord Map(SqlDataReader reader)
        {
            return new ReturnRecord
            {
                ReturnRecordId = reader.Int("ReturnRecordId"),
                CheckoutId = reader.Int("CheckoutId"),
                ReceivedByUserId = reader.IntOrNull("ReceivedByUserId"),
                ReceiptText = reader.Text("ReceiptText"),
                ReturnedAt = reader.Date("ReturnedAt"),
                ReturnedCondition = reader.Enum<EquipmentCondition>("ReturnedCondition"),
                IssueType = reader.Text("IssueType"),
                MissingAccessories = reader.Text("MissingAccessories"),
                Notes = reader.Text("Notes"),
                PhotoPath = reader.Text("PhotoPath"),
                RequiresMaintenance = reader.Bool("RequiresMaintenance")
            };
        }

        protected override void LoadChildren(List<ReturnRecord> records)
        {
            if (records.Count == 0)
                return;

            const string select = "SELECT ReturnRecordId, EquipmentId, UnitNumber, ConditionAtReturn, Missing FROM dbo.ReturnItemAssessment";
            var rows = records.Count == 1
                ? SqlDb.Query(select + " WHERE ReturnRecordId = @RecordId ORDER BY ReturnItemAssessmentId", MapItem,
                    SqlDb.P("@RecordId", records[0].ReturnRecordId))
                : SqlDb.Query(select + " ORDER BY ReturnItemAssessmentId", MapItem);

            var byRecord = rows.ToLookup(row => row.Key, row => row.Value);
            foreach (ReturnRecord record in records)
                record.Items.AddRange(byRecord[record.ReturnRecordId]);
        }

        private static KeyValuePair<int, ReturnItemAssessment> MapItem(SqlDataReader reader)
        {
            return new KeyValuePair<int, ReturnItemAssessment>(reader.Int("ReturnRecordId"), new ReturnItemAssessment
            {
                EquipmentId = reader.Int("EquipmentId"),
                UnitNumber = reader.Int("UnitNumber"),
                ConditionAtReturn = reader.Enum<EquipmentCondition>("ConditionAtReturn"),
                Missing = reader.Bool("Missing")
            });
        }

        public override void Add(ReturnRecord item)
        {
            SqlDb.RunInTransaction(() =>
            {
                item.ReturnRecordId = SqlDb.Insert(
                    "INSERT INTO dbo.ReturnRecord (CheckoutId, ReturnedAt, ReturnedCondition, IssueType, MissingAccessories, " +
                    "Notes, PhotoPath, RequiresMaintenance, ReceivedByUserId, ReceiptText) OUTPUT INSERTED.ReturnRecordId VALUES (@CheckoutId, @ReturnedAt, " +
                    "@Condition, @IssueType, @Missing, @Notes, @PhotoPath, @RequiresMaintenance, @ReceivedBy, @Receipt)",
                    Parameters(item));
                SaveItems(item);
            });
        }

        public override void Update(ReturnRecord item)
        {
            SqlDb.RunInTransaction(() =>
            {
                ExecuteUpdate(
                    "UPDATE dbo.ReturnRecord SET CheckoutId = @CheckoutId, ReturnedAt = @ReturnedAt, " +
                    "ReturnedCondition = @Condition, IssueType = @IssueType, MissingAccessories = @Missing, Notes = @Notes, " +
                    "PhotoPath = @PhotoPath, RequiresMaintenance = @RequiresMaintenance WHERE ReturnRecordId = @Id",
                    Parameters(item));
                SaveItems(item);
            });
        }

        // Assessments are matched on (ReturnRecordId, EquipmentId, UnitNumber). They are added or updated, never deleted.
        private static void SaveItems(ReturnRecord record)
        {
            if (record.Items == null)
                return;
            foreach (ReturnItemAssessment line in record.Items)
            {
                SqlDb.Execute(
                    "UPDATE dbo.ReturnItemAssessment SET ConditionAtReturn = @Condition, Missing = @Missing " +
                    "WHERE ReturnRecordId = @RecordId AND EquipmentId = @EquipmentId AND UnitNumber = @Unit; " +
                    "IF @@ROWCOUNT = 0 INSERT INTO dbo.ReturnItemAssessment (ReturnRecordId, EquipmentId, UnitNumber, ConditionAtReturn, Missing) " +
                    "VALUES (@RecordId, @EquipmentId, @Unit, @Condition, @Missing);",
                    SqlDb.P("@RecordId", record.ReturnRecordId),
                    SqlDb.P("@Unit", line.UnitNumber),
                    SqlDb.P("@EquipmentId", line.EquipmentId),
                    SqlDb.P("@Condition", line.ConditionAtReturn.ToString()),
                    SqlDb.P("@Missing", line.Missing));
            }
        }

        private static SqlParameter[] Parameters(ReturnRecord item)
        {
            return new[]
            {
                SqlDb.P("@Id", item.ReturnRecordId),
                SqlDb.P("@CheckoutId", item.CheckoutId),
                SqlDb.P("@ReceivedBy", SqlDb.Ref(item.ReceivedByUserId)),
                SqlDb.P("@Receipt", item.ReceiptText),
                SqlDb.P("@ReturnedAt", item.ReturnedAt),
                SqlDb.P("@Condition", item.ReturnedCondition.ToString()),
                SqlDb.P("@IssueType", item.IssueType),
                SqlDb.P("@Missing", item.MissingAccessories),
                SqlDb.P("@Notes", item.Notes),
                SqlDb.P("@PhotoPath", item.PhotoPath),
                SqlDb.P("@RequiresMaintenance", item.RequiresMaintenance)
            };
        }
    }
}
