# EquipTrack Entity Relationship Diagram

```mermaid
erDiagram
	USERS ||--o| BORROWERS : may_have
	BORROWERS ||--o{ RESERVATIONS : submits
	BORROWERS ||--o{ CHECKOUTS : receives
	EQUIPMENT ||--o{ RESERVATIONS : is_requested_in
	EQUIPMENT ||--o{ CHECKOUTS : is_issued_in
	EQUIPMENT ||--o{ MAINTENANCE_REQUESTS : has

	USERS {
		int UserId PK
		string Username
		string FullName
		string Role
		boolean IsActive
	}
	BORROWERS {
		int BorrowerId PK
		int UserId FK
		string DepartmentOrClass
		string ContactNumber
		int BorrowingLimit
		boolean IsEligible
	}
	EQUIPMENT {
		int EquipmentId PK
		string AssetTag UK
		string Name
		string Category
		string Location
		string Status
		string Condition
	}
	RESERVATIONS {
		int ReservationId PK
		int EquipmentId FK
		int BorrowerId FK
		date PickupDate
		date ReturnDate
		string Status
	}
	CHECKOUTS {
		int CheckoutId PK
		int EquipmentId FK
		int BorrowerId FK
		date CheckoutDate
		date DueDate
		date ActualReturnDate
	}
	MAINTENANCE_REQUESTS {
		int MaintenanceRequestId PK
		int EquipmentId FK
		string IssueDescription
		string Status
		decimal Cost
	}
```
