# EquipTrack

EquipTrack is a Windows Forms desktop prototype for tracking shared equipment checkouts and maintenance.

## Recent UI updates

- Changed the project target to .NET Framework 4.8.
- Added demo sign-in accounts for Admin, Staff, and Borrower roles.
- Added role-based navigation and action visibility.
- Connected Dashboard, Equipment, Borrowers, Reservations, Checkout, Returns, and Maintenance workflows.
- Added equipment create/edit, stock adjustment, retirement, and history actions.
- Added reservation approval, decline, and borrower cancellation.
- Added return assessment and maintenance work-order creation/status updates.
- Added responsive resizing for the main application forms.
- Added local XML persistence for equipment, borrowers, reservations, checkouts, returns, and maintenance work orders.
- Added a Log out button that returns to the login screen.
- Updated the dashboard to show counts and active due items from saved application data.

## Demo accounts

Choose the matching role on the login screen:

| Role | Username | Password |
| --- | --- | --- |
| Admin / Equipment Manager | `admin` | `admin123` |
| Staff | `staff` | `staff123` |
| Borrower | `borrower` | `borrower123` |

These accounts are for demonstration only. Login is hard-coded and is not suitable for real accounts.

## Run the application

From the repository root, run:

```powershell
dotnet run --project .\EquipTrack\EquipTrack\EquipTrack.csproj
```

The project targets .NET Framework 4.8 and requires its developer/targeting pack to build. Application data is saved to `%LOCALAPPDATA%\EquipTrack\equipment-data.xml` on this computer.

## Current limitations

- Reports are not implemented yet, so the Reports link remains hidden.
- Saved XML data is local to one Windows account and is not a shared or multi-user database.
- Login accounts remain demo credentials; passwords are not stored securely or managed through the saved borrower records.
- Return photo attachments are saved as file paths, so the selected image must remain at that location to stay accessible.
