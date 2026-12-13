using System.Linq;
using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlUserRepository : SqlRepository<User>, IUserRepository
    {
        protected override string SelectSql =>
            "SELECT UserId, Username, FullName, Role, IsActive, PasswordHash, PasswordSalt FROM dbo.Users";

        protected override string IdColumn => "UserId";

        protected override User Map(SqlDataReader reader)
        {
            User user = reader.Enum<UserRole>("Role") == UserRole.Admin ? (User)new Admin() : new Staff();
            user.UserId = reader.Int("UserId");
            user.Username = reader.Text("Username");
            user.FullName = reader.Text("FullName");
            user.IsActive = reader.Bool("IsActive");
            user.PasswordHash = reader.Text("PasswordHash");
            user.PasswordSalt = reader.Text("PasswordSalt");
            return user;
        }

        public User FindByUsername(string username)
        {
            return Select("WHERE Username = @Username", SqlDb.P("@Username", (username ?? string.Empty).Trim())).FirstOrDefault();
        }

        public override void Add(User item)
        {
            item.UserId = SqlDb.Insert(
                "INSERT INTO dbo.Users (Username, FullName, Role, IsActive, PasswordHash, PasswordSalt) " +
                "OUTPUT INSERTED.UserId VALUES (@Username, @FullName, @Role, @IsActive, @PasswordHash, @PasswordSalt)",
                Parameters(item));
        }

        public override void Update(User item)
        {
            // An empty hash or salt means "leave the password as it is".
            ExecuteUpdate(
                "UPDATE dbo.Users SET Username = @Username, FullName = @FullName, Role = @Role, IsActive = @IsActive, " +
                "PasswordHash = COALESCE(NULLIF(@PasswordHash, N''), PasswordHash), " +
                "PasswordSalt = COALESCE(NULLIF(@PasswordSalt, N''), PasswordSalt) WHERE UserId = @UserId",
                Parameters(item));
        }

        private static SqlParameter[] Parameters(User item)
        {
            return new[]
            {
                SqlDb.P("@UserId", item.UserId),
                SqlDb.P("@Username", item.Username?.Trim()),
                SqlDb.P("@FullName", item.FullName),
                SqlDb.P("@Role", item.Role.ToString()),
                SqlDb.P("@IsActive", item.IsActive),
                SqlDb.P("@PasswordHash", item.PasswordHash),
                SqlDb.P("@PasswordSalt", item.PasswordSalt)
            };
        }
    }
}
