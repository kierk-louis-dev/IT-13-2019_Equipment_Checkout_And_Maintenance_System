USE EquipTrack;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID('dbo.BorrowerStatusHistory','U') IS NULL
BEGIN
 CREATE TABLE dbo.BorrowerStatusHistory(
  HistoryId INT IDENTITY PRIMARY KEY, BorrowerId INT NOT NULL REFERENCES dbo.Borrowers(BorrowerId),
  ActionName NVARCHAR(16) NOT NULL CHECK(ActionName IN ('Legacy','Suspended','Reinstated')),
  Reason NVARCHAR(MAX) NOT NULL, ProcessedByUserId INT NULL REFERENCES dbo.Users(UserId),
  ProcessedAt DATETIME2 NULL);
 INSERT dbo.BorrowerStatusHistory(BorrowerId,ActionName,Reason,ProcessedByUserId,ProcessedAt)
 SELECT BorrowerId,'Legacy',SuspensionReason,SuspendedByUserId,SuspendedAt FROM dbo.Borrowers WHERE LEN(SuspensionReason)>0;
 ALTER TABLE dbo.Borrowers ALTER COLUMN SuspensionReason NVARCHAR(MAX) NULL;
END;
IF COL_LENGTH('dbo.Policy','ReminderBeforeDays') IS NULL
 ALTER TABLE dbo.Policy ADD ReminderBeforeDays INT NOT NULL DEFAULT 1 CHECK(ReminderBeforeDays BETWEEN 0 AND 365),
 FirstOverdueDay INT NOT NULL DEFAULT 1 CHECK(FirstOverdueDay BETWEEN 1 AND 365),
 ReminderInterval INT NOT NULL DEFAULT 3 CHECK(ReminderInterval BETWEEN 1 AND 365),
 ReminderLimit INT NOT NULL DEFAULT 3 CHECK(ReminderLimit BETWEEN 1 AND 100);
IF COL_LENGTH('dbo.MaintenanceRequest','Units') IS NULL
 ALTER TABLE dbo.MaintenanceRequest ADD Units INT NULL CHECK(Units>0);
IF COL_LENGTH('dbo.ReturnItemAssessment','Quantity') IS NULL
 ALTER TABLE dbo.ReturnItemAssessment ADD Quantity INT NULL CHECK(Quantity>0);
IF OBJECT_ID('dbo.UQ_ReturnRecord_Checkout','UQ') IS NOT NULL
BEGIN
 ALTER TABLE dbo.ReturnRecord DROP CONSTRAINT UQ_ReturnRecord_Checkout;
 CREATE INDEX IX_ReturnRecord_Checkout ON dbo.ReturnRecord(CheckoutId);
END;
IF OBJECT_ID('dbo.UQ_Assessment','UQ') IS NOT NULL
BEGIN
 ALTER TABLE dbo.ReturnItemAssessment DROP CONSTRAINT UQ_Assessment;
 CREATE UNIQUE INDEX UX_Assessment_Condition ON dbo.ReturnItemAssessment(ReturnRecordId,EquipmentId,ConditionAtReturn);
END;
COMMIT;
GO
UPDATE a SET Quantity=i.Quantity FROM dbo.ReturnItemAssessment a
JOIN dbo.ReturnRecord r ON r.ReturnRecordId=a.ReturnRecordId
JOIN dbo.CheckoutItem i ON i.CheckoutId=r.CheckoutId AND i.EquipmentId=a.EquipmentId
WHERE a.Quantity IS NULL;
GO
