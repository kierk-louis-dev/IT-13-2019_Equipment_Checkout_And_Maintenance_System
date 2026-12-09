# EquipTrack Project Documentation

## Project Overview
EquipTrack is a Windows desktop application for managing organizational equipment, borrowers, reservations, checkouts, returns, equipment condition, and maintenance.

## Current Scope
The current implementation provides a WinForms UI prototype with role-based demo login, dashboard navigation, equipment, checkout, return, maintenance, borrower, and reservation screens. Domain models and service classes provide the application foundation for future database integration.

## User Roles
- **Admin / Equipment Manager:** manages equipment, categories, locations, users, policies, and reports.
- **Staff:** registers borrowers, processes reservations, checks equipment out, records returns, and reports problems.
- **Borrower:** browses equipment and submits reservation requests.

## Core Business Rules
1. Equipment cannot be checked out while reserved for another borrower, checked out, under maintenance, lost, or retired.
2. A reservation must have a pickup date before or equal to its return date.
3. A borrower must be active and eligible before checkout is approved.
4. A borrower cannot exceed the configured borrowing limit.
5. Returned equipment is marked Available when its condition is acceptable; damaged equipment is marked Under Maintenance.
6. Retired equipment is preserved for history and cannot be reserved or checked out.
7. Status and condition changes should be recorded for audit and reporting.

## Technology
- C#
- .NET 10 for Windows
- Windows Forms
- SQL Server planned for persistence
- Git/GitHub for version control

## Validation and Testing Evidence
The forms validate required fields, dates, numeric values, and selection fields. The project should be tested using valid submissions, missing values, invalid dates, invalid quantities, role restrictions, and conflicting reservations.

## Future Work
Database persistence, database-backed authentication, complete checkout/return workflows, maintenance work orders, reporting, and export functionality remain future implementation phases.
