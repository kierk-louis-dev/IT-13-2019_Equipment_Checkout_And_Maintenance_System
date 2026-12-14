USE EquipTrack;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.EquipmentAcquisition', N'U') IS NULL
CREATE TABLE dbo.EquipmentAcquisition (
    AcquisitionId INT IDENTITY PRIMARY KEY,
    EquipmentId INT NOT NULL REFERENCES dbo.Equipment(EquipmentId),
    Quantity INT NOT NULL CHECK (Quantity > 0),
    PurchaseDate DATE NULL,
    WarrantyExpiry DATE NULL,
    UnitCost DECIMAL(18,2) NULL CHECK (UnitCost >= 0),
    Supplier NVARCHAR(150) NULL,
    Receipt NVARCHAR(100) NULL,
    ReceivedAt NVARCHAR(100) NOT NULL,
    OpeningBalance BIT NOT NULL DEFAULT 0,
    UNIQUE (EquipmentId, AcquisitionId)
);

IF OBJECT_ID(N'dbo.EquipmentUnit', N'U') IS NULL
CREATE TABLE dbo.EquipmentUnit (
    EquipmentId INT NOT NULL,
    AcquisitionId INT NOT NULL,
    UnitNumber INT NOT NULL CHECK (UnitNumber > 0),
    SerialNumber NVARCHAR(100) NULL,
    PRIMARY KEY (EquipmentId, UnitNumber),
    FOREIGN KEY (EquipmentId, AcquisitionId)
        REFERENCES dbo.EquipmentAcquisition(EquipmentId, AcquisitionId)
);

-- Opening balances describe current stock. Never infer a supplier or purchase price.
INSERT dbo.EquipmentAcquisition (EquipmentId, Quantity, PurchaseDate, WarrantyExpiry, UnitCost, ReceivedAt, OpeningBalance)
SELECT e.EquipmentId, e.Quantity, e.PurchaseDate, e.WarrantyExpiry, NULLIF(e.Cost,0), l.Name, 1
FROM dbo.Equipment e JOIN dbo.Location l ON e.LocationId = l.LocationId
WHERE NOT EXISTS (SELECT 1 FROM dbo.EquipmentAcquisition a WHERE a.EquipmentId=e.EquipmentId);

;WITH units AS (
    SELECT a.EquipmentId, a.AcquisitionId, a.Quantity, 1 AS n
    FROM dbo.EquipmentAcquisition a
    WHERE a.OpeningBalance=1 AND NOT EXISTS (SELECT 1 FROM dbo.EquipmentUnit u WHERE u.AcquisitionId=a.AcquisitionId)
    UNION ALL
    SELECT EquipmentId, AcquisitionId, Quantity, n+1 FROM units WHERE n < Quantity
)
INSERT dbo.EquipmentUnit (EquipmentId, AcquisitionId, UnitNumber, SerialNumber)
SELECT u.EquipmentId, u.AcquisitionId, u.n, CASE WHEN u.Quantity=1 THEN e.SerialNumber END
FROM units u JOIN dbo.Equipment e ON e.EquipmentId=u.EquipmentId
OPTION (MAXRECURSION 0);
COMMIT;
GO
