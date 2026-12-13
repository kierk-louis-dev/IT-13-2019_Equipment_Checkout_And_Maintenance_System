USE EquipTrack;
GO
-- Existing SuspensionReason values remain intact as the historical log before this upgrade.
IF OBJECT_ID(N'dbo.BorrowerStandingEvent', N'U') IS NULL
CREATE TABLE dbo.BorrowerStandingEvent (
    EventId INT IDENTITY(1,1) PRIMARY KEY,
    BorrowerId INT NOT NULL REFERENCES dbo.Borrowers(BorrowerId),
    ChangedBy INT NOT NULL REFERENCES dbo.Users(UserId),
    ChangedAt DATETIME2 NOT NULL,
    Eligible BIT NOT NULL,
    Reason NVARCHAR(MAX) NOT NULL,
    INDEX IX_Standing_Borrower (BorrowerId, EventId)
);
GO
