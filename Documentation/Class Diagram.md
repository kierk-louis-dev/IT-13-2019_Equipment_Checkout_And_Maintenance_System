# EquipTrack Class Diagram

```mermaid
classDiagram
    class User {
        <<abstract>>
        +int UserId
        +string Username
        +string FullName
        +UserRole Role
        +bool IsActive
        +string PasswordHash
        +string PasswordSalt
        +CanManageEquipment() bool
    }
    class Borrower {
        +int BorrowerId
        +string BorrowerCode
        +string FullName
        +string DepartmentOrClass
        +string ContactNumber
        +int BorrowingLimit
        +bool IsActive
        +bool IsEligible
        +string SuspensionReason
        +DateTime? SuspendedAt
        +int? SuspendedByUserId
        +CanBorrow(int) bool
    }
    class EquipmentCategory {
        +int EquipmentCategoryId
        +string Name
        +string Description
        +bool IsActive
    }
    class Location {
        +int LocationId
        +string Name
        +string Description
        +bool IsActive
    }
    class Equipment {
        +int EquipmentId
        +string AssetTag
        +string Name
        +string Description
        +int CategoryId
        +int LocationId
        +string Category
        +string Brand
        +string Model
        +string SerialNumber
        +DateTime? PurchaseDate
        +decimal Cost
        +DateTime? WarrantyExpiry
        +string StorageLocation
        +EquipmentCondition Condition
        +EquipmentStatus Status
        +int Quantity
        +string PhotoPath
        +CanBeReserved() bool
        +CanBeCheckedOut() bool
    }
    class Reservation {
        +int ReservationId
        +int EquipmentId
        +int BorrowerId
        +DateTime PickupDate
        +DateTime ReturnDate
        +ReservationStatus Status
        +DateTime CreatedAt
        +string Notes
        +int Quantity
        +int? CheckoutId
        +HasValidDates() bool
        +Overlaps(Reservation) bool
    }
    class Checkout {
        +int CheckoutId
        +int BorrowerId
        +DateTime CheckoutDate
        +DateTime DueDate
        +DateTime? ActualReturnDate
        +int IssuedByUserId
        +EquipmentCondition ConditionAtCheckout
        +int? ReservationId
        +decimal PenaltyAmount
        +List~CheckoutItem~ Items
        +IsOverdue(DateTime?) bool
        +OverdueDays(DateTime?) int
    }
    class CheckoutItem {
        +int CheckoutItemId
        +int CheckoutId
        +int EquipmentId
        +int Quantity
        +EquipmentCondition ConditionAtCheckout
    }
    class ReturnRecord {
        +int ReturnRecordId
        +int CheckoutId
        +DateTime ReturnedAt
        +EquipmentCondition ReturnedCondition
        +string IssueType
        +string MissingAccessories
        +string Notes
        +string PhotoPath
        +bool RequiresMaintenance
        +List~ReturnItemAssessment~ Items
    }
    class ReturnItemAssessment {
        +int EquipmentId
        +EquipmentCondition ConditionAtReturn
        +bool Missing
    }
    class ConditionReport {
        +int ConditionReportId
        +int EquipmentId
        +int? CheckoutId
        +EquipmentCondition Condition
        +string Notes
        +DateTime ReportedAt
    }
    class DamageReport {
        +int DamageReportId
        +int EquipmentId
        +int? CheckoutId
        +string Description
        +decimal? Charge
        +bool Resolved
        +string Status
        +string ResolutionNotes
        +int? ReviewedByUserId
        +DateTime ReportedAt
    }
    class ReminderRecord {
        +int ReminderRecordId
        +int CheckoutId
        +DateTime SentAt
        +string Note
        +int UserId
    }
    class MaintenanceRequest {
        +int MaintenanceRequestId
        +int EquipmentId
        +string IssueDescription
        +string AssignedTechnician
        +DateTime? ScheduledDate
        +DateTime? CompletedDate
        +decimal Cost
        +string Vendor
        +string WorkPerformed
        +MaintenanceStatus Status
        +EquipmentStatus? EquipmentStatusBeforeMaintenance
        +DateTime ReportedAt
    }
    class MaintenanceRecord {
        +int MaintenanceRecordId
        +int MaintenanceRequestId
        +int EquipmentId
        +DateTime CompletedDate
        +string Technician
        +string Vendor
        +decimal Cost
        +string WorkPerformed
    }
    class EquipmentHistory {
        +int EquipmentHistoryId
        +int EquipmentId
        +string ChangeType
        +string OldValue
        +string NewValue
        +string Reason
        +int UserId
        +DateTime ChangedAt
    }
    class Policy {
        +int PolicyId
        +int DefaultBorrowingLimit
        +int DefaultLoanDays
        +decimal PenaltyPerDay
        +int GraceDays
    }
    User <|-- Admin
    User <|-- Staff
    Equipment --> EquipmentCategory
    Equipment --> Location
    Borrower "1" --> "*" Reservation
    Borrower "1" --> "*" Checkout
    Checkout "1" --> "*" CheckoutItem
    ReturnRecord "1" --> "*" ReturnItemAssessment
    Checkout "1" --> "0..1" ReturnRecord
    MaintenanceRequest "1" --> "0..1" MaintenanceRecord
    Equipment "1" --> "*" EquipmentHistory
    Equipment "1" --> "*" MaintenanceRequest
```

## Services and repositories

```mermaid
classDiagram
    class RepositoryFactory {
        <<static>>
        +RunInTransaction(Action)
    }
    class IRepository~T~ {
        <<interface>>
        +GetAll() IList~T~
        +GetById(int) T
        +Add(T)
        +Update(T)
    }
    Forms --> Managers
    Managers --> RepositoryFactory
    RepositoryFactory --> IRepository~T~
    IRepository~T~ <|.. XmlRepository~T~
    Managers --> Session
    Managers --> EquipmentHistoryManager
```

Managers: UserManager, PolicyManager, BorrowerManager, EquipmentManager, EquipmentCategoryManager, LocationManager, MaintenanceManager, ReportManager, ReservationManager, CheckoutManager, ReturnManager (placeholder), EquipmentHistoryManager. `IPolicyRepository` has `Get()` and `Save(Policy)` instead of the generic methods.
