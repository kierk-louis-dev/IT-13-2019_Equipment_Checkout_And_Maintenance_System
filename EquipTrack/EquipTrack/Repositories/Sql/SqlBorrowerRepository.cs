using System.Linq;
using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlBorrowerRepository : SqlRepository<Borrower>, IBorrowerRepository
    {
        protected override string SelectSql =>
            "SELECT BorrowerId, BorrowerCode, FullName, DepartmentOrClass, ContactNumber, BorrowingLimit, IsActive, " +
            "IsEligible, SuspensionReason, SuspendedAt, SuspendedByUserId FROM dbo.Borrowers";

        protected override string IdColumn => "BorrowerId";

        protected override Borrower Map(SqlDataReader reader)
        {
            return new Borrower
            {
                BorrowerId = reader.Int("BorrowerId"),
                BorrowerCode = reader.Text("BorrowerCode"),
                FullName = reader.Text("FullName"),
                DepartmentOrClass = reader.Text("DepartmentOrClass"),
                ContactNumber = reader.Text("ContactNumber"),
                BorrowingLimit = reader.Int("BorrowingLimit"),
                IsActive = reader.Bool("IsActive"),
                IsEligible = reader.Bool("IsEligible"),
                SuspensionReason = reader.Text("SuspensionReason"),
                SuspendedAt = reader.DateOrNull("SuspendedAt"),
                SuspendedByUserId = reader.IntOrNull("SuspendedByUserId")
            };
        }

        public Borrower FindByCode(string code)
        {
            return Select("WHERE BorrowerCode = @Code", SqlDb.P("@Code", (code ?? string.Empty).Trim())).FirstOrDefault();
        }

        public override void Add(Borrower item)
        {
            item.BorrowerId = SqlDb.Insert(
                "INSERT INTO dbo.Borrowers (BorrowerCode, FullName, DepartmentOrClass, ContactNumber, BorrowingLimit, " +
                "IsActive, IsEligible, SuspensionReason, SuspendedAt, SuspendedByUserId) OUTPUT INSERTED.BorrowerId " +
                "VALUES (@Code, @FullName, @Department, @Contact, @Limit, @IsActive, @IsEligible, @Reason, @SuspendedAt, @SuspendedBy)",
                Parameters(item));
        }

        public override void Update(Borrower item)
        {
            ExecuteUpdate(
                "UPDATE dbo.Borrowers SET BorrowerCode = @Code, FullName = @FullName, DepartmentOrClass = @Department, " +
                "ContactNumber = @Contact, BorrowingLimit = @Limit, IsActive = @IsActive, IsEligible = @IsEligible, " +
                "SuspensionReason = @Reason, SuspendedAt = @SuspendedAt, SuspendedByUserId = @SuspendedBy " +
                "WHERE BorrowerId = @Id",
                Parameters(item));
        }

        private static SqlParameter[] Parameters(Borrower item)
        {
            return new[]
            {
                SqlDb.P("@Id", item.BorrowerId),
                SqlDb.P("@Code", item.BorrowerCode?.Trim()),
                SqlDb.P("@FullName", item.FullName),
                SqlDb.P("@Department", item.DepartmentOrClass),
                SqlDb.P("@Contact", item.ContactNumber),
                SqlDb.P("@Limit", item.BorrowingLimit),
                SqlDb.P("@IsActive", item.IsActive),
                SqlDb.P("@IsEligible", item.IsEligible),
                SqlDb.P("@Reason", item.SuspensionReason),
                SqlDb.P("@SuspendedAt", item.SuspendedAt),
                SqlDb.P("@SuspendedBy", SqlDb.Ref(item.SuspendedByUserId))
            };
        }
    }
}
