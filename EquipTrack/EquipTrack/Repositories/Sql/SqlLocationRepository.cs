using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlLocationRepository : SqlRepository<Location>, ILocationRepository
    {
        protected override string SelectSql => "SELECT LocationId, Name, Description, IsActive FROM dbo.Location";

        protected override string IdColumn => "LocationId";

        protected override Location Map(SqlDataReader reader)
        {
            return new Location
            {
                LocationId = reader.Int("LocationId"),
                Name = reader.Text("Name"),
                Description = reader.Text("Description"),
                IsActive = reader.Bool("IsActive")
            };
        }

        public override void Add(Location item)
        {
            item.LocationId = SqlDb.Insert(
                "INSERT INTO dbo.Location (Name, Description, IsActive) OUTPUT INSERTED.LocationId " +
                "VALUES (@Name, @Description, @IsActive)",
                Parameters(item));
        }

        public override void Update(Location item)
        {
            ExecuteUpdate(
                "UPDATE dbo.Location SET Name = @Name, Description = @Description, IsActive = @IsActive WHERE LocationId = @Id",
                Parameters(item));
        }

        private static SqlParameter[] Parameters(Location item)
        {
            return new[]
            {
                SqlDb.P("@Id", item.LocationId),
                SqlDb.P("@Name", item.Name?.Trim()),
                SqlDb.P("@Description", item.Description),
                SqlDb.P("@IsActive", item.IsActive)
            };
        }
    }
}
