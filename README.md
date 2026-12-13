# EquipTrack

A Windows Forms application for tracking shared equipment, borrowers, reservations, checkouts, returns and maintenance.

## Existing installations

Before starting the updated application, run Database/BorrowerStanding.sql and Database/WorkflowUpgrade.sql on EquipTrack. Both updates are included in the full setup scripts. See [database instructions](Database/README.md).

Run `dotnet run --project Tests/Checks.csproj` on Windows with SQL Server LocalDB to test a fresh, isolated database. See [testing evidence](Documentation/Testing%20Evidence.md).

## Features

- Staff sign-in with hashed passwords (PBKDF2-SHA256); Admin and Staff roles.
- Borrower registration, checkout history, standing panel, suspend and reinstate.
- Equipment catalog with categories and locations; acquisition, transfer, stock adjustment, write-off and retirement, each with a reason and a history entry.
- Reservations with approval and waitlist, checkout (from a reservation or walk-up, with accessories and a printable slip), and partial returns with per-unit condition, damage review, overdue reminders and late penalties from the policy settings.
- Storage in SQL Server, with automatic fallback to a local XML file.
- Maintenance work orders with vendor, cost, work performed, completion records and per-asset service history.
- Eight reports with date, category, location and status filters, CSV export and printing.
- Dashboard alerts for overdue items, pending requests and scheduled maintenance.

## Demo logins

Enter the username and password. The account determines the role. Borrowers are managed by staff and cannot sign in.

| Role | Username | Password |
| --- | --- | --- |
| Admin / Equipment Manager | `admin` | `admin123` |
| Staff | `staff` | `staff123` |

These are default accounts created on first run. Reset the staff password under **Users**. Do not use the defaults with real data.

## Run

Requires Windows and the .NET 10 SDK. From the repository root:

```powershell
dotnet run --project .\EquipTrack\EquipTrack\EquipTrack.csproj
```

### Demo data

Close EquipTrack first. From the repository root:

| Task | Command | Or double-click |
| --- | --- | --- |
| Load or re-load the samples | `dotnet run --project .\EquipTrack\EquipTrack\EquipTrack.csproj -- --reseed` | `demo-reseed.cmd` |
| Remove all data | `dotnet run --project .\EquipTrack\EquipTrack\EquipTrack.csproj -- --clear` | `demo-clear.cmd` |

Both ask for confirmation and name the storage (SQL Server or XML) they will change. **Both delete every record, including accounts you added.** `--reseed` replaces the data, so running it twice does not create duplicates.

`--clear` leaves only the `admin` and `staff` accounts (default passwords) and the default policy. Photo files in `%LOCALAPPDATA%\EquipTrack\Photos` are not deleted. Running `Database\EquipTrack.sql` again after a clear adds its own small starter set back.

Sample dates are relative to the day you seed, so re-seed on the day of the demo.

The samples include:

- Accounts: `admin` / `admin123`, `staff` / `staff123`, `assistant` / `assist123`, and `intern` (disabled).
- Equipment in every status and condition, including items with several units, plus active and inactive categories and locations.
- Borrowers who are eligible, suspended and inactive.
- Reservations in every status; one is ready for pickup today.
- Checkouts that are active, overdue (with and without a reminder) and returned (on time, late with a penalty, damaged, missing an accessory, lost).
- Damage reports that are open, under review and resolved.
- Work orders in every status, completed repair records and equipment history.

### Storage

`EquipTrack/EquipTrack/App.config` controls where data lives:

- `UseSqlDatabase` = `true` (default): use SQL Server. Run `Database\EquipTrack.sql` first and check the connection string; see `Database\README.md`. If the database cannot be reached, the app shows a warning and uses the XML file instead, so changes made in that session do not reach SQL Server.
- `UseSqlDatabase` = `false`: always use the XML file at `%LOCALAPPDATA%\EquipTrack\equipment-data.xml`.

XML data is not migrated into SQL Server.

## Project layout

- `Models/` one class per file, enums in `Enums.cs`
- `Repositories/` interfaces, `RepositoryFactory` (chooses SQL or XML), the XML implementation in `Xml/` and the SQL implementation in `Sql/`
- `Database/` SQL Server script, script backup and setup guide
- `Services/` managers, `Session`, `PasswordHasher`
- Project folder root: one form and designer per screen

## Current limitations

- XML storage is for one computer and one user at a time.
- Partial returns are not supported: a return closes the whole checkout.
- SQL Server transactions use the default isolation level, so two computers checking availability at the same moment could both succeed.
- The Users screen manages staff accounts only; there is no screen to change the admin password.
- Status applies to a whole equipment record, not to individual units of its quantity.
- Return photos are stored as file paths, so the file must stay where it is.
