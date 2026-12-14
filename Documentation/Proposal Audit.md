# EquipTrack proposal audit

Reviewed 13 December 2026 against Project 8, Equipment Checkout and Maintenance System.

The Release build passed without warnings or errors. The revised schema has 19 tables. The isolated LocalDB run passed 130 assertions. See [test coverage and limitations](Testing%20Evidence.md). “Present” means implementation was found in source.

## Requirements

Code paths below are relative to EquipTrack/EquipTrack.

| Proposal area | Finding | Evidence |
| --- | --- | --- |
| Desktop platform | WinForms targets net10.0-windows by team choice. The proposal specifies .NET Framework. Instructor acceptance remains unverified. | EquipTrack.csproj |
| Classes and design | All named models and managers are present. Admin and Staff derive from abstract User. Borrower is a separate record. Role overrides and repository interfaces demonstrate polymorphism and abstraction. Public setters leave some validation to managers. | Models, Services, Repositories |
| Accounts | Admin and staff login, account administration, role controls and policies are present. Borrowers have profiles only. | LoginForm, UsersForm, UserManager, PolicyManager |
| Catalog | Asset details, photos, categories, locations, search, quantities, acquisition, transfers, adjustments, write-offs, retirement and history are present. Stock reductions respect future commitments. | EquipmentForm, EquipmentManager, EquipmentHistoryManager |
| Borrowers | Profiles, standing, checkout history, eligibility, limits and reasoned suspension or reinstatement are present. The limit counts active checkouts. | BorrowerForm, BorrowerManager, Models/Borrower.cs |
| Reservations | Category, location and date search, quantities, eligibility, duplicate and overlap checks, confirmation, decline, cancellation and waitlist logic are present. Staff and admins confirm directly and can resolve existing pending requests. | ReservationForm, ReservationManager |
| Checkout | Date, borrower and capacity checks, maintenance and retirement exclusions, issue condition, staff, accessories and slip are present. | CheckoutForm, CheckoutManager, CheckoutSlip |
| Returns | Active checkout lookup, condition assessment, accessories, notes, damage, loss, photos, review, charges, status changes and receipts are present. Individual units can stay on loan, return in different conditions or be recorded lost. Separate receipts preserve each visit. | ReturnForm partial classes, ReturnManager, DamageReviewForm |
| Overdue | Overdue days, configurable reminder dates and manual reminder logs, grace period and daily penalty logic are present. | OverdueForm, ReturnManager, Models/Policy.cs |
| Maintenance | Work orders, assignment, scheduling, status transitions, work, cost, availability checks and service history are present. | MaintenanceForm, MaintenanceManager, ServiceHistoryForm |
| Dashboard and reports | Alerts, eight report options, filters, date ranges, CSV and printing are present. Current inventory splits lots by unit status. | DashboardForm, ReportsForm, ReportManager |
| Database | SQL Server is enabled with XML fallback. Relational tables, keys, constraints and transaction handling exist. A full 3NF assessment requires checking functional dependencies. | App.config, Repositories/Sql, Services/WorkflowData.cs, Database/EquipTrack.sql |
| Documentation | Scope, rules, guide, class and use case diagrams, ERD and test cases exist. All 55 cases have recorded automated results. Physical printing and a full manual walkthrough were outside this run. | Documentation |
| Submission | SQL reconstruction script supplied with seed data. The test runner created a fresh database from the script. A private copy-only backup passed SQL Server verification. Teacher access, regular commits, contributions, originality and uploaded files cannot be established from this local copy. | Database/EquipTrack_Backup.sql, no local Git history |
