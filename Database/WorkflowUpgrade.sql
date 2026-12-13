USE EquipTrack;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH('dbo.Policy','ReminderIntervalDays') IS NULL
    ALTER TABLE dbo.Policy ADD ReminderIntervalDays INT NOT NULL DEFAULT(1) CHECK (ReminderIntervalDays BETWEEN 1 AND 365);
IF COL_LENGTH('dbo.MaintenanceRequest','AffectedUnits') IS NULL
    ALTER TABLE dbo.MaintenanceRequest ADD AffectedUnits INT NULL CHECK (AffectedUnits > 0);
IF COL_LENGTH('dbo.ReturnItemAssessment','UnitNumber') IS NULL
BEGIN
    ALTER TABLE dbo.ReturnItemAssessment ADD UnitNumber INT NOT NULL DEFAULT(0) CHECK (UnitNumber >= 0);
    ALTER TABLE dbo.ReturnItemAssessment DROP CONSTRAINT UQ_Assessment;
    EXEC(N'ALTER TABLE dbo.ReturnItemAssessment ADD CONSTRAINT UQ_Assessment UNIQUE(ReturnRecordId,EquipmentId,UnitNumber)');
END;
IF OBJECT_ID(N'dbo.UQ_ReturnRecord_Checkout', N'UQ') IS NOT NULL
BEGIN
    ALTER TABLE dbo.ReturnRecord DROP CONSTRAINT UQ_ReturnRecord_Checkout;
    CREATE INDEX IX_ReturnRecord_Checkout ON dbo.ReturnRecord(CheckoutId);
END;
COMMIT;
GO
