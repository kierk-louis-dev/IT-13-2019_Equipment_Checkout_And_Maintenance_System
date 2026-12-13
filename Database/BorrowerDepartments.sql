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

IF OBJECT_ID(N'dbo.CK_Borrowers_Department', N'C') IS NULL
    ALTER TABLE dbo.Borrowers WITH NOCHECK ADD CONSTRAINT CK_Borrowers_Department
    CHECK (DepartmentOrClass IS NOT NULL AND DepartmentOrClass IN (
        N'Department of Accounting Education (DAE)',
        N'Department of Arts and Sciences Education (DASE)',
        N'Department of Business Administration Education (DBAE)',
        N'Department of Criminal Justice Education (DCJE)',
        N'Department of Engineering Education (DEE)',
        N'Department of Hospitality Education (DHE)',
        N'Department of Teacher Education (DTE)',
        N'Department of Computing Education (DCE)',
        N'Graduate School (GS)'
    ));

IF NOT EXISTS (SELECT 1 FROM dbo.Borrowers WHERE DepartmentOrClass IS NULL OR DepartmentOrClass NOT IN (
        N'Department of Accounting Education (DAE)',
        N'Department of Arts and Sciences Education (DASE)',
        N'Department of Business Administration Education (DBAE)',
        N'Department of Criminal Justice Education (DCJE)',
        N'Department of Engineering Education (DEE)',
        N'Department of Hospitality Education (DHE)',
        N'Department of Teacher Education (DTE)',
        N'Department of Computing Education (DCE)',
        N'Graduate School (GS)'
))
    ALTER TABLE dbo.Borrowers WITH CHECK CHECK CONSTRAINT CK_Borrowers_Department;

COMMIT;
GO
