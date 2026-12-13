using System.Collections.Generic;
using System;
using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlEquipmentHistoryRepository : SqlRepository<EquipmentHistory>, IEquipmentHistoryRepository
    {
        protected override string SelectSql =>
            "SELECT EquipmentHistoryId, EquipmentId, ChangeType, OldValue, NewValue, Reason, UserId, ChangedAt " +
            "FROM dbo.EquipmentHistory";

        protected override string IdColumn => "EquipmentHistoryId";

        protected override EquipmentHistory Map(SqlDataReader reader)
        {
            return new EquipmentHistory
            {
                EquipmentHistoryId = reader.Int("EquipmentHistoryId"),
                EquipmentId = reader.Int("EquipmentId"),
                ChangeType = reader.Text("ChangeType"),
                OldValue = reader.Text("OldValue"),
                NewValue = reader.Text("NewValue"),
                Reason = reader.Text("Reason"),
                UserId = reader.Int("UserId"),
                ChangedAt = reader.Date("ChangedAt")
            };
        }

        public IList<EquipmentHistory> GetByEquipment(int equipmentId)
        {
            return Select("WHERE EquipmentId = @EquipmentId", SqlDb.P("@EquipmentId", equipmentId));
        }

        public override void Add(EquipmentHistory item)
        {
            item.EquipmentHistoryId = SqlDb.Insert(
                "INSERT INTO dbo.EquipmentHistory (EquipmentId, ChangeType, OldValue, NewValue, Reason, UserId, ChangedAt) " +
                "OUTPUT INSERTED.EquipmentHistoryId VALUES (@EquipmentId, @ChangeType, @OldValue, @NewValue, @Reason, @UserId, @ChangedAt)",
                Parameters(item));
        }

        public override void Update(EquipmentHistory item)
        {
            throw new InvalidOperationException("Equipment history cannot be changed. Add a new entry instead.");
        }

        private static SqlParameter[] Parameters(EquipmentHistory item)
        {
            return new[]
            {
                SqlDb.P("@EquipmentHistoryId", item.EquipmentHistoryId),
                SqlDb.P("@EquipmentId", item.EquipmentId),
                SqlDb.P("@ChangeType", item.ChangeType),
                SqlDb.P("@OldValue", item.OldValue),
                SqlDb.P("@NewValue", item.NewValue),
                SqlDb.P("@Reason", item.Reason),
                SqlDb.P("@UserId", SqlDb.Ref(item.UserId)),
                SqlDb.P("@ChangedAt", item.ChangedAt)
            };
        }
    }
}
