# Merge Notes

## Contract
```text
Namespaces: EquipTrack.Models, EquipTrack.Services, EquipTrack.Repositories.
Model changes (one class per file in Models/, enums in Models/Enums.cs):
- User (abstract): UserId, Username, FullName, Role (UserRole: Admin, Staff only), IsActive, PasswordHash, PasswordSalt (both Base64 strings). Admin and Staff inherit it.
- Borrower is a plain class, NOT a User: BorrowerId, BorrowerCode, FullName, DepartmentOrClass, ContactNumber, BorrowingLimit, IsActive, IsEligible, SuspensionReason, SuspendedAt (DateTime?), SuspendedByUserId (int?). Reservation.BorrowerId and Checkout.BorrowerId refer to Borrower.BorrowerId.
- EquipmentCategory (EquipmentCategoryId, Name, Description, IsActive), Location (LocationId, Name, Description, IsActive).
- Equipment: keep the existing fields, add int CategoryId and int LocationId. Category and StorageLocation stay as display-name strings that the repository fills in.
- Reservation: existing fields plus int Quantity (default 1) and int? CheckoutId. ReservationStatus adds Fulfilled.
- Checkout: existing fields plus int? ReservationId and decimal PenaltyAmount. CheckoutItem unchanged.
- ReturnRecord: existing fields. ConditionReport: existing fields. DamageReport: existing fields plus string Status (Open, UnderReview, Resolved), string ResolutionNotes, int? ReviewedByUserId.
- ReminderRecord: ReminderRecordId, CheckoutId, SentAt, Note, UserId.
- MaintenanceRequest: existing fields plus string Vendor. MaintenanceRecord is a separate class: MaintenanceRecordId, MaintenanceRequestId, EquipmentId, CompletedDate, Technician, Vendor, Cost, WorkPerformed.
- EquipmentHistory: EquipmentHistoryId, EquipmentId, ChangeType, OldValue, NewValue, Reason, UserId, ChangedAt.
- Policy: PolicyId, DefaultBorrowingLimit, DefaultLoanDays, PenaltyPerDay, GraceDays.
Interfaces in Repositories/ (generic IRepository<T>: IList<T> GetAll(); T GetById(int id); void Add(T item) assigns the new Id; void Update(T item)). History, report, and record entities have no delete.
- IUserRepository (+ User FindByUsername(string)), IBorrowerRepository (+ Borrower FindByCode(string)), IEquipmentRepository (+ Equipment FindByAssetTag(string)), IEquipmentCategoryRepository, ILocationRepository, IReservationRepository, ICheckoutRepository (+ IList<Checkout> GetActive()), IReturnRepository, IConditionReportRepository, IDamageReportRepository, IReminderRepository, IMaintenanceRepository (requests), IMaintenanceRecordRepository, IEquipmentHistoryRepository (+ IList<EquipmentHistory> GetByEquipment(int equipmentId)), IPolicyRepository (Policy Get(); void Save(Policy p)).
- static class RepositoryFactory exposes one property per interface, plus void RunInTransaction(Action work). The default implementation is XML-backed (built from the existing InMemoryStore) and just runs the action and saves. The SQL implementation (built separately) replaces the instances in this ONE class and wraps work in a SqlTransaction.
Shared helpers (in EquipTrack.Services):
- static class Session: CurrentUserId, CurrentUserName, CurrentRole (UserRole). Set at login, cleared at logout.
- static class PasswordHasher: Hash(string password, out string salt) and Verify(string password, string hash, string salt). PBKDF2-SHA256, 100000 iterations, 16-byte salt, 32-byte hash, Base64.
- static class EquipmentHistoryManager: void Log(int equipmentId, string changeType, string oldValue, string newValue, string reason). Uses Session for the user.
- BorrowerManager.IsEligibleForCheckout(Borrower) and BorrowerManager.ActiveCheckoutCount(int borrowerId) are kept.
- DatabaseSeeder (created by the SQL teammate) will create the default admin and staff via PasswordHasher if the Users table is empty.
```

## How this build meets it (read before writing teammate code)
- Repositories return **copies**. A change is kept only after `Add` or `Update`. `GetById` and the `FindBy...` methods return `null` when nothing matches.
- `Add` assigns the new Id on the object passed in. `ICheckoutRepository.Add` also assigns `CheckoutId` and `CheckoutItemId` on the items.
- `Checkout.Items` and `ReturnRecord.Items` are saved and loaded with their parent.
- `User.Role` is set by the `Admin` / `Staff` constructors. Create the matching subclass from the stored role.
- `RunInTransaction` must undo everything if the action throws. Reads and writes inside it must use the same connection and transaction.

## Teammate A adds
- SQL script, `Sql*Repository` classes, `DatabaseSeeder`, `App.config`
- **The switch** in `Repositories/RepositoryFactory.cs`: one call inside the static constructor that assigns every repository property and `TransactionRunner`, for example `SqlSetup.Apply();`
- In `Program.cs`: call `DatabaseSeeder` before `Application.Run`, and remove the XML `StartupLoadError` check.

SQL notes:
- `Borrower.SuspensionReason` must be `NVARCHAR(MAX)`: it holds the whole suspend/reinstate log, newest first.
- `Policy.Get()` must never return null, so seed one policy row (limit 3, loan days 7, penalty 10, grace 0 match the XML defaults).
- `Equipment.Category` and `StorageLocation` must be filled by joining the lookup tables.
- `ReturnRecord.Items` needs its own table (see `Documentation/ERD.md`).
- XML demo data is not migrated to SQL.

## Teammate B replaces
- `ReservationForm.cs` / `.Designer.cs`, `CheckoutForm.cs` / `.Designer.cs`, `ReturnForm.cs` / `.Designer.cs`
- `Services/ReservationManager.cs`, `Services/CheckoutManager.cs`, `Services/ReturnManager.cs`

The current versions received only the edits needed for this restructure (repository calls, `BorrowerId`, no borrower role). `ReturnManager` is an empty placeholder; return logic is still in `CheckoutManager.RecordReturn`.

The replacement code should:
- Use `RepositoryFactory`; `InMemoryStore` is internal to the repository layer.
- Call `EquipmentHistoryManager.Log` for every status, condition or quantity change.
- Create `DamageReport` records (nothing creates them yet, apart from one demo row).
- Set `Reservation.Status = Fulfilled` and `Reservation.CheckoutId`, and `Checkout.ReservationId`.
- Use `Session.CurrentUserId` for `IssuedByUserId` (the current `CheckoutForm` hard-codes 1).
- Take loan days, penalty and grace days from `PolicyManager`.
- Check eligibility with `BorrowerManager.IsEligibleForCheckout`. Do not treat a non-empty `SuspensionReason` as suspended.
