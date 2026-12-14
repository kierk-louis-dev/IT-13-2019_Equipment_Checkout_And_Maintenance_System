/* EquipTrack_Backup.sql - script backup of the schema and seed data.
   Written from EquipTrack.sql; it was NOT exported from a live server and holds no live data.
   Run it on a server to recreate the initial EquipTrack database. For real data, take a .bak (see README.md). */
IF DB_ID(N'EquipTrack') IS NULL
    CREATE DATABASE EquipTrack;
GO
USE EquipTrack;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    UserId          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Username        NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    FullName        NVARCHAR(150) NOT NULL,
    Role            NVARCHAR(20)  NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Staff')),
    IsActive        BIT           NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    PasswordHash    NVARCHAR(100) NOT NULL,
    PasswordSalt    NVARCHAR(100) NOT NULL
);
GO

IF OBJECT_ID(N'dbo.Borrowers', N'U') IS NULL
CREATE TABLE dbo.Borrowers (
    BorrowerId          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Borrowers PRIMARY KEY,
    BorrowerCode        NVARCHAR(30)  NOT NULL CONSTRAINT UQ_Borrowers_Code UNIQUE,
    FullName            NVARCHAR(150) NOT NULL,
    DepartmentOrClass   NVARCHAR(100) NULL,
    ContactNumber       NVARCHAR(30)  NULL,
    BorrowingLimit      INT           NOT NULL CONSTRAINT CK_Borrowers_Limit CHECK (BorrowingLimit >= 0),
    IsActive            BIT           NOT NULL CONSTRAINT DF_Borrowers_IsActive DEFAULT (1),
    IsEligible          BIT           NOT NULL CONSTRAINT DF_Borrowers_IsEligible DEFAULT (1),
    SuspensionReason    NVARCHAR(500) NULL,
    SuspendedAt         DATETIME2(0)  NULL,
    SuspendedByUserId   INT           NULL CONSTRAINT FK_Borrowers_Users REFERENCES dbo.Users (UserId),
    INDEX IX_Borrowers_SuspendedBy (SuspendedByUserId)
);
GO

IF OBJECT_ID(N'dbo.EquipmentCategory', N'U') IS NULL
CREATE TABLE dbo.EquipmentCategory (
    EquipmentCategoryId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EquipmentCategory PRIMARY KEY,
    Name                NVARCHAR(100) NOT NULL CONSTRAINT UQ_EquipmentCategory_Name UNIQUE,
    Description         NVARCHAR(500) NULL,
    IsActive            BIT           NOT NULL CONSTRAINT DF_EquipmentCategory_IsActive DEFAULT (1)
);
GO

IF OBJECT_ID(N'dbo.Location', N'U') IS NULL
CREATE TABLE dbo.Location (
    LocationId          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Location PRIMARY KEY,
    Name                NVARCHAR(100) NOT NULL CONSTRAINT UQ_Location_Name UNIQUE,
    Description         NVARCHAR(500) NULL,
    IsActive            BIT           NOT NULL CONSTRAINT DF_Location_IsActive DEFAULT (1)
);
GO

IF OBJECT_ID(N'dbo.Equipment', N'U') IS NULL
CREATE TABLE dbo.Equipment (
    EquipmentId         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Equipment PRIMARY KEY,
    AssetTag            NVARCHAR(50)   NOT NULL CONSTRAINT UQ_Equipment_AssetTag UNIQUE,
    Name                NVARCHAR(150)  NOT NULL,
    Description         NVARCHAR(1000) NULL,
    CategoryId          INT            NOT NULL CONSTRAINT FK_Equipment_Category REFERENCES dbo.EquipmentCategory (EquipmentCategoryId),
    LocationId          INT            NOT NULL CONSTRAINT FK_Equipment_Location REFERENCES dbo.Location (LocationId),
    Brand               NVARCHAR(100)  NULL,
    Model               NVARCHAR(100)  NULL,
    SerialNumber        NVARCHAR(100)  NULL,
    PurchaseDate        DATE           NULL,
    Cost                DECIMAL(18,2)  NOT NULL CONSTRAINT CK_Equipment_Cost CHECK (Cost >= 0),
    WarrantyExpiry      DATE           NULL,
    Condition           NVARCHAR(20)   NOT NULL CONSTRAINT CK_Equipment_Condition CHECK (Condition IN (N'Excellent', N'Good', N'Fair', N'Damaged', N'Missing')),
    Status              NVARCHAR(20)   NOT NULL CONSTRAINT CK_Equipment_Status CHECK (Status IN (N'Available', N'Reserved', N'CheckedOut', N'UnderMaintenance', N'Lost', N'Retired')),
    Quantity            INT            NOT NULL CONSTRAINT CK_Equipment_Quantity CHECK (Quantity >= 1),
    PhotoPath           NVARCHAR(400)  NULL,
    INDEX IX_Equipment_Category (CategoryId),
    INDEX IX_Equipment_Location (LocationId),
    INDEX IX_Equipment_Status (Status)
);
GO

