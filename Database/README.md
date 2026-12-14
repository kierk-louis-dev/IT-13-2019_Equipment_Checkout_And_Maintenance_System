# EquipTrack database

Requires SQL Server 2016 or later (Express, Developer, or LocalDB).

## Acquisition records

Existing databases can run the additive migration below once after the earlier workflow updates. Both full setup scripts already include it. The app uses OPENJSON for bulk serial entry and needs database compatibility level 130 or higher.

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database\Acquisitions.sql
```

Each existing asset tag starts with an opening balance. Unknown dates and zero legacy prices are left blank in this balance. Legacy serials are assigned to a unit only when the record has one unit. Re-running the migration preserves recorded batches.

## Stock totals

After Acquisitions.sql, run `sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database\UnitStock.sql` for existing installations. The migration stops if the original quantities disagree with recorded units. Reconcile discrepancies before rerunning. The stock trigger counts active units after unit changes. Keep excluded units for audit history.

## Individual unit tracking

Run `sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database\UnitTracking.sql` after UnitStock.sql on an existing installation. Both setup scripts include this migration. CheckoutUnit maps each loan position to a physical unit. ReturnedUnit joins those assignments to return inspections, including partial returns. MaintenanceUnit records which units each order covers. Existing ambiguous loans are left unassigned and further issues for that asset are blocked until reconciled. Historical activity with no reliable ID cannot be attributed to a unit.

## Borrower standing and checkout workflows

For an existing installation, close the app and back up the database and run these commands from the project root. The full setup scripts already include both updates. WorkflowUpgrade.sql preserves old assessments as unit zero, allows several receipts per checkout, and adds repair quantities and the reminder interval.

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database\BorrowerStanding.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database\WorkflowUpgrade.sql
```

Run `Database\Backup-Local.ps1` from PowerShell to make a copy-only database backup with checksums and verify it using RESTORE VERIFYONLY. The file stays in %LOCALAPPDATA%\EquipTrack\Backups. Keep these files private. They include personal records and credential hashes. Copy photo files separately because the database stores paths. For a clean submission use the seed script EquipTrack_Backup.sql.

## Departments / classes

Departments are now stored in a `Department` table and managed in the app under **Categories → Department / Class**. For an existing installation, close EquipTrack and run `sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database\Departments.sql`. It creates the table, removes the old fixed-list constraint on `Borrowers.DepartmentOrClass`, and seeds the standard departments plus any department a borrower already uses. Both full setup scripts include it, so they are also safe to re-run.

## Updating return receipts

Close EquipTrack before upgrading an existing database. Run `sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database\ReturnReceipts.sql` from the project root or open that file in SQL Server Management Studio. Both full setup scripts already include the update.

The migration adds two nullable fields to `ReturnRecord`. The foreign key `ReceivedByUserId` identifies the signed-in receiver. `ReceiptText` preserves the original return details for reprints. Older rows remain unchanged. Photos still use the existing local file path, so retain the photo files when moving the database.

## 1. Create the database

The scripts create a database named `EquipTrack` if it does not exist, then add any missing tables and seed data.
For an existing installation, close older copies of EquipTrack and run `ConfirmReservations.sql` before using the updated app. It updates the status constraint and default, converts Approved to Confirmed and preserves pending requests for review. Both full setup scripts include this migration.

**LocalDB (matches the default connection string)**, from the repository root:

```powershell
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i Database\EquipTrack.sql
```

**SSMS or Visual Studio:** connect to your server, open `Database\EquipTrack.sql`, and execute it.

## 2. Set the connection string

Edit `EquipTrack/EquipTrack/App.config`, then rebuild:

```xml
<add name="EquipTrackDb"
     connectionString="Server=(localdb)\MSSQLLocalDB;Database=EquipTrack;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=15"
     providerName="Microsoft.Data.SqlClient" />
```

| Server | `Server=` value |
| --- | --- |
| LocalDB | `(localdb)\MSSQLLocalDB` |
| SQL Express | `.\SQLEXPRESS` |
| Another computer | `SERVERNAME\INSTANCE` |

For a SQL login, replace `Integrated Security=True` with `User ID=...;Password=...`. Do not commit real passwords.
`TrustServerCertificate=True` skips certificate validation, which suits a local machine only.

In an already built copy, the same settings are in `EquipTrack.dll.config` next to the program.

## 3. Choose SQL or XML

`UseSqlDatabase` in `App.config` controls it. `true` uses SQL Server and falls back to the local XML file,
with a warning, if the server or tables cannot be reached at startup. `false` always uses XML.

Data is not copied between XML and SQL. Records entered while in fallback mode do not appear in the database.

## 4. Default accounts

On first start, if there are no users, the application creates `admin` / `admin123` and `staff` / `staff123`.
These passwords are public knowledge, so change them before real use.

## 5. Create the .bak backup

Run this in SSMS or `sqlcmd`. The path is on the **database server**, the folder must exist, and the SQL Server
service account must be able to write to it.

```sql
BACKUP DATABASE EquipTrack
TO DISK = N'C:\Backups\EquipTrack.bak'
WITH INIT, CHECKSUM, NAME = N'EquipTrack full backup';
```

`WITH INIT` overwrites earlier backups in that file. Use a dated file name to keep them.

Check the file:

```sql
RESTORE VERIFYONLY FROM DISK = N'C:\Backups\EquipTrack.bak' WITH CHECKSUM;
```

`EquipTrack_Backup.sql` is a script copy of the schema and seed data only. It does not contain your records.
