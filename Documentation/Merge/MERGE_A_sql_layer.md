# Merge A: SQL Server database layer

**Merge these files into the main project.** Paths are relative to the repository root (the folder that holds
`EquipTrack.sln`, `Documentation/` and `EquipTrack/`).

This layer does not build on its own. It needs the models, repository interfaces, XML repositories,
`PasswordHasher` and other helpers from the main project's contract work.

## Check these first

1. **`RepositoryFactory` property names.** The contract did not name them. This file uses:
   `Users, Borrowers, Equipment, EquipmentCategories, Locations, Reservations, Checkouts, Returns, ConditionReports,
   DamageReports, Reminders, Maintenance, MaintenanceRecords, EquipmentHistory, Policy`.
   Compare with the main project's factory before replacing it, and rename on one side if they differ.
2. **XML repository classes must not be inside the old `RepositoryFactory.cs`.** Replacing the file would delete them.
   Move them to their own files first. The new factory finds them by interface, so their class names do not matter,
   but each needs a parameterless constructor.
3. **Screens must use `RepositoryFactory`.** In the project I received, forms and `Managers.cs` read `InMemoryStore`
   directly. Until the main project changes that, those screens will not use SQL Server.
4. **Remove the old `Models/DomainModels.cs`** if the main project has split it into one class per file.

## Files

| File | Action |
| --- | --- |
| `Database/EquipTrack.sql` | New: schema, indexes, constraints, seed data |
| `Database/EquipTrack_Backup.sql` | New: script copy of schema and seed data |
| `Database/README.md` | New: setup, connection string, .bak backup |
| `Documentation/ERD.md` | Replaces the old file |
| `EquipTrack/EquipTrack/App.config` | New (if one exists, merge the two settings) |
| `EquipTrack/EquipTrack/EquipTrack.csproj` | Changed: adds two NuGet packages. If yours has other changes, copy just the `PackageReference` block |
| `EquipTrack/EquipTrack/Program.cs` | Changed: error handler, database initialization, seeder. If yours has other changes, merge `PrepareData` and the handler |
| `EquipTrack/EquipTrack/Services/DatabaseSeeder.cs` | New |
| `EquipTrack/EquipTrack/Repositories/RepositoryFactory.cs` | Replaces the main project's file |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlConnectionFactory.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlDb.cs` | New: commands and shared transaction |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlReaderExtensions.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlRepository.cs` | New: base class |
| `EquipTrack/EquipTrack/Repositories/Sql/DataAccessException.cs` | New: friendly error messages |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlBorrowerRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlCheckoutRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlConditionReportRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlDamageReportRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlEquipmentCategoryRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlEquipmentHistoryRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlEquipmentRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlLocationRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlMaintenanceRecordRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlMaintenanceRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlPolicyRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlReminderRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlReservationRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlReturnRepository.cs` | New |
| `EquipTrack/EquipTrack/Repositories/Sql/SqlUserRepository.cs` | New |

## Behaviour to know about

- Set `Equipment.CategoryId` and `Equipment.LocationId` when saving. The name strings are used only when an id is 0,
  so changing only the name of an existing item has no effect.
- `IEquipmentHistoryRepository.Update` throws: history is append-only.
- Updating a checkout or return adds and updates its lines. It never deletes them.
- `DamageReport.Status` wins over `Resolved`. Only `Status` is stored.
- `MaintenanceRecord.EquipmentId` is read from its maintenance request.
- `IPolicyRepository` is assumed not to inherit `IRepository<Policy>`.
- The default policy is: limit 3, loan 7 days, penalty 10.00 per day, grace 1 day. Change it to suit your rules.
- Existing XML data is not migrated into SQL Server.
- Transactions use SQL Server's default isolation level, so two computers checking availability at the same moment
  could both succeed. This matters only if several computers share the database.

## What was and was not checked

Checked:
- The SQL repositories, factory and seeder compiled as C# 7.3 with no warnings, against the real
  `Microsoft.Data.SqlClient` library and **stand-in** models and interfaces written from the contract.
- Both SQL scripts and the SQL statements in the repositories parse with Microsoft's T-SQL parser,
  and their table and column names match the schema.
- The fallback to XML and the seeder ran with a stand-in XML user repository.

Not checked:
- **No SQL was executed.** No SQL Server was available, so the scripts and SQL repositories are untested.
- `Program.cs` and the WinForms project were not built (no Windows desktop SDK).
- Nothing was built against your main project's actual contract files.
- The NuGet restore was not run. The package versions are `Microsoft.Data.SqlClient` 6.1.1 and
  `System.Configuration.ConfigurationManager` 10.0.0.

After merging: run `Database/EquipTrack.sql`, build, sign in as `admin`, then add a checkout and a return and
confirm the rows appear in the database.