IF OBJECT_ID(N'dbo.Reservation', N'U') IS NULL
CREATE TABLE dbo.Reservation (
    ReservationId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reservation PRIMARY KEY,
    EquipmentId         INT            NOT NULL CONSTRAINT FK_Reservation_Equipment REFERENCES dbo.Equipment (EquipmentId),
    BorrowerId          INT            NOT NULL CONSTRAINT FK_Reservation_Borrowers REFERENCES dbo.Borrowers (BorrowerId),
    PickupDate          DATETIME2(0)   NOT NULL,
    ReturnDate          DATETIME2(0)   NOT NULL,
    Status              NVARCHAR(20)   NOT NULL CONSTRAINT CK_Reservation_Status CHECK (Status IN (N'Pending', N'Confirmed', N'Declined', N'Cancelled', N'Waitlisted', N'Fulfilled')),
    CreatedAt           DATETIME2(0)   NOT NULL,
    Notes               NVARCHAR(1000) NULL,
    Quantity            INT            NOT NULL CONSTRAINT DF_Reservation_Quantity DEFAULT (1) CONSTRAINT CK_Reservation_Quantity CHECK (Quantity >= 1),
    CheckoutId          INT            NULL,
    CONSTRAINT CK_Reservation_Dates CHECK (CAST(ReturnDate AS DATE) >= CAST(PickupDate AS DATE)),
    INDEX IX_Reservation_EquipmentDates (EquipmentId, PickupDate, ReturnDate),
    INDEX IX_Reservation_Borrower (BorrowerId),
    INDEX IX_Reservation_Checkout (CheckoutId)
);
GO

