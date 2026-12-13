USE EquipTrack;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
-- Leave older returns unattributed. The issuing user may be a different person.
IF COL_LENGTH('dbo.ReturnRecord', 'ReceivedByUserId') IS NULL
    ALTER TABLE dbo.ReturnRecord ADD ReceivedByUserId INT NULL
        CONSTRAINT FK_ReturnRecord_ReceivedBy REFERENCES dbo.Users(UserId);
IF COL_LENGTH('dbo.ReturnRecord', 'ReceiptText') IS NULL
    ALTER TABLE dbo.ReturnRecord ADD ReceiptText NVARCHAR(MAX) NULL;
COMMIT;
GO
