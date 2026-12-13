using System.Linq;
using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlPolicyRepository : SqlRepositoryBase, IPolicyRepository
    {
        public Policy Get()
        {
            return SqlDb.Query(
                "SELECT TOP (1) PolicyId, DefaultBorrowingLimit, DefaultLoanDays, PenaltyPerDay, ReminderIntervalDays, GraceDays " +
                "FROM dbo.Policy ORDER BY PolicyId", Map).FirstOrDefault()
                ?? new Policy { DefaultBorrowingLimit = 3, DefaultLoanDays = 7, PenaltyPerDay = 10m, GraceDays = 1 };
        }

        public void Save(Policy p)
        {
            // There is one policy row: update it, or create it if it is missing.
            SqlDb.RunInTransaction(() =>
            {
                p.PolicyId = SqlDb.Insert(
                    "DECLARE @Id INT = (SELECT TOP (1) PolicyId FROM dbo.Policy WITH (UPDLOCK, HOLDLOCK) ORDER BY PolicyId); " +
                    "IF @Id IS NULL BEGIN " +
                    "INSERT INTO dbo.Policy (DefaultBorrowingLimit, DefaultLoanDays, PenaltyPerDay, ReminderIntervalDays, GraceDays) " +
                    "VALUES (@Limit, @LoanDays, @Penalty, @Interval, @Grace); SET @Id = SCOPE_IDENTITY(); END " +
                    "ELSE UPDATE dbo.Policy SET DefaultBorrowingLimit = @Limit, DefaultLoanDays = @LoanDays, " +
                    "PenaltyPerDay = @Penalty, ReminderIntervalDays = @Interval, GraceDays = @Grace WHERE PolicyId = @Id; " +
                    "SELECT @Id;",
                    SqlDb.P("@Limit", p.DefaultBorrowingLimit),
                    SqlDb.P("@LoanDays", p.DefaultLoanDays),
                    SqlDb.P("@Penalty", p.PenaltyPerDay),
                    SqlDb.P("@Interval", p.ReminderIntervalDays),
                    SqlDb.P("@Grace", p.GraceDays));
            });
        }

        private static Policy Map(SqlDataReader reader)
        {
            return new Policy
            {
                PolicyId = reader.Int("PolicyId"),
                DefaultBorrowingLimit = reader.Int("DefaultBorrowingLimit"),
                DefaultLoanDays = reader.Int("DefaultLoanDays"),
                PenaltyPerDay = reader.Money("PenaltyPerDay"),
                ReminderIntervalDays = reader.Int("ReminderIntervalDays"),
                GraceDays = reader.Int("GraceDays")
            };
        }
    }
}
