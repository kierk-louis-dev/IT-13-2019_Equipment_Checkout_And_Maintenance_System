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

-- The fixed department list is retired; departments are managed in the app (Categories > Department / Class).
IF OBJECT_ID(N'dbo.CK_Borrowers_Department', N'C') IS NOT NULL
    ALTER TABLE dbo.Borrowers DROP CONSTRAINT CK_Borrowers_Department;

COMMIT;
GO
