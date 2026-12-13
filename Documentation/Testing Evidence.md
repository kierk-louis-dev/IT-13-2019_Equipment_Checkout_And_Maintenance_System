# Testing Evidence

Windows, .NET 10, SQL Server LocalDB, 13 December 2026. Run `dotnet run --project Tests/Checks.csproj -c Release` from the repository root. The runner creates a unique test database using the submission SQL script, exercises the services and WinForms controls, then drops only its test database. See [the 130 successful assertions](Checks.txt). Assertions include repeated grid rows. They are not 130 independent scenarios.

Pass covers the behavior described in the result column. The suite instantiates forms without simulating mouse clicks. No physical printout was produced. T17 uses the demo fixture in the isolated database. Do not reset a live database for testing.

## Login and users

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T01 | Sign in as admin / admin123 with the Admin role | Dashboard opens; Users, Categories, Locations shown | Admin authenticated and all three navigation entries were present | Pass |
| T02 | Sign in as staff / staff123 with the Staff role | Admin entries and equipment change buttons hidden | Staff authenticated. Admin navigation and eight equipment controls were hidden | Pass |
| T03 | Correct password, wrong role | Rejected | Explicit role overload rejected mismatched role. Login form derives the role automatically | Pass |
| T04 | Add staff with a duplicate username | Rejected | Duplicate staff username rejected | Pass |
| T05 | Add staff with a 3-character password | Rejected | Three-character password rejected | Pass |
| T06 | Deactivate staff, then sign in as them | Rejected | Disabled account could no longer authenticate | Pass |
| T07 | Reset a password, then sign in | Only the new password works | Previous password failed and replacement succeeded | Pass |
| T08 | Save policy with a new default limit | New borrower form uses it | Saved limit of four appeared on a new borrower form | Pass |
| T09 | Log out | Login screen returns with empty fields | Session cleared and login window reopened with both fields empty | Pass |

## Borrowers

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T10 | Register with all required fields | Appears in list | Saved profile was found by borrower code | Pass |
| T11 | Leave name empty | Validation message | Blank name rejected | Pass |
| T12 | Reuse a borrower ID | Rejected | Existing borrower code rejected | Pass |
| T13 | Suspend with no reason | Rejected | Blank suspension reason rejected | Pass |
| T14 | Suspend with a reason | Standing shows Suspended, date and log entry | Eligibility disabled and timestamp saved. Reason retained after reinstatement | Pass |
| T15 | Check out to a suspended borrower | Refused | Checkout attempt refused while suspended | Pass |
| T16 | Reinstate with a reason | Eligible; both log entries remain | Reinstatement succeeded and both reasons remained in the log | Pass |
| T17 | Select BRW-1003 on fresh data | History and unresolved damage shown | Demo borrower BRW-1003 had loan history and unresolved damage | Pass |

## Categories and locations

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T18 | Add a category | Available in equipment editor and filters | New category appeared in selectable categories | Pass |
| T19 | Add a duplicate name | Rejected | Duplicate category rejected | Pass |
| T20 | Rename a location | Equipment list shows new name | Joined equipment record showed the renamed location | Pass |
| T21 | Deactivate a category | Not offered for new items; existing items keep it | Category disappeared from selectable list and remained on the asset | Pass |

## Equipment

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T22 | Add equipment without a reason | Rejected | Acquisition without reason refused | Pass |
| T23 | Add equipment with a duplicate asset tag | Rejected | Duplicate tag refused | Pass |
| T24 | Transfer with a reason | Location changes; history row | New location persisted with transfer history | Pass |
| T25 | Stock adjustment below 1 | Rejected | Reduction to zero refused | Pass |
| T26 | Write off some units | Quantity drops; history row | Seven units reduced to five | Pass |
| T27 | Write off all units | Status Retired; record remains | All five written off and asset retained as retired | Pass |
| T28 | Retire a checked-out item | Blocked | Retirement blocked while two units were out | Pass |
| T29 | Retire without a reason | Rejected | Retirement without a reason refused | Pass |
| T30 | Change condition with a reason | History shows old and new | History recorded different old and new condition values | Pass |
| T31 | Search and filter | Only matching rows | Filtered catalog returned five matching available units | Pass |

