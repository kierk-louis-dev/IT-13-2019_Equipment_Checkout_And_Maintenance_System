using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlEquipmentCategoryRepository : SqlRepository<EquipmentCategory>, IEquipmentCategoryRepository
    {
        protected override string SelectSql => "SELECT EquipmentCategoryId, Name, Description, IsActive FROM dbo.EquipmentCategory";

        protected override string IdColumn => "EquipmentCategoryId";

        protected override EquipmentCategory Map(SqlDataReader reader)
        {
            return new EquipmentCategory
            {
                EquipmentCategoryId = reader.Int("EquipmentCategoryId"),
                Name = reader.Text("Name"),
                Description = reader.Text("Description"),
                IsActive = reader.Bool("IsActive")
            };
        }

        public override void Add(EquipmentCategory item)
        {
            item.EquipmentCategoryId = SqlDb.Insert(
                "INSERT INTO dbo.EquipmentCategory (Name, Description, IsActive) OUTPUT INSERTED.EquipmentCategoryId " +
                "VALUES (@Name, @Description, @IsActive)",
                Parameters(item));
        }

        public override void Update(EquipmentCategory item)
        {
            ExecuteUpdate(
                "UPDATE dbo.EquipmentCategory SET Name = @Name, Description = @Description, IsActive = @IsActive WHERE EquipmentCategoryId = @Id",
                Parameters(item));
        }

        private static SqlParameter[] Parameters(EquipmentCategory item)
        {
            return new[]
            {
                SqlDb.P("@Id", item.EquipmentCategoryId),
                SqlDb.P("@Name", item.Name?.Trim()),
                SqlDb.P("@Description", item.Description),
                SqlDb.P("@IsActive", item.IsActive)
            };
        }
    }
}
