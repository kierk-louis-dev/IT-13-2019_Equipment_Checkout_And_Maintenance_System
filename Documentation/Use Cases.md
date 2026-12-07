# EquipTrack Use Cases

```mermaid
flowchart LR
	Admin[Admin / Equipment Manager]
	Staff[Staff]
	Borrower[Borrower]
	Login((Sign in))
	Equipment((Manage equipment))
	Borrowers((Manage borrowers))
	Reservation((Manage reservations))
	Checkout((Process checkout))
	Return((Process return))
	Maintenance((Manage maintenance))
	Reports((View reports))
	Browse((Browse equipment))

	Admin --> Login
	Admin --> Equipment
	Admin --> Borrowers
	Admin --> Reservation
	Admin --> Checkout
	Admin --> Return
	Admin --> Maintenance
	Admin --> Reports
	Staff --> Login
	Staff --> Equipment
	Staff --> Borrowers
	Staff --> Reservation
	Staff --> Checkout
	Staff --> Return
	Staff --> Maintenance
	Borrower --> Login
	Borrower --> Browse
	Borrower --> Reservation
```
