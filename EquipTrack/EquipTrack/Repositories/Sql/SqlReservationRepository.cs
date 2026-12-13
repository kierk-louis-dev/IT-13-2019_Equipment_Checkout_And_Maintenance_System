using EquipTrack.Models;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public sealed class SqlReservationRepository : SqlRepository<Reservation>, IReservationRepository
    {
        protected override string SelectSql =>
            "SELECT ReservationId, EquipmentId, BorrowerId, PickupDate, ReturnDate, Status, CreatedAt, Notes, Quantity, " +
            "CheckoutId FROM dbo.Reservation";

        protected override string IdColumn => "ReservationId";

        protected override Reservation Map(SqlDataReader reader)
        {
            return new Reservation
            {
                ReservationId = reader.Int("ReservationId"),
                EquipmentId = reader.Int("EquipmentId"),
                BorrowerId = reader.Int("BorrowerId"),
                PickupDate = reader.Date("PickupDate"),
                ReturnDate = reader.Date("ReturnDate"),
                Status = reader.Enum<ReservationStatus>("Status"),
                CreatedAt = reader.Date("CreatedAt"),
                Notes = reader.Text("Notes"),
                Quantity = reader.Int("Quantity"),
                CheckoutId = reader.IntOrNull("CheckoutId")
            };
        }

        public override void Add(Reservation item)
        {
            item.ReservationId = SqlDb.Insert(
                "INSERT INTO dbo.Reservation (EquipmentId, BorrowerId, PickupDate, ReturnDate, Status, CreatedAt, Notes, " +
                "Quantity, CheckoutId) OUTPUT INSERTED.ReservationId VALUES (@EquipmentId, @BorrowerId, @PickupDate, " +
                "@ReturnDate, @Status, @CreatedAt, @Notes, @Quantity, @CheckoutId)",
                Parameters(item));
        }

        public override void Update(Reservation item)
        {
            ExecuteUpdate(
                "UPDATE dbo.Reservation SET EquipmentId = @EquipmentId, BorrowerId = @BorrowerId, PickupDate = @PickupDate, " +
                "ReturnDate = @ReturnDate, Status = @Status, CreatedAt = @CreatedAt, Notes = @Notes, Quantity = @Quantity, " +
                "CheckoutId = @CheckoutId WHERE ReservationId = @Id",
                Parameters(item));
        }

        private static SqlParameter[] Parameters(Reservation item)
        {
            return new[]
            {
                SqlDb.P("@Id", item.ReservationId),
                SqlDb.P("@EquipmentId", item.EquipmentId),
                SqlDb.P("@BorrowerId", item.BorrowerId),
                SqlDb.P("@PickupDate", item.PickupDate),
                SqlDb.P("@ReturnDate", item.ReturnDate),
                SqlDb.P("@Status", item.Status.ToString()),
                SqlDb.P("@CreatedAt", item.CreatedAt),
                SqlDb.P("@Notes", item.Notes),
                SqlDb.P("@Quantity", item.Quantity),
                SqlDb.P("@CheckoutId", SqlDb.Ref(item.CheckoutId))
            };
        }
    }
}
