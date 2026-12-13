# Merge summary

Combined three deliverables into one tree:

| Source | Contents |
| --- | --- |
| `EquipTrack_reworked.zip` | Base: contract restructure (models, repository interfaces, XML repositories, `Session`, `PasswordHasher`, history, policy) |
| `EquipTrack_SqlLayer.zip` (Merge A) | SQL Server scripts, `Sql*Repository` classes, `DatabaseSeeder`, `App.config`, new `RepositoryFactory`, `Program.cs`, ERD |
| `EquipTrack_MergeB.zip` (Merge B) | Reservation, checkout and return forms/managers, `DamageReviewForm`, `OverdueForm`, `CheckoutSlip`, `WorkflowData` |

The original hand-off notes are kept alongside this file.

## Files taken from each side

- **From A, replacing base:** `Repositories/RepositoryFactory.cs`, `Program.cs`, `EquipTrack.csproj` (adds the two NuGet packages), `Documentation/ERD.md`.
- **From B, replacing base:** `ReservationForm`, `CheckoutForm`, `ReturnForm` (`.cs`, `.Designer.cs`, `.resx`), `Services/ReservationManager.cs`, `CheckoutManager.cs`, `ReturnManager.cs`.
- **New from A:** everything under `Database/` and `Repositories/Sql/`, `Services/DatabaseSeeder.cs`, `App.config`.
- **New from B:** `DamageReviewForm`, `OverdueForm`, `Services/CheckoutSlip.cs`, `Services/WorkflowData.cs`.
- No duplicate-type cleanup was needed: the base already had one class per file and no `Managers.cs` or `DomainModels.cs`, and the XML repositories already live in `Repositories/Xml/`, outside the factory file.

## Changes made to reconcile the three

1. **`Services/WorkflowData.cs` (B):** `Policies` now reads `RepositoryFactory.Policy`. The factory in the base and in A names the property `Policy`.
2. **`Repositories/RepositoryFactory.cs` (A):** the XML path of `RunInTransaction` called `InMemoryStore.Save()`, which is private, so it did not compile. It now calls `InMemoryStore.RunInTransaction(work)`, which also restores the data snapshot if the work throws. A's version would have lost that rollback.
3. **`Database/EquipTrack.sql` and `EquipTrack_Backup.sql` (A):** the seeded policy had `GraceDays = 1`. Changed to `0` to match the XML default and the contract. Edit the seed row if you want a different grace period.

## Verification

- All 115 C# files compile together with Mono `mcs` (C# 7.x, 0 errors, 0 warnings). The build used three throwaway substitutions that are **not** in this tree: `System.Data.SqlClient` for `Microsoft.Data.SqlClient`, removal of the C# 7.3 `System.Enum` constraint, and an older PBKDF2 call.
- A 39-check smoke test passed on the XML backend: factory fallback and reflection lookup of all 15 repositories, transaction rollback, reservation, approval, checkout from reservation, damaged return, maintenance request, damage review, overdue penalty and reminder.

## Not verified

- **No SQL ran.** The SQL scripts and `Sql*Repository` classes were not executed against a SQL Server in either the original work or this merge.
- Not built with the .NET 10 SDK or NuGet, and the WinForms screens were not opened. Test on Windows: resizing and maximizing each screen with data in the grids (see `MERGE_B_workflows.md`), the printed slip, and the SQL path end to end (run the script, sign in as `admin`, add a checkout and a return, confirm rows in the database).
- `Documentation/` files other than `ERD.md` (Use Cases, User Guide, Class Diagram, Testing Evidence) were not updated for the new workflows.
