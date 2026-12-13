# EquipTrack Use Cases

Borrowers are records, not system users. Staff act for them.

```mermaid
flowchart LR
    Admin[Admin / Equipment Manager]
    Staff[Staff]
    Login((Sign in / out))
    Dash((View dashboard alerts))
    Search((Search equipment and view history))
    Borrowers((Register and edit borrowers))
    Standing((Suspend / reinstate borrower))
    Reservation((Manage reservations))
    Checkout((Process checkout))
    Return((Process return))
    Maintenance((Manage maintenance))
    Reports((Run, export, print reports))
    Equipment((Acquire, edit, transfer, adjust, write off, retire))
    Lookups((Manage categories and locations))
    Users((Manage staff accounts))
    Policy((Edit borrowing policy))

    Staff --> Login & Dash & Search & Borrowers & Standing & Reservation & Checkout & Return & Maintenance & Reports
    Admin --> Login & Dash & Search & Borrowers & Standing & Reservation & Checkout & Return & Maintenance & Reports
    Admin --> Equipment & Lookups & Users & Policy
```

| Use case | Main rule |
| --- | --- |
| Sign in | Username, password and role must match an active account. |
| Suspend / reinstate | A reason is required; date and staff member are saved. |
| Equipment changes | Admin only. A reason is required and the change is logged. |
| Retire / write off all | Blocked for checked-out or reserved items and items with an open work order. |
| Maintenance | Reported, Scheduled, In Progress, Completed. Open orders can be cancelled. |
