using System.Linq;
using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlEquipmentRepository : SqlRepository<Equipment>, IEquipmentRepository
    {
        protected override string SelectSql =>
            "SELECT e.EquipmentId, e.AssetTag, e.Name, e.Description, e.CategoryId, c.Name AS CategoryName, " +
            "e.LocationId, l.Name AS LocationName, e.Brand, e.Model, e.SerialNumber, e.PurchaseDate, e.Cost, " +
            "e.WarrantyExpiry, e.Condition, e.Status, e.Quantity, e.PhotoPath FROM dbo.Equipment e " +
            "INNER JOIN dbo.EquipmentCategory c ON c.EquipmentCategoryId = e.CategoryId " +
            "INNER JOIN dbo.Location l ON l.LocationId = e.LocationId";

        protected override string IdColumn => "e.EquipmentId";

        protected override Equipment Map(SqlDataReader reader)
        {
            return new Equipment
            {
                EquipmentId = reader.Int("EquipmentId"),
                AssetTag = reader.Text("AssetTag"),
                Name = reader.Text("Name"),
                Description = reader.Text("Description"),
                CategoryId = reader.Int("CategoryId"),
                Category = reader.Text("CategoryName"),
                LocationId = reader.Int("LocationId"),
                StorageLocation = reader.Text("LocationName"),
                Brand = reader.Text("Brand"),
                Model = reader.Text("Model"),
                SerialNumber = reader.Text("SerialNumber"),
                PurchaseDate = reader.DateOrNull("PurchaseDate"),
                Cost = reader.Money("Cost"),
                WarrantyExpiry = reader.DateOrNull("WarrantyExpiry"),
                Condition = reader.Enum<EquipmentCondition>("Condition"),
                Status = reader.Enum<EquipmentStatus>("Status"),
                Quantity = reader.Int("Quantity"),
                PhotoPath = reader.Text("PhotoPath")
            };
        }

        public Equipment FindByAssetTag(string assetTag)
        {
            return Select("WHERE e.AssetTag = @AssetTag", SqlDb.P("@AssetTag", (assetTag ?? string.Empty).Trim())).FirstOrDefault();
        }

        public override void Add(Equipment item)
        {
            ResolveLookups(item);
            item.EquipmentId = SqlDb.Insert(
                "INSERT INTO dbo.Equipment (AssetTag, Name, Description, CategoryId, LocationId, Brand, Model, SerialNumber, " +
                "PurchaseDate, Cost, WarrantyExpiry, Condition, Status, Quantity, PhotoPath) OUTPUT INSERTED.EquipmentId " +
                "VALUES (@AssetTag, @Name, @Description, @CategoryId, @LocationId, @Brand, @Model, @Serial, " +
                "@PurchaseDate, @Cost, @Warranty, @Condition, @Status, @Quantity, @PhotoPath)",
                Parameters(item));
        }

        public override void Update(Equipment item)
        {
            ResolveLookups(item);
            ExecuteUpdate(
                "UPDATE dbo.Equipment SET AssetTag = @AssetTag, Name = @Name, Description = @Description, " +
                "CategoryId = @CategoryId, LocationId = @LocationId, Brand = @Brand, Model = @Model, SerialNumber = @Serial, " +
                "PurchaseDate = @PurchaseDate, Cost = @Cost, WarrantyExpiry = @Warranty, Condition = @Condition, " +
                "Status = @Status, Quantity = @Quantity, PhotoPath = @PhotoPath WHERE EquipmentId = @Id",
                Parameters(item));
        }

        // CategoryId and LocationId are authoritative. The names are used only when an id has not been set.
        private static void ResolveLookups(Equipment item)
        {
            if (item.CategoryId <= 0)
                item.CategoryId = FindId("SELECT EquipmentCategoryId FROM dbo.EquipmentCategory WHERE Name = @Name",
                    item.Category, "Choose an existing equipment category.");
            if (item.LocationId <= 0)
                item.LocationId = FindId("SELECT LocationId FROM dbo.Location WHERE Name = @Name",
                    item.StorageLocation, "Choose an existing storage location.");
        }

        private static int FindId(string sql, string name, string error)
        {
            int id = SqlDb.Query(sql, reader => reader.GetInt32(0), SqlDb.P("@Name", (name ?? string.Empty).Trim())).FirstOrDefault();
            if (id == 0)
                throw new DataAccessException(error);
            return id;
        }

        private static SqlParameter[] Parameters(Equipment item)
        {
            return new[]
            {
                SqlDb.P("@Id", item.EquipmentId),
                SqlDb.P("@AssetTag", item.AssetTag?.Trim()),
                SqlDb.P("@Name", item.Name),
                SqlDb.P("@Description", item.Description),
                SqlDb.P("@CategoryId", item.CategoryId),
                SqlDb.P("@LocationId", item.LocationId),
                SqlDb.P("@Brand", item.Brand),
                SqlDb.P("@Model", item.Model),
                SqlDb.P("@Serial", item.SerialNumber),
                SqlDb.P("@PurchaseDate", item.PurchaseDate),
                SqlDb.P("@Cost", item.Cost),
                SqlDb.P("@Warranty", item.WarrantyExpiry),
                SqlDb.P("@Condition", item.Condition.ToString()),
                SqlDb.P("@Status", item.Status.ToString()),
                SqlDb.P("@Quantity", item.Quantity),
                SqlDb.P("@PhotoPath", item.PhotoPath)
            };
        }
    }
}
