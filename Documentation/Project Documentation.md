# EquipTrack Project Documentation

## Project Overview
EquipTrack is a Windows desktop application for managing organizational equipment, borrowers, reservations, checkouts, returns, equipment condition and maintenance.

## Architecture
Forms call manager classes; managers read and write only through repository interfaces obtained from `RepositoryFactory`. The default storage is a local XML file. A SQL Server implementation is being built separately.

## User Roles
- **Admin / Equipment Manager:** everything Staff can do, plus equipment changes, categories, locations, staff accounts and policy.
- **Staff:** registers borrowers, processes reservations, checkouts and returns, manages maintenance and runs reports.

Borrowers are records managed by staff and do not sign in.

## Core Business Rules
1. Equipment cannot be checked out while reserved for another borrower, checked out, under maintenance, lost or retired.
2. A reservation's pickup date must be on or before its return date.
3. A borrower must be active and not suspended to check out.
4. A borrower cannot exceed their borrowing limit.
5. Damaged returns go to maintenance.
6. History is never deleted; records change status instead.

## Technology
C# 7.3, .NET 10 for Windows, Windows Forms, XML persistence (SQL Server planned).

## Testing
See `Testing Evidence.md`.
