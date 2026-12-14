namespace EquipTrack.Repositories
{
    /// <summary>Deletes every row from the EquipTrack tables. The tables themselves are kept.</summary>
    internal static class SqlDataReset
    {
        // Child tables come before the tables they reference.
        private static readonly string[] Tables =
        {
            "BorrowerStandingEvent", "ReturnItemAssessment", "ReturnRecord", "ConditionReport", "DamageReport", "ReminderRecord",
            "MaintenanceUnit", "CheckoutUnit", "MaintenanceRecord", "MaintenanceRequest", "EquipmentHistory", "CheckoutItem", "Reservation",
            "Checkout", "EquipmentUnit", "EquipmentAcquisition", "Equipment", "EquipmentCategory", "Location", "Department", "Borrowers", "Users", "Policy"
        };

        public static void DeleteAll()
        {
            SqlDb.RunInTransaction(() =>
            {
                // Reservation and Checkout reference each other, so break the link first.
                SqlDb.Execute("UPDATE dbo.Reservation SET CheckoutId = NULL");
                SqlDb.Execute("UPDATE dbo.Checkout SET ReservationId = NULL");

                foreach (string table in Tables)
                {
                    SqlDb.Execute("DELETE FROM dbo." + table);
                    // Restart ids at 1. A table that never had a row must be skipped, or its first id would be 0.
                    SqlDb.Execute("IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID(N'dbo." +
                        table + "') AND last_value IS NOT NULL) DBCC CHECKIDENT (N'dbo." + table + "', RESEED, 0) WITH NO_INFOMSGS;");
                }
            });
        }
    }
}
