# EquipTrack Class Diagram

```mermaid
classDiagram
	class User {
		+int UserId
		+string Username
		+string FullName
		+string Role
		+bool IsActive
		+CanManageEquipment() bool
	}
	class Admin
	class Staff
	class Borrower {
		+string BorrowerId
		+string DepartmentOrClass
		+string ContactNumber
		+int BorrowingLimit
		+bool IsEligible
	}
	User <|-- Admin
	User <|-- Staff
	User <|-- Borrower

	class Equipment {
		+int EquipmentId
		+string AssetTag
		+string Name
		+string Category
		+string Location
		+EquipmentStatus Status
		+EquipmentCondition Condition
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
		+Overlaps() bool
	}
	class Checkout {
		+int CheckoutId
		+int EquipmentId
		+int BorrowerId
		+DateTime CheckoutDate
		+DateTime DueDate
		+bool IsOverdue()
	}
	class MaintenanceRequest {
		+int MaintenanceRequestId
		+int EquipmentId
		+string IssueDescription
		+MaintenanceStatus Status
		+decimal Cost
	}
	Equipment "1" --> "many" Reservation
	Equipment "1" --> "many" Checkout
	Equipment "1" --> "many" MaintenanceRequest
	Borrower "1" --> "many" Reservation
	Borrower "1" --> "many" Checkout
```