## Reservations, checkout, returns

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T32 | Confirm a valid reservation as Admin and Staff | Saved immediately as Confirmed | Staff confirmed all five units and the admin future booking also succeeded | Pass |
| T33 | Return date before pickup date | Rejected | Invalid date order refused | Pass |
| T34 | Waitlist a conflicting reservation, cancel the original, then confirm the waiting borrower | Waiting borrower can proceed to checkout | Waiting borrower promoted after cancellation. Earlier manual checkout evidence retained below | Pass |
| T35 | Check out an available item | Status CheckedOut | Full issue showed five checked-out units | Pass |
| T36 | Check out beyond the borrowing limit | Refused | Second transaction blocked at a limit of one | Pass |
| T37 | Return in good condition | Status Available | All five units available after returning two | Pass |
| T38 | Return damaged with notes | Under maintenance; work order created | Damaged return blocked the lot and opened a work order | Pass |

## Maintenance

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T39 | Create a work order | Item under maintenance; history rows | Second order saved and checkout refused | Pass |
| T40 | Try to complete from Reported | Completed is not offered | Direct completion from Reported refused | Pass |
| T41 | Schedule, start, complete with all details | Record created; previous status restored | Completed after scheduling and starting. Cost of 50 recorded and stock restored | Pass |
| T42 | Complete without work performed | Rejected | Completion without work performed refused | Pass |
| T43 | Cancel a work order on a Reserved item | Status returns to Reserved | Cancelling restored the five held units to Reserved | Pass |
| T44 | Two open orders on one item, close one | Item stays under maintenance | One remaining order kept all five unavailable | Pass |
| T45 | Open Service history | Orders and records for that asset only | Asset service record returned the expected repair cost | Pass |

## Reports and dashboard

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T46 | Open each of the 8 reports | Loads without error | All eight grids populated on demo data | Pass |
| T47 | Set From and To dates | Only rows in range | Future date range excluded completed work and one-day utilization counted two unit-days | Pass |
| T48 | From later than To | Warning | Reversing the dates cleared stale rows and displayed an inline warning | Pass |
| T49 | Filter by category, location, status | Only matching rows | Category and location totals matched and status excluded retired stock | Pass |
| T50 | Export CSV | File matches the grid | CSV headers and every parsed row matched the grid | Pass |
| T51 | Print report | Preview shows filtered rows and filter text | [Rendered page](PrintTest.png) showed the Available filter, all four groups and totals | Pass |
| T52 | Dashboard with an overdue checkout | Overdue alert counts it | Admin and staff dashboards each counted two overdue loans | Pass |
| T53 | Schedule maintenance | Scheduled alert updates | Scheduled order appeared in the alert query | Pass |

## Persistence

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T54 | Change data, close and reopen | Changes remain | Fresh process initialized the app data layer and read the saved retirement | Pass |
| T55 | Damage the XML file, start the app | Warning; unreadable file is copied aside | Separate XML startup invoked the warning callback, kept an exact copy and loaded sample users | Pass |

## Additional checks

The previous T34 entry reported that both roles fulfilled a reservation in rolled-back SQL tests. This run independently exercised waitlisting, cancellation and promotion. The runner also verified Admin and Staff role restrictions, duplicate bookings, stock protection against future commitments and a suspension reason longer than 500 characters.


## Workflow regression checks

| Area | Observed result |
| --- | --- |
| Staggered returns | Four of five came back. Unit 3 remained on the original loan. The app rejected a duplicate submission, reloaded unit 3 and stored a second receipt on completion. |
| Loss | Four returned and one lost left four available with one damage report. |
| Mixed conditions | Three usable units, one damaged and one missing produced three available and one in repair. Completing service released the fourth. |
| Custody and reservation history | Issue, return, creation, edit, approval, decline and cancellation entries included an acting user. |
| Review | Pending held stock and appeared in the review count. Declining released capacity. Approval allowed editing. |
| Overdue and reminders | One calendar day late still appeared during a two-day grace period with no fee. Recording contact moved the displayed reminder date four days forward under a four-day policy. |
| Maintenance | An appointment two days ahead allowed a checkout ending the day before and blocked one reaching the appointment. Damaged stock stayed blocked during scheduling. |
