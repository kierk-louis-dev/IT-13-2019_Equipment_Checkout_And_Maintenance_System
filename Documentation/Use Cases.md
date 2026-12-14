# EquipTrack use cases

The administrator inherits staff operations. Staff manage borrower profiles and requests.

```plantuml
@startuml
left to right direction
actor Staff
actor "Admin / Equipment Manager" as Admin
Admin --|> Staff
rectangle EquipTrack {
    (Sign in and out) as Login
    (View dashboard and alerts) as Dashboard
    (Search catalog and view history) as Catalog
    (Manage borrower profiles and standing) as Profiles
    (Check availability) as Availability
    (Manage reservations and waitlist) as Review
    (Issue equipment and slip) as Issue
    (Record return and assess condition) as Receive
    (Review damage and overdue loans) as Problems
    (Manage work orders and service history) as Maintenance
    (View, print and export reports) as Reports
    (Manage staff and policies) as Accounts
    (Manage assets, categories, locations and stock) as Inventory
}
Staff -- Login
Staff -- Dashboard
Staff -- Catalog
Staff -- Profiles
Staff -- Review
Staff -- Issue
Staff -- Receive
Staff -- Problems
Staff -- Maintenance
Staff -- Reports
Admin -- Accounts
Admin -- Inventory
Review ..> Availability : <<include>>
Issue ..> Availability : <<include>>
@enduml
```
| Use case | Main rule |
| --- | --- |
| Sign in | An active account and valid credentials are required. The account determines access. |
| Suspend / reinstate | A reason is required; date and staff member are saved. |
| Equipment changes | Staff and Admin can edit descriptions and photos, transfer groups with a reason, report unit damage and assess returns. Admin manages purchases, corrections, write-offs, retirement, categories and locations. Equipment history records changes. |
| Retire / write off all | Blocked for checked-out or reserved items and items with an open work order. |
| Maintenance | Reported, Scheduled, In Progress, Completed. Open orders can be cancelled. |
