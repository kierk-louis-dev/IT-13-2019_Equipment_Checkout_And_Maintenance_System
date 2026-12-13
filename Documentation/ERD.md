# EquipTrack Entity Relationship Diagram

Generated from `Database/EquipTrack.sql`. Columns marked "null" are optional; all others are required.
`decimal(18_2)` means `decimal(18,2)` (Mermaid does not allow a comma in a type).

```mermaid
erDiagram
    Users |o--o{ Borrowers : "SuspendedByUserId"
    EquipmentCategory ||--o{ Equipment : "CategoryId"
    Location ||--o{ Equipment : "LocationId"
    Equipment ||--o{ Reservation : "EquipmentId"
    Borrowers ||--o{ Reservation : "BorrowerId"
    Borrowers ||--o{ Checkout : "BorrowerId"
    Users |o--o{ Checkout : "IssuedByUserId"
    Reservation |o--o{ Checkout : "ReservationId"
    Checkout ||--o{ CheckoutItem : "CheckoutId"
    Equipment ||--o{ CheckoutItem : "EquipmentId"
    Checkout ||--o| ReturnRecord : "CheckoutId"
    ReturnRecord ||--o{ ReturnItemAssessment : "ReturnRecordId"
    Equipment ||--o{ ReturnItemAssessment : "EquipmentId"
    Equipment ||--o{ ConditionReport : "EquipmentId"
    Checkout |o--o{ ConditionReport : "CheckoutId"
    Equipment ||--o{ DamageReport : "EquipmentId"
    Checkout |o--o{ DamageReport : "CheckoutId"
    Users |o--o{ DamageReport : "ReviewedByUserId"
    Checkout ||--o{ ReminderRecord : "CheckoutId"
    Users |o--o{ ReminderRecord : "UserId"
    Equipment ||--o{ MaintenanceRequest : "EquipmentId"
    MaintenanceRequest ||--o{ MaintenanceRecord : "MaintenanceRequestId"
    Equipment ||--o{ EquipmentHistory : "EquipmentId"
    Users |o--o{ EquipmentHistory : "UserId"
    Checkout |o--o{ Reservation : "CheckoutId"

    Users {
        int UserId PK
        nvarchar(50) Username UK
        nvarchar(150) FullName
        nvarchar(20) Role
        bit IsActive
        nvarchar(100) PasswordHash
        nvarchar(100) PasswordSalt
    }
    Borrowers {
        int BorrowerId PK
        nvarchar(30) BorrowerCode UK
        nvarchar(150) FullName
        nvarchar(100) DepartmentOrClass "null"
        nvarchar(30) ContactNumber "null"
        int BorrowingLimit
        bit IsActive
        bit IsEligible
        nvarchar(500) SuspensionReason "null"
        datetime2(0) SuspendedAt "null"
        int SuspendedByUserId FK "null"
    }
    EquipmentCategory {
        int EquipmentCategoryId PK
        nvarchar(100) Name UK
        nvarchar(500) Description "null"
        bit IsActive
    }
    Location {
        int LocationId PK
        nvarchar(100) Name UK
        nvarchar(500) Description "null"
        bit IsActive
    }
    Equipment {
        int EquipmentId PK
        nvarchar(50) AssetTag UK
        nvarchar(150) Name
        nvarchar(1000) Description "null"
        int CategoryId FK
        int LocationId FK
        nvarchar(100) Brand "null"
        nvarchar(100) Model "null"
        nvarchar(100) SerialNumber "null"
        date PurchaseDate "null"
        decimal(18_2) Cost
        date WarrantyExpiry "null"
        nvarchar(20) Condition
        nvarchar(20) Status
        int Quantity
        nvarchar(400) PhotoPath "null"
    }
    Reservation {
        int ReservationId PK
        int EquipmentId FK
        int BorrowerId FK
        datetime2(0) PickupDate
        datetime2(0) ReturnDate
        nvarchar(20) Status
        datetime2(0) CreatedAt
        nvarchar(1000) Notes "null"
        int Quantity
        int CheckoutId FK "null"
    }
    Checkout {
        int CheckoutId PK
        int BorrowerId FK
        datetime2(0) CheckoutDate
        datetime2(0) DueDate
        datetime2(0) ActualReturnDate "null"
        int IssuedByUserId FK "null"
        nvarchar(20) ConditionAtCheckout
        int ReservationId FK "null"
        decimal(18_2) PenaltyAmount
    }
    CheckoutItem {
        int CheckoutItemId PK
        int CheckoutId FK
        int EquipmentId FK
        int Quantity
        nvarchar(20) ConditionAtCheckout
    }
    ReturnRecord {
        int ReturnRecordId PK
        int CheckoutId FK, UK
        datetime2(0) ReturnedAt
        nvarchar(20) ReturnedCondition
        nvarchar(100) IssueType "null"
        nvarchar(1000) MissingAccessories "null"
        nvarchar(2000) Notes "null"
        nvarchar(400) PhotoPath "null"
        bit RequiresMaintenance
    }
    ReturnItemAssessment {
        int ReturnItemAssessmentId PK
        int ReturnRecordId FK
        int EquipmentId FK
        nvarchar(20) ConditionAtReturn
        bit Missing
    }
    ConditionReport {
        int ConditionReportId PK
        int EquipmentId FK
        int CheckoutId FK "null"
        nvarchar(20) Condition
        nvarchar(2000) Notes "null"
        datetime2(0) ReportedAt
    }
    DamageReport {
        int DamageReportId PK
        int EquipmentId FK
        int CheckoutId FK "null"
        nvarchar(2000) Description "null"
        decimal(18_2) Charge "null"
        datetime2(0) ReportedAt
        nvarchar(20) Status
        nvarchar(2000) ResolutionNotes "null"
        int ReviewedByUserId FK "null"
    }
    ReminderRecord {
        int ReminderRecordId PK
        int CheckoutId FK
        datetime2(0) SentAt
        nvarchar(1000) Note "null"
        int UserId FK "null"
    }
    MaintenanceRequest {
        int MaintenanceRequestId PK
        int EquipmentId FK
        nvarchar(2000) IssueDescription "null"
        nvarchar(150) AssignedTechnician "null"
        datetime2(0) ScheduledDate "null"
        datetime2(0) CompletedDate "null"
        decimal(18_2) Cost
        nvarchar(2000) WorkPerformed "null"
        nvarchar(20) Status
        nvarchar(20) EquipmentStatusBeforeMaintenance "null"
        datetime2(0) ReportedAt
        nvarchar(150) Vendor "null"
    }
    MaintenanceRecord {
        int MaintenanceRecordId PK
        int MaintenanceRequestId FK
        datetime2(0) CompletedDate
        nvarchar(150) Technician "null"
        nvarchar(150) Vendor "null"
        decimal(18_2) Cost
        nvarchar(2000) WorkPerformed "null"
    }
    EquipmentHistory {
        int EquipmentHistoryId PK
        int EquipmentId FK
        nvarchar(100) ChangeType
        nvarchar(2000) OldValue "null"
        nvarchar(2000) NewValue "null"
        nvarchar(1000) Reason "null"
        int UserId FK "null"
        datetime2(0) ChangedAt
    }
    Policy {
        int PolicyId PK
        int DefaultBorrowingLimit
        int DefaultLoanDays
        decimal(18_2) PenaltyPerDay
        int GraceDays
    }
```

## Composite unique keys

| Table | Columns |
| --- | --- |
| CheckoutItem | CheckoutId, EquipmentId |
| ReturnItemAssessment | ReturnRecordId, EquipmentId |

## Notes

- `Reservation.CheckoutId` and `Checkout.ReservationId` link the two records in both directions, as the model contract requires. The application must keep them consistent.
- `MaintenanceRecord.EquipmentId` and `DamageReport.Resolved` exist in the C# models but are not stored: they follow from `MaintenanceRequestId` and `Status`.
- `Policy` holds one row and has no relationships.
