USE EquipTrack;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.CK_Reservation_Status', N'C') IS NOT NULL
    ALTER TABLE dbo.Reservation DROP CONSTRAINT CK_Reservation_Status;

-- Preserve requests awaiting a decision and all terminal records.
UPDATE dbo.Reservation SET Status = N'Confirmed' WHERE Status = N'Approved';
ALTER TABLE dbo.Reservation WITH CHECK ADD CONSTRAINT CK_Reservation_Status
    CHECK (Status IN (N'Pending', N'Confirmed', N'Declined', N'Cancelled', N'Waitlisted', N'Fulfilled'));

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Reservation')
               AND name = N'Status' AND default_object_id <> 0)
    ALTER TABLE dbo.Reservation ADD CONSTRAINT DF_Reservation_Status DEFAULT N'Confirmed' FOR Status;
COMMIT;
GO
