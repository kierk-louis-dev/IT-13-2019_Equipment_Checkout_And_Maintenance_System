# EquipTrack

EquipTrack is a Windows Forms desktop prototype for tracking shared equipment checkouts and maintenance.

## Recent UI updates

- Changed the project target to .NET Framework 4.8.
- Added demo sign-in accounts for Admin, Staff, and Borrower roles.
- Added role-based sidebar access and equipment action visibility.
- Connected navigation between the implemented Dashboard, Equipment, Checkout, Returns, and Maintenance forms.
- Added a Log out button that returns to the login screen.
- Updated the Borrower Dashboard to use the Staff Dashboard layout, with a Browse equipment action in place of New checkout.
- Fixed sidebar buttons so allowed pages can be opened.

## Demo accounts

Choose the matching role on the login screen:

| Role | Username | Password |
| --- | --- | --- |
| Admin / Equipment Manager | `admin` | `admin123` |
| Staff | `staff` | `staff123` |
| Borrower | `borrower` | `borrower123` |

These accounts are for demonstration only. Login is not connected to a database.

## Run the application

From the repository root, run:

```powershell
dotnet run --project .\EquipTrack\EquipTrack\EquipTrack.csproj
```

The project targets .NET Framework 4.8 and requires its developer/targeting pack to build.

## Current limitations

- Borrowers, Reservations, and Reports pages are not implemented yet, so their links are hidden.
- Dashboard counts and alerts are sample UI values, not live database data.
- There is no database, persistent user store, or real checkout/reservation history yet.
