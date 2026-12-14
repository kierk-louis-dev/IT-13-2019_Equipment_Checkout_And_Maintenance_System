USE EquipTrack;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- This is the inventory observed at migration time, not an inferred purchase.
INSERT dbo.EquipmentHistory (EquipmentId, ChangeType, NewValue, Reason, ChangedAt)
SELECT e.EquipmentId, N'Inventory snapshot',
    CONCAT(e.Quantity, N' unit(s) at ', l.Name, N' / ', e.Condition, N' / ', e.Status),
    N'Existing stock recorded during inventory setup.', SYSDATETIME()
FROM dbo.Equipment e JOIN dbo.Location l ON l.LocationId=e.LocationId
WHERE NOT EXISTS (SELECT 1 FROM dbo.EquipmentHistory h WITH (UPDLOCK,HOLDLOCK)
    WHERE h.EquipmentId=e.EquipmentId AND h.ChangeType IN (N'Inventory snapshot',N'Acquisition'));

-- Older checkouts may have a status entry without the corresponding custody record.
INSERT dbo.EquipmentHistory (EquipmentId, ChangeType, OldValue, NewValue, Reason, UserId, ChangedAt)
SELECT i.EquipmentId, N'Custody issued', N'Stock', CONCAT(b.BorrowerCode,N' - ',b.FullName),
    CONCAT(N'Checkout #',c.CheckoutId,N', ',i.Quantity,N' unit(s)'), c.IssuedByUserId, c.CheckoutDate
FROM dbo.CheckoutItem i JOIN dbo.Checkout c ON c.CheckoutId=i.CheckoutId
JOIN dbo.Borrowers b ON b.BorrowerId=c.BorrowerId
WHERE NOT EXISTS (SELECT 1 FROM dbo.EquipmentHistory h WITH (UPDLOCK,HOLDLOCK)
    WHERE h.EquipmentId=i.EquipmentId AND h.ChangeType=N'Custody issued'
    AND (h.Reason=CONCAT(N'Checkout #',c.CheckoutId) OR h.Reason LIKE CONCAT(N'Checkout #',c.CheckoutId,N',%')));

INSERT dbo.EquipmentHistory (EquipmentId, ChangeType, NewValue, Reason, ChangedAt)
SELECT m.EquipmentId, N'Work order', N'Reported',
    LEFT(CONCAT(N'Work order #',m.MaintenanceRequestId,N': ',m.IssueDescription),1000), m.ReportedAt
FROM dbo.MaintenanceRequest m
WHERE m.Status=N'Reported' AND NOT EXISTS (
    SELECT 1 FROM dbo.EquipmentHistory h WITH (UPDLOCK,HOLDLOCK)
    WHERE h.EquipmentId=m.EquipmentId AND h.ChangeType=N'Work order'
    AND (h.Reason LIKE CONCAT(N'Work order #',m.MaintenanceRequestId,N':%')
        OR h.Reason LIKE CONCAT(N'%, order #',m.MaintenanceRequestId)
        OR h.ChangedAt=m.ReportedAt AND h.NewValue=N'Reported' AND h.Reason=m.IssueDescription));
COMMIT;
GO
