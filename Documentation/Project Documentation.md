# EquipTrack Project Documentation

## Project Overview
EquipTrack is a Windows desktop application for managing organizational equipment, borrowers, reservations, checkouts, returns, equipment condition and maintenance.

## Architecture
Forms call manager classes; managers read and write only through repository interfaces obtained from `RepositoryFactory`. SQL Server is the default. If the configured database is unavailable, a startup warning identifies the separate XML store. Changes do not synchronize between stores.

## User Roles
- **Admin / Equipment Manager:** everything Staff can do, plus equipment changes, categories, locations, staff accounts and policy.
- **Staff:** registers borrowers, processes reservations, checkouts and returns, manages maintenance and runs reports.

Only Admin and Staff sign in. Borrowers are profiles managed by staff.

## Core Business Rules
1. Equipment cannot be checked out while reserved for another borrower, checked out, under maintenance, lost or retired.
2. A reservation's pickup date must be on or before its return date.
3. A borrower must be active and not suspended to check out.
4. A borrower cannot exceed their borrowing limit.
5. Damaged returns go to maintenance.
6. Normal operations preserve history. Demo reset commands erase records and are intended only for disposable databases.
7. Pending and confirmed reservations consume units on inclusive dates. Waitlisted requests consume none. Whole-asset maintenance blocks inventory from its scheduled start or when work begins. Repair orders for damaged units block the affected quantity immediately. The borrowing limit counts transactions.
8. Unit utilization is the sum of issued quantities times inclusive loan days within the period, divided by current quantity times period days, capped at 100%. Historical changes to lot size can affect this estimate.

9. Partial returns preserve the original issue. Each receipt records numbered assessments. A checkout closes and incurs any penalty when staff account for its final unit.
10. Overdue counts use calendar days. Grace days apply only to charges. The reminder interval runs from the last logged contact.

## Technology
C# 7.3, .NET 10 for Windows, Windows Forms, SQL Server LocalDB and optional XML fallback. Build on Windows with the .NET 10 SDK. The team is retaining .NET 10 pending instructor acceptance of the platform difference.

## Testing
See `Testing Evidence.md`.
