USE EquipTrack;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID('dbo.CheckoutUnit','U') IS NULL
CREATE TABLE dbo.CheckoutUnit (
    CheckoutId INT NOT NULL,
    EquipmentId INT NOT NULL,
    LoanPosition INT NOT NULL CHECK (LoanPosition > 0),
    UnitNumber INT NOT NULL,
    PRIMARY KEY (CheckoutId, EquipmentId, LoanPosition),
    UNIQUE (CheckoutId, EquipmentId, UnitNumber),
    FOREIGN KEY (CheckoutId, EquipmentId) REFERENCES dbo.CheckoutItem(CheckoutId, EquipmentId),
    FOREIGN KEY (EquipmentId, UnitNumber) REFERENCES dbo.EquipmentUnit(EquipmentId, UnitNumber),
    INDEX IX_CheckoutUnit_Stock (EquipmentId, UnitNumber)
);
IF COL_LENGTH('dbo.MaintenanceRequest','BlocksFromSchedule') IS NULL
    ALTER TABLE dbo.MaintenanceRequest ADD BlocksFromSchedule BIT NOT NULL DEFAULT 0;
IF OBJECT_ID('dbo.MaintenanceUnit','U') IS NULL
BEGIN
    ALTER TABLE dbo.MaintenanceRequest ADD CONSTRAINT UQ_RequestAsset UNIQUE(MaintenanceRequestId,EquipmentId);
    CREATE TABLE dbo.MaintenanceUnit (
        MaintenanceRequestId INT NOT NULL,
        EquipmentId INT NOT NULL,
        UnitNumber INT NOT NULL,
        PRIMARY KEY (MaintenanceRequestId, EquipmentId, UnitNumber),
        FOREIGN KEY (MaintenanceRequestId, EquipmentId) REFERENCES dbo.MaintenanceRequest(MaintenanceRequestId,EquipmentId),
        FOREIGN KEY (EquipmentId, UnitNumber) REFERENCES dbo.EquipmentUnit(EquipmentId,UnitNumber),
        INDEX IX_MaintenanceUnit_Stock (EquipmentId, UnitNumber)
    );
END;
GO
-- Only an asset with one recorded unit and one outstanding loan is unambiguous.
INSERT dbo.CheckoutUnit (CheckoutId,EquipmentId,LoanPosition,UnitNumber)
SELECT i.CheckoutId,i.EquipmentId,1,u.UnitNumber
FROM dbo.CheckoutItem i JOIN dbo.Checkout c ON c.CheckoutId=i.CheckoutId
JOIN dbo.EquipmentUnit u ON u.EquipmentId=i.EquipmentId
WHERE c.ActualReturnDate IS NULL AND i.Quantity=1 AND u.StockState=N'Active'
AND (SELECT COUNT(*) FROM dbo.EquipmentUnit WHERE EquipmentId=i.EquipmentId)=1
AND (SELECT COUNT(*) FROM dbo.CheckoutItem j JOIN dbo.Checkout k ON k.CheckoutId=j.CheckoutId
     WHERE j.EquipmentId=i.EquipmentId AND k.ActualReturnDate IS NULL)=1
AND NOT EXISTS (SELECT 1 FROM dbo.ReturnRecord r JOIN dbo.ReturnItemAssessment a ON a.ReturnRecordId=r.ReturnRecordId
    WHERE r.CheckoutId=i.CheckoutId AND a.EquipmentId=i.EquipmentId)
AND NOT EXISTS (SELECT 1 FROM dbo.CheckoutUnit WHERE CheckoutId=i.CheckoutId AND EquipmentId=i.EquipmentId);

INSERT dbo.MaintenanceUnit (MaintenanceRequestId,EquipmentId,UnitNumber)
SELECT m.MaintenanceRequestId,m.EquipmentId,u.UnitNumber
FROM dbo.MaintenanceRequest m JOIN dbo.EquipmentUnit u ON u.EquipmentId=m.EquipmentId
WHERE m.Status NOT IN ('Completed','Cancelled') AND u.StockState='Active'
AND (m.AffectedUnits IS NULL OR (SELECT COUNT(*) FROM dbo.EquipmentUnit WHERE EquipmentId=m.EquipmentId)=1)
AND NOT EXISTS (SELECT 1 FROM dbo.MaintenanceUnit WHERE MaintenanceRequestId=m.MaintenanceRequestId);
UPDATE m SET AffectedUnits=(SELECT COUNT(*) FROM dbo.MaintenanceUnit u WHERE u.MaintenanceRequestId=m.MaintenanceRequestId),
    BlocksFromSchedule=CASE WHEN m.Status='Scheduled' THEN 1 ELSE 0 END
FROM dbo.MaintenanceRequest m WHERE m.AffectedUnits IS NULL
AND EXISTS (SELECT 1 FROM dbo.MaintenanceUnit u WHERE u.MaintenanceRequestId=m.MaintenanceRequestId);
GO
CREATE OR ALTER VIEW dbo.ReturnedUnit AS
SELECT r.ReturnRecordId,r.CheckoutId,r.ReturnedAt,a.EquipmentId,cu.UnitNumber,a.ConditionAtReturn,a.Missing
FROM dbo.ReturnRecord r JOIN dbo.ReturnItemAssessment a ON a.ReturnRecordId=r.ReturnRecordId
JOIN dbo.CheckoutUnit cu ON cu.CheckoutId=r.CheckoutId AND cu.EquipmentId=a.EquipmentId
AND (a.UnitNumber=0 OR a.UnitNumber=cu.LoanPosition);
GO
COMMIT;
GO
