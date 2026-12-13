# Merge B: Reservation, Checkout, Return

**Merge this into the main project.** It will not build on its own: it needs the contract code
(models, repositories, `Session`, `EquipmentHistoryManager`, `BorrowerManager`).

Copy the `EquipTrack/` folder over the repository root and overwrite when asked.

## Required manual step

The old managers are not separate files. They live in `EquipTrack/EquipTrack/Services/Managers.cs`.
**Delete the `ReservationManager` and `CheckoutManager` classes from that file** (if the main project
still has them), or the build fails with duplicate type errors.

## Files (all paths under `EquipTrack/EquipTrack/`)

| File | Replaces |
| --- | --- |
| `ReservationForm.cs`, `.Designer.cs`, `.resx` | Same files |
| `CheckoutForm.cs`, `.Designer.cs`, `.resx` | Same files |
| `ReturnForm.cs`, `.Designer.cs`, `.resx` | Same files |
| `Services/ReservationManager.cs` | `ReservationManager` class in `Managers.cs` |
| `Services/CheckoutManager.cs` | `CheckoutManager` class in `Managers.cs` |
| `Services/ReturnManager.cs` | New. Takes over `CheckoutManager.RecordReturn` |
| `Services/CheckoutSlip.cs` | New. Printable slip |
| `Services/WorkflowData.cs` | New. All `RepositoryFactory` access |
| `DamageReviewForm.cs`, `.Designer.cs`, `.resx` | New. Opened from Returns |
| `OverdueForm.cs`, `.Designer.cs`, `.resx` | New. Opened from Returns |

No `.csproj` change is needed.

## Check these against the main project

1. **Factory property names.** The contract does not name them. This code assumes `Users`, `Borrowers`,
   `Equipment`, `EquipmentCategories`, `Locations`, `Reservations`, `Checkouts`, `Returns`,
   `ConditionReports`, `DamageReports`, `Reminders`, `Maintenance`, `Policies`.
   Fix any mismatch in `WorkflowData.cs` only.
2. `Session.CurrentUserId` is an `int`, and 0 means signed out. Login must set it, or checkout,
   return, reminders, and review are refused.
3. `BorrowerManager` methods are instance methods.
4. `Add` assigns the new ID. `Checkouts` must save and load `Checkout.Items` (including `Quantity`),
   and `Returns` should save `ReturnRecord.Items`.
5. The XML backend's `RunInTransaction` has no rollback. A save that fails partway can leave
   changes in memory until restart.

## Behaviour choices made where the request left room

- **Status before maintenance:** this is the status the item would have without the loan being closed
  (normally `Available`). It deliberately does not record `CheckedOut`, because completing maintenance
  would then restore a returned item to `CheckedOut`. If open maintenance already exists, no second
  request is created.
- **Accessories:** the model has no field for them, so the list issued at checkout is stored in the notes
  of a `ConditionReport` (prefix `Accessories issued: `). Do not edit those notes.
- **Stocked items (Quantity > 1):** they stay `Available` until all units are out. Losing some units
  lowers `Quantity`. Damage sends the whole record to maintenance, since status is per record.
- **Partial returns** are not supported. A return closes the whole checkout.
- **Overdue:** overdue days are the days late minus `GraceDays`. The penalty is per checkout, not per item.
- **Borrowing limit:** whatever `BorrowerManager` enforces. Today that counts checkouts, not items.
- **Maintenance** with no end date blocks an item from its start onward.
- **Promote** moves a waitlisted request to `Pending`, oldest first. Staff then approve it.
- **Due date** defaults to `DefaultLoanDays`, or to the reserved return date for a reservation.

## What was and was not tested

- Compiled with C# 7.3 against **Mono's** WinForms libraries, using **stand-in stubs** for the contract code.
- 40 logic checks passed against in-memory stub repositories.
- The screens were opened and partly driven under Mono on Linux.
- **Not** built or run with .NET 10 on Windows, and not run against the real main project,
  XML, or SQL code.
- The printed slip was **not rendered** (no printer in the test machine).
- Button clicks that show message boxes or file dialogs were not exercised.

## Test on Windows after merging

- Reservation, approval, checkout from it, slip preview, return with damage and a missing accessory,
  review, overdue reminder.
- Resize and maximize each screen while the grids have data. `FormNavigation`'s resize code looks up
  every child control in a dictionary filled at startup, so controls that grids add later (scrollbars,
  cell editors) might throw. This was not reproduced. If it happens, use `TryGetValue` in `ScaleChildren`.
