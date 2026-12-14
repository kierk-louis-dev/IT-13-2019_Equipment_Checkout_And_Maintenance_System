USE EquipTrack;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH('dbo.EquipmentUnit','StockState') IS NULL
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.Equipment e WHERE e.Quantity <>
        (SELECT COUNT(*) FROM dbo.EquipmentUnit u WHERE u.EquipmentId=e.EquipmentId))
        THROW 50001, 'Review mismatched equipment and unit counts before migrating.', 1;
    ALTER TABLE dbo.EquipmentUnit ADD StockState NVARCHAR(20) NOT NULL DEFAULT N'Active'
        CHECK (StockState IN (N'Active',N'Lost',N'Retired',N'Written off',N'Count correction'));
    ALTER TABLE dbo.EquipmentAcquisition ADD IsCorrection BIT NOT NULL DEFAULT 0;
    ALTER TABLE dbo.Equipment DROP CONSTRAINT CK_Equipment_Quantity;
    ALTER TABLE dbo.Equipment ADD CONSTRAINT CK_Equipment_Quantity CHECK (Quantity >= 0);
    EXEC(N'UPDATE u SET StockState=e.Status FROM dbo.EquipmentUnit u JOIN dbo.Equipment e
        ON u.EquipmentId=e.EquipmentId WHERE e.Status IN (N''Retired'',N''Lost'')');
END;
GO
CREATE OR ALTER TRIGGER dbo.SyncUnitStock ON dbo.EquipmentUnit
AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    ;WITH affected AS (SELECT EquipmentId FROM inserted UNION SELECT EquipmentId FROM deleted)
    UPDATE e SET Quantity=(SELECT COUNT(*) FROM dbo.EquipmentUnit u
        WHERE u.EquipmentId=e.EquipmentId AND u.StockState=N'Active')
    FROM dbo.Equipment e JOIN affected a ON a.EquipmentId=e.EquipmentId;
END;
GO
UPDATE e SET Quantity=(SELECT COUNT(*) FROM dbo.EquipmentUnit u
    WHERE u.EquipmentId=e.EquipmentId AND u.StockState=N'Active') FROM dbo.Equipment e;
GO
CREATE OR ALTER TRIGGER dbo.ProtectUnitStock ON dbo.Equipment
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(Quantity) AND EXISTS (SELECT 1 FROM inserted i WHERE
        EXISTS (SELECT 1 FROM dbo.EquipmentAcquisition a WHERE a.EquipmentId=i.EquipmentId)
        AND i.Quantity <> (SELECT COUNT(*) FROM dbo.EquipmentUnit u
            WHERE u.EquipmentId=i.EquipmentId AND u.StockState=N'Active'))
        THROW 50002, 'Stock is calculated from active equipment units.', 1;
END;
GO
COMMIT;
GO
