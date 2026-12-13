# EquipTrack database

Requires SQL Server 2016 or later (Express, Developer, or LocalDB).

## 1. Create the database

The scripts create a database named `EquipTrack` if it does not exist, then add any missing tables and seed data.
They never drop or delete anything. They also do not alter a table that already exists with a different shape.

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