IF OBJECT_ID(N'dbo.Checkout', N'U') IS NULL
CREATE TABLE dbo.Checkout (
    CheckoutId          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Checkout PRIMARY KEY,
    BorrowerId          INT            NOT NULL CONSTRAINT FK_Checkout_Borrowers REFERENCES dbo.Borrowers (BorrowerId),
    CheckoutDate        DATETIME2(0)   NOT NULL,
    DueDate             DATETIME2(0)   NOT NULL,
    ActualReturnDate    DATETIME2(0)   NULL,
    IssuedByUserId      INT            NULL CONSTRAINT FK_Checkout_Users REFERENCES dbo.Users (UserId),
    ConditionAtCheckout NVARCHAR(20)   NOT NULL CONSTRAINT CK_Checkout_Condition CHECK (ConditionAtCheckout IN (N'Excellent', N'Good', N'Fair', N'Damaged', N'Missing')),
    ReservationId       INT            NULL CONSTRAINT FK_Checkout_Reservation REFERENCES dbo.Reservation (ReservationId),
    PenaltyAmount       DECIMAL(18,2)  NOT NULL CONSTRAINT DF_Checkout_Penalty DEFAULT (0) CONSTRAINT CK_Checkout_Penalty CHECK (PenaltyAmount >= 0),
    CONSTRAINT CK_Checkout_DueDate CHECK (CAST(DueDate AS DATE) >= CAST(CheckoutDate AS DATE)),
    INDEX IX_Checkout_Borrower (BorrowerId, ActualReturnDate),
    INDEX IX_Checkout_Active (ActualReturnDate, DueDate),
    INDEX IX_Checkout_IssuedBy (IssuedByUserId),
    INDEX IX_Checkout_Reservation (ReservationId)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Reservation_Checkout')
    ALTER TABLE dbo.Reservation ADD CONSTRAINT FK_Reservation_Checkout FOREIGN KEY (CheckoutId) REFERENCES dbo.Checkout (CheckoutId);
GO

IF OBJECT_ID(N'dbo.CheckoutItem', N'U') IS NULL
CREATE TABLE dbo.CheckoutItem (
    CheckoutItemId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CheckoutItem PRIMARY KEY,
    CheckoutId          INT            NOT NULL CONSTRAINT FK_CheckoutItem_Checkout REFERENCES dbo.Checkout (CheckoutId),
    EquipmentId         INT            NOT NULL CONSTRAINT FK_CheckoutItem_Equipment REFERENCES dbo.Equipment (EquipmentId),
    Quantity            INT            NOT NULL CONSTRAINT CK_CheckoutItem_Quantity CHECK (Quantity >= 1),
    ConditionAtCheckout NVARCHAR(20)   NOT NULL CONSTRAINT CK_CheckoutItem_Condition CHECK (ConditionAtCheckout IN (N'Excellent', N'Good', N'Fair', N'Damaged', N'Missing')),
    CONSTRAINT UQ_CheckoutItem UNIQUE (CheckoutId, EquipmentId),
    INDEX IX_CheckoutItem_Equipment (EquipmentId)
);
GO

IF OBJECT_ID(N'dbo.ReturnRecord', N'U') IS NULL
CREATE TABLE dbo.ReturnRecord (
    ReturnRecordId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ReturnRecord PRIMARY KEY,
    CheckoutId          INT            NOT NULL CONSTRAINT UQ_ReturnRecord_Checkout UNIQUE CONSTRAINT FK_ReturnRecord_Checkout REFERENCES dbo.Checkout (CheckoutId),
    ReturnedAt          DATETIME2(0)   NOT NULL,
    ReturnedCondition   NVARCHAR(20)   NOT NULL CONSTRAINT CK_ReturnRecord_Condition CHECK (ReturnedCondition IN (N'Excellent', N'Good', N'Fair', N'Damaged', N'Missing')),
    IssueType           NVARCHAR(100)  NULL,
    MissingAccessories  NVARCHAR(1000) NULL,
    Notes               NVARCHAR(2000) NULL,
    PhotoPath           NVARCHAR(400)  NULL,
    RequiresMaintenance BIT            NOT NULL CONSTRAINT DF_ReturnRecord_Maintenance DEFAULT (0)
);
GO

IF OBJECT_ID(N'dbo.ReturnItemAssessment', N'U') IS NULL
CREATE TABLE dbo.ReturnItemAssessment (
    ReturnItemAssessmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ReturnItemAssessment PRIMARY KEY,
    ReturnRecordId      INT            NOT NULL CONSTRAINT FK_Assessment_ReturnRecord REFERENCES dbo.ReturnRecord (ReturnRecordId),
    EquipmentId         INT            NOT NULL CONSTRAINT FK_Assessment_Equipment REFERENCES dbo.Equipment (EquipmentId),
    ConditionAtReturn   NVARCHAR(20)   NOT NULL CONSTRAINT CK_Assessment_Condition CHECK (ConditionAtReturn IN (N'Excellent', N'Good', N'Fair', N'Damaged', N'Missing')),
    Missing             BIT            NOT NULL CONSTRAINT DF_Assessment_Missing DEFAULT (0),
    CONSTRAINT UQ_Assessment UNIQUE (ReturnRecordId, EquipmentId),
    INDEX IX_Assessment_Equipment (EquipmentId)
);
GO

IF OBJECT_ID(N'dbo.ConditionReport', N'U') IS NULL
CREATE TABLE dbo.ConditionReport (
    ConditionReportId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ConditionReport PRIMARY KEY,
    EquipmentId         INT            NOT NULL CONSTRAINT FK_ConditionReport_Equipment REFERENCES dbo.Equipment (EquipmentId),
    CheckoutId          INT            NULL CONSTRAINT FK_ConditionReport_Checkout REFERENCES dbo.Checkout (CheckoutId),
    Condition           NVARCHAR(20)   NOT NULL CONSTRAINT CK_ConditionReport_Condition CHECK (Condition IN (N'Excellent', N'Good', N'Fair', N'Damaged', N'Missing')),
    Notes               NVARCHAR(2000) NULL,
    ReportedAt          DATETIME2(0)   NOT NULL,
    INDEX IX_ConditionReport_Equipment (EquipmentId, ReportedAt),
    INDEX IX_ConditionReport_Checkout (CheckoutId)
);
GO

IF OBJECT_ID(N'dbo.DamageReport', N'U') IS NULL
CREATE TABLE dbo.DamageReport (
    DamageReportId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DamageReport PRIMARY KEY,
    EquipmentId         INT            NOT NULL CONSTRAINT FK_DamageReport_Equipment REFERENCES dbo.Equipment (EquipmentId),
    CheckoutId          INT            NULL CONSTRAINT FK_DamageReport_Checkout REFERENCES dbo.Checkout (CheckoutId),
    Description         NVARCHAR(2000) NULL,
    Charge              DECIMAL(18,2)  NULL CONSTRAINT CK_DamageReport_Charge CHECK (Charge >= 0),
    ReportedAt          DATETIME2(0)   NOT NULL,
    Status              NVARCHAR(20)   NOT NULL CONSTRAINT DF_DamageReport_Status DEFAULT (N'Open') CONSTRAINT CK_DamageReport_Status CHECK (Status IN (N'Open', N'UnderReview', N'Resolved')),
    ResolutionNotes     NVARCHAR(2000) NULL,
    ReviewedByUserId    INT            NULL CONSTRAINT FK_DamageReport_Users REFERENCES dbo.Users (UserId),
    INDEX IX_DamageReport_Equipment (EquipmentId),
    INDEX IX_DamageReport_Checkout (CheckoutId),
    INDEX IX_DamageReport_Status (Status),
    INDEX IX_DamageReport_ReviewedBy (ReviewedByUserId)
);
GO

IF OBJECT_ID(N'dbo.ReminderRecord', N'U') IS NULL
CREATE TABLE dbo.ReminderRecord (
    ReminderRecordId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ReminderRecord PRIMARY KEY,
    CheckoutId          INT            NOT NULL CONSTRAINT FK_ReminderRecord_Checkout REFERENCES dbo.Checkout (CheckoutId),
    SentAt              DATETIME2(0)   NOT NULL,
    Note                NVARCHAR(1000) NULL,
    UserId              INT            NULL CONSTRAINT FK_ReminderRecord_Users REFERENCES dbo.Users (UserId),
    INDEX IX_ReminderRecord_Checkout (CheckoutId, SentAt),
    INDEX IX_ReminderRecord_User (UserId)
);
GO

IF OBJECT_ID(N'dbo.MaintenanceRequest', N'U') IS NULL
CREATE TABLE dbo.MaintenanceRequest (
    MaintenanceRequestId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MaintenanceRequest PRIMARY KEY,
    EquipmentId         INT            NOT NULL CONSTRAINT FK_MaintenanceRequest_Equipment REFERENCES dbo.Equipment (EquipmentId),
    IssueDescription    NVARCHAR(2000) NULL,
    AssignedTechnician  NVARCHAR(150)  NULL,
    ScheduledDate       DATETIME2(0)   NULL,
    CompletedDate       DATETIME2(0)   NULL,
    Cost                DECIMAL(18,2)  NOT NULL CONSTRAINT CK_MaintenanceRequest_Cost CHECK (Cost >= 0),
    WorkPerformed       NVARCHAR(2000) NULL,
    Status              NVARCHAR(20)   NOT NULL CONSTRAINT CK_MaintenanceRequest_Status CHECK (Status IN (N'Reported', N'Scheduled', N'InProgress', N'Completed', N'Cancelled')),
    EquipmentStatusBeforeMaintenance NVARCHAR(20) NULL CONSTRAINT CK_MaintenanceRequest_Before CHECK (EquipmentStatusBeforeMaintenance IN (N'Available', N'Reserved', N'CheckedOut', N'UnderMaintenance', N'Lost', N'Retired')),
    ReportedAt          DATETIME2(0)   NOT NULL,
    Vendor              NVARCHAR(150)  NULL,
    INDEX IX_MaintenanceRequest_Equipment (EquipmentId),
    INDEX IX_MaintenanceRequest_Status (Status)
);
GO

/* EquipmentId is not stored here (3NF): it is determined by MaintenanceRequestId and joined when read. */
IF OBJECT_ID(N'dbo.MaintenanceRecord', N'U') IS NULL
CREATE TABLE dbo.MaintenanceRecord (
    MaintenanceRecordId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MaintenanceRecord PRIMARY KEY,
    MaintenanceRequestId INT           NOT NULL CONSTRAINT FK_MaintenanceRecord_Request REFERENCES dbo.MaintenanceRequest (MaintenanceRequestId),
    CompletedDate       DATETIME2(0)   NOT NULL,
    Technician          NVARCHAR(150)  NULL,
    Vendor              NVARCHAR(150)  NULL,
    Cost                DECIMAL(18,2)  NOT NULL CONSTRAINT CK_MaintenanceRecord_Cost CHECK (Cost >= 0),
    WorkPerformed       NVARCHAR(2000) NULL,
    INDEX IX_MaintenanceRecord_Request (MaintenanceRequestId)
);
GO

IF OBJECT_ID(N'dbo.EquipmentHistory', N'U') IS NULL
CREATE TABLE dbo.EquipmentHistory (
    EquipmentHistoryId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EquipmentHistory PRIMARY KEY,
    EquipmentId         INT            NOT NULL CONSTRAINT FK_EquipmentHistory_Equipment REFERENCES dbo.Equipment (EquipmentId),
    ChangeType          NVARCHAR(100)  NOT NULL,
    OldValue            NVARCHAR(2000) NULL,
    NewValue            NVARCHAR(2000) NULL,
    Reason              NVARCHAR(1000) NULL,
    UserId              INT            NULL CONSTRAINT FK_EquipmentHistory_Users REFERENCES dbo.Users (UserId),
    ChangedAt           DATETIME2(0)   NOT NULL,
    INDEX IX_EquipmentHistory_Equipment (EquipmentId, ChangedAt),
    INDEX IX_EquipmentHistory_User (UserId)
);
GO

IF OBJECT_ID(N'dbo.Policy', N'U') IS NULL
CREATE TABLE dbo.Policy (
    PolicyId              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Policy PRIMARY KEY,
    DefaultBorrowingLimit INT           NOT NULL CONSTRAINT CK_Policy_Limit CHECK (DefaultBorrowingLimit >= 0),
    DefaultLoanDays       INT           NOT NULL CONSTRAINT CK_Policy_LoanDays CHECK (DefaultLoanDays >= 1),
    PenaltyPerDay         DECIMAL(18,2) NOT NULL CONSTRAINT CK_Policy_Penalty CHECK (PenaltyPerDay >= 0),
    GraceDays             INT           NOT NULL CONSTRAINT CK_Policy_Grace CHECK (GraceDays >= 0)
);
GO

/* ---------- Seed data (only into empty tables) ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Policy)
    INSERT INTO dbo.Policy (DefaultBorrowingLimit, DefaultLoanDays, PenaltyPerDay, GraceDays)
    VALUES (3, 7, 10.00, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.EquipmentCategory)
    INSERT INTO dbo.EquipmentCategory (Name, Description) VALUES
    (N'Camera', N'Still and video cameras'),
    (N'Laptop', N'Portable computers'),
    (N'Projector', N'Projectors and display equipment'),
    (N'Audio', N'Microphones, speakers and recorders');

IF NOT EXISTS (SELECT 1 FROM dbo.Location)
    INSERT INTO dbo.Location (Name, Description) VALUES
    (N'Media Room', N'Media production room'),
    (N'IT Room', N'IT office storage'),
    (N'AV Cabinet', N'Audio-visual cabinet');

IF NOT EXISTS (SELECT 1 FROM dbo.Equipment)
    INSERT INTO dbo.Equipment (AssetTag, Name, CategoryId, LocationId, Brand, Model, Cost, Condition, Status, Quantity)
    SELECT v.AssetTag, v.Name, c.EquipmentCategoryId, l.LocationId, v.Brand, v.Model, 0, v.Condition, v.Status, 1
    FROM (VALUES
        (N'CAM-001', N'Canon EOS Camera',     N'Camera',    N'Media Room', N'Canon', N'EOS 90D',       N'Excellent', N'Available'),
        (N'LAP-014', N'Dell Latitude Laptop', N'Laptop',    N'IT Room',    N'Dell',  N'Latitude 5420', N'Good',      N'Available'),
        (N'PRO-008', N'Epson Projector',      N'Projector', N'AV Cabinet', N'Epson', N'EB-X06',        N'Damaged',   N'UnderMaintenance'),
        (N'MIC-021', N'Wireless Microphone',  N'Audio',     N'Media Room', N'Shure', N'BLX24',         N'Good',      N'Available')
    ) AS v (AssetTag, Name, Category, LocationName, Brand, Model, Condition, Status)
    JOIN dbo.EquipmentCategory c ON c.Name = v.Category
    JOIN dbo.Location l ON l.Name = v.LocationName;

IF NOT EXISTS (SELECT 1 FROM dbo.MaintenanceRequest)
    INSERT INTO dbo.MaintenanceRequest (EquipmentId, IssueDescription, Cost, Status, EquipmentStatusBeforeMaintenance, ReportedAt)
    SELECT EquipmentId, N'Projector reported as damaged.', 0, N'Reported', N'Available', SYSDATETIME()
    FROM dbo.Equipment WHERE AssetTag = N'PRO-008' AND Status = N'UnderMaintenance';

IF NOT EXISTS (SELECT 1 FROM dbo.Borrowers)
    INSERT INTO dbo.Borrowers (BorrowerCode, FullName, DepartmentOrClass, ContactNumber, BorrowingLimit, IsEligible, SuspensionReason, SuspendedAt) VALUES
    (N'BRW-1001', N'Jamie Rivera',  N'Department of Computing Education (DCE)',         N'0917-555-0101', 3, 1, NULL, NULL),
    (N'BRW-1002', N'Morgan Santos', N'Department of Arts and Sciences Education (DASE)', N'0917-555-0102', 2, 1, NULL, NULL),
    (N'BRW-1003', N'Lee Garcia',    N'Department of Computing Education (DCE)',         N'0917-555-0103', 2, 0, N'Unresolved damage report', SYSDATETIME());
GO

USE EquipTrack;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Only translate known sample records. Other legacy values remain until edited.
UPDATE b SET DepartmentOrClass = m.Department
FROM dbo.Borrowers b
JOIN (VALUES
    (N'BRW-1001', N'IT-13', N'Department of Computing Education (DCE)'),
    (N'BRW-1002', N'Media Studies', N'Department of Arts and Sciences Education (DASE)'),
    (N'BRW-1003', N'IT-12', N'Department of Computing Education (DCE)')
) m(Code, Legacy, Department)
ON b.BorrowerCode = m.Code AND b.DepartmentOrClass = m.Legacy;

IF OBJECT_ID(N'dbo.CK_Borrowers_Department', N'C') IS NOT NULL
    ALTER TABLE dbo.Borrowers DROP CONSTRAINT CK_Borrowers_Department;

COMMIT;
GO

USE EquipTrack;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Departments / classes are managed in the app (Categories > Department / Class), so the fixed list is retired.
IF OBJECT_ID(N'dbo.CK_Borrowers_Department', N'C') IS NOT NULL
    ALTER TABLE dbo.Borrowers DROP CONSTRAINT CK_Borrowers_Department;

IF OBJECT_ID(N'dbo.Department', N'U') IS NULL
    CREATE TABLE dbo.Department (
        DepartmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Department PRIMARY KEY,
        Name         NVARCHAR(100) NOT NULL CONSTRAINT UQ_Department_Name UNIQUE
    );
COMMIT;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;
-- Seed once: the standard departments, plus any value already used by a borrower so nobody is orphaned.
IF NOT EXISTS (SELECT 1 FROM dbo.Department)
    INSERT INTO dbo.Department (Name)
    SELECT Name FROM (VALUES
        (N'Department of Accounting Education (DAE)'),
        (N'Department of Arts and Sciences Education (DASE)'),
        (N'Department of Business Administration Education (DBAE)'),
        (N'Department of Criminal Justice Education (DCJE)'),
        (N'Department of Engineering Education (DEE)'),
        (N'Department of Hospitality Education (DHE)'),
        (N'Department of Teacher Education (DTE)'),
        (N'Department of Computing Education (DCE)'),
        (N'Graduate School (GS)')
    ) d(Name)
    UNION
    SELECT DISTINCT LTRIM(RTRIM(DepartmentOrClass)) FROM dbo.Borrowers
    WHERE DepartmentOrClass IS NOT NULL AND LTRIM(RTRIM(DepartmentOrClass)) <> N'';
COMMIT;
GO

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
