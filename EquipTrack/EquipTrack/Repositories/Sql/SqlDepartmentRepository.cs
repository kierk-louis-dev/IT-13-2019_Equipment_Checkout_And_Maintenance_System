using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlDepartmentRepository : SqlRepository<Department>, IDepartmentRepository
    {
        protected override string SelectSql => "SELECT DepartmentId, Name FROM dbo.Department";

        protected override string IdColumn => "DepartmentId";

        protected override Department Map(SqlDataReader reader)
        {
            return new Department
            {
                DepartmentId = reader.Int("DepartmentId"),
                Name = reader.Text("Name")
            };
        }

        public override void Add(Department item)
        {
            item.DepartmentId = SqlDb.Insert(
                "INSERT INTO dbo.Department (Name) OUTPUT INSERTED.DepartmentId VALUES (@Name)",
                SqlDb.P("@Name", item.Name?.Trim()));
        }

        public override void Update(Department item)
        {
            ExecuteUpdate("UPDATE dbo.Department SET Name = @Name WHERE DepartmentId = @Id",
                SqlDb.P("@Id", item.DepartmentId), SqlDb.P("@Name", item.Name?.Trim()));
        }

        public void Delete(int id)
        {
            SqlDb.Execute("DELETE FROM dbo.Department WHERE DepartmentId = @Id", SqlDb.P("@Id", id));
        }
    }
}
