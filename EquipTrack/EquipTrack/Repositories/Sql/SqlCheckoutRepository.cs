using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlCheckoutRepository : SqlRepository<Checkout>, ICheckoutRepository
    {
        protected override string SelectSql =>
            "SELECT CheckoutId, BorrowerId, CheckoutDate, DueDate, ActualReturnDate, IssuedByUserId, ConditionAtCheckout, " +
            "ReservationId, PenaltyAmount FROM dbo.Checkout";

        protected override string IdColumn => "CheckoutId";

        protected override Checkout Map(SqlDataReader reader)
        {
            return new Checkout
            {
                CheckoutId = reader.Int("CheckoutId"),
                BorrowerId = reader.Int("BorrowerId"),
                CheckoutDate = reader.Date("CheckoutDate"),
                DueDate = reader.Date("DueDate"),
                ActualReturnDate = reader.DateOrNull("ActualReturnDate"),
                IssuedByUserId = reader.Int("IssuedByUserId"),
                ConditionAtCheckout = reader.Enum<EquipmentCondition>("ConditionAtCheckout"),
                ReservationId = reader.IntOrNull("ReservationId"),
                PenaltyAmount = reader.Money("PenaltyAmount")
            };
        }

        public IList<Checkout> GetActive()
        {
            var loans = Select("WHERE ActualReturnDate IS NULL");
            if (loans.Count == 0) return loans;
            var receipts = SqlDb.Query("SELECT r.CheckoutId, a.EquipmentId, a.UnitNumber FROM dbo.ReturnItemAssessment a " +
                "JOIN dbo.ReturnRecord r ON a.ReturnRecordId=r.ReturnRecordId JOIN dbo.Checkout c ON c.CheckoutId=r.CheckoutId " +
                "WHERE c.ActualReturnDate IS NULL", reader => new ReturnRecord
                {
                    CheckoutId = reader.Int("CheckoutId"),
                    Items = { new ReturnItemAssessment { EquipmentId = reader.Int("EquipmentId"), UnitNumber = reader.Int("UnitNumber") } }
                });
            return ActiveLoans.Remaining(loans, receipts);
        }

        protected override void LoadChildren(List<Checkout> checkouts)
        {
            if (checkouts.Count == 0)
                return;

            const string select = "SELECT CheckoutItemId, CheckoutId, EquipmentId, Quantity, ConditionAtCheckout FROM dbo.CheckoutItem";
            // One checkout: fetch its items only. A list: fetch once and group, to avoid a query per checkout.
            List<CheckoutItem> items = checkouts.Count == 1
                ? SqlDb.Query(select + " WHERE CheckoutId = @CheckoutId ORDER BY CheckoutItemId", MapItem,
                    SqlDb.P("@CheckoutId", checkouts[0].CheckoutId))
                : SqlDb.Query(select + " ORDER BY CheckoutItemId", MapItem);

            var assigned = SqlDb.Query("SELECT CheckoutId,EquipmentId,UnitNumber FROM dbo.CheckoutUnit " +
                (checkouts.Count == 1 ? "WHERE CheckoutId=@id " : "") + "ORDER BY LoanPosition",
                r => new { Loan = r.Int("CheckoutId"), Asset = r.Int("EquipmentId"), Number = r.Int("UnitNumber") },
                SqlDb.P("@id", checkouts[0].CheckoutId)).ToLookup(x => (x.Loan, x.Asset), x => x.Number);
            foreach (var line in items)
                line.UnitNumbers = assigned[(line.CheckoutId, line.EquipmentId)].ToArray();

            ILookup<int, CheckoutItem> byCheckout = items.ToLookup(item => item.CheckoutId);
            foreach (Checkout checkout in checkouts)
                checkout.Items.AddRange(byCheckout[checkout.CheckoutId]);
        }

        private static CheckoutItem MapItem(SqlDataReader reader)
        {
            return new CheckoutItem
            {
                CheckoutItemId = reader.Int("CheckoutItemId"),
                CheckoutId = reader.Int("CheckoutId"),
                EquipmentId = reader.Int("EquipmentId"),
                Quantity = reader.Int("Quantity"),
                ConditionAtCheckout = reader.Enum<EquipmentCondition>("ConditionAtCheckout")
            };
        }

        public override void Add(Checkout item)
        {
            SqlDb.RunInTransaction(() =>
            {
                item.CheckoutId = SqlDb.Insert(
                    "INSERT INTO dbo.Checkout (BorrowerId, CheckoutDate, DueDate, ActualReturnDate, IssuedByUserId, " +
                    "ConditionAtCheckout, ReservationId, PenaltyAmount) OUTPUT INSERTED.CheckoutId VALUES (@BorrowerId, " +
                    "@CheckoutDate, @DueDate, @ActualReturnDate, @IssuedBy, @Condition, @ReservationId, @Penalty)",
                    Parameters(item));
                SaveItems(item);
                foreach (var line in item.Items)
                    if (line.UnitNumbers.Length > 0)
                        SqlDb.Execute(@"INSERT dbo.CheckoutUnit (CheckoutId,EquipmentId,LoanPosition,UnitNumber)
                            SELECT @id,@asset,CONVERT(int,[key])+1,CONVERT(int,[value]) FROM OPENJSON(@units)",
                            SqlDb.P("@id",item.CheckoutId), SqlDb.P("@asset",line.EquipmentId),
                            SqlDb.P("@units", System.Text.Json.JsonSerializer.Serialize(line.UnitNumbers)));
            });
        }

        public override void Update(Checkout item)
        {
            SqlDb.RunInTransaction(() =>
            {
                ExecuteUpdate(
                    "UPDATE dbo.Checkout SET BorrowerId = @BorrowerId, CheckoutDate = @CheckoutDate, DueDate = @DueDate, " +
                    "ActualReturnDate = @ActualReturnDate, IssuedByUserId = @IssuedBy, ConditionAtCheckout = @Condition, " +
                    "ReservationId = @ReservationId, PenaltyAmount = @Penalty WHERE CheckoutId = @Id",
                    Parameters(item));
                SaveItems(item);
            });
        }

        // Items are matched on (CheckoutId, EquipmentId). Lines are added or updated, never deleted.
        private static void SaveItems(Checkout checkout)
        {
            foreach (CheckoutItem line in checkout.Items)
            {
                line.CheckoutId = checkout.CheckoutId;
                line.CheckoutItemId = SqlDb.Insert(
                    "UPDATE dbo.CheckoutItem SET Quantity = @Quantity, ConditionAtCheckout = @Condition " +
                    "WHERE CheckoutId = @CheckoutId AND EquipmentId = @EquipmentId; " +
                    "IF @@ROWCOUNT = 0 INSERT INTO dbo.CheckoutItem (CheckoutId, EquipmentId, Quantity, ConditionAtCheckout) " +
                    "VALUES (@CheckoutId, @EquipmentId, @Quantity, @Condition); " +
                    "SELECT CheckoutItemId FROM dbo.CheckoutItem WHERE CheckoutId = @CheckoutId AND EquipmentId = @EquipmentId;",
                    SqlDb.P("@CheckoutId", line.CheckoutId),
                    SqlDb.P("@EquipmentId", line.EquipmentId),
                    SqlDb.P("@Quantity", line.Quantity),
                    SqlDb.P("@Condition", line.ConditionAtCheckout.ToString()));
            }
        }

        private static SqlParameter[] Parameters(Checkout item)
        {
            return new[]
            {
                SqlDb.P("@Id", item.CheckoutId),
                SqlDb.P("@BorrowerId", item.BorrowerId),
                SqlDb.P("@CheckoutDate", item.CheckoutDate),
                SqlDb.P("@DueDate", item.DueDate),
                SqlDb.P("@ActualReturnDate", item.ActualReturnDate),
                SqlDb.P("@IssuedBy", SqlDb.Ref(item.IssuedByUserId)),
                SqlDb.P("@Condition", item.ConditionAtCheckout.ToString()),
                SqlDb.P("@ReservationId", SqlDb.Ref(item.ReservationId)),
                SqlDb.P("@Penalty", item.PenaltyAmount)
            };
        }
    }
}
