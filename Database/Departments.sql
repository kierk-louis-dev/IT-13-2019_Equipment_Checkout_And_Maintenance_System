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
