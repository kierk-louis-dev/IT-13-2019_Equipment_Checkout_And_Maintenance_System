# Testing Evidence

Fill in **Actual result** and **Pass/Fail** when testing on Windows.

## Login and users

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T01 | Sign in as admin / admin123 with the Admin role | Dashboard opens; Users, Categories, Locations shown |  |  |
| T02 | Sign in as staff / staff123 with the Staff role | Admin entries and equipment change buttons hidden |  |  |
| T03 | Correct password, wrong role | Rejected |  |  |
| T04 | Add staff with a duplicate username | Rejected |  |  |
| T05 | Add staff with a 3-character password | Rejected |  |  |
| T06 | Deactivate staff, then sign in as them | Rejected |  |  |
| T07 | Reset a password, then sign in | Only the new password works |  |  |
| T08 | Save policy with a new default limit | New borrower form uses it |  |  |
| T09 | Log out | Login screen returns with empty fields |  |  |

## Borrowers

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T10 | Register with all required fields | Appears in list |  |  |
| T11 | Leave name empty | Validation message |  |  |
| T12 | Reuse a borrower ID | Rejected |  |  |
| T13 | Suspend with no reason | Rejected |  |  |
| T14 | Suspend with a reason | Standing shows Suspended, date and log entry |  |  |
| T15 | Check out to a suspended borrower | Refused |  |  |
| T16 | Reinstate with a reason | Eligible; both log entries remain |  |  |
| T17 | Select BRW-1003 on fresh data | History and unresolved damage shown |  |  |

## Categories and locations

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T18 | Add a category | Available in equipment editor and filters |  |  |
| T19 | Add a duplicate name | Rejected |  |  |
| T20 | Rename a location | Equipment list shows new name |  |  |
| T21 | Deactivate a category | Not offered for new items; existing items keep it |  |  |

## Equipment

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T22 | Add equipment without a reason | Rejected |  |  |
| T23 | Add equipment with a duplicate asset tag | Rejected |  |  |
| T24 | Transfer with a reason | Location changes; history row |  |  |
| T25 | Stock adjustment below 1 | Rejected |  |  |
| T26 | Write off some units | Quantity drops; history row |  |  |
| T27 | Write off all units | Status Retired; record remains |  |  |
| T28 | Retire a checked-out item | Blocked |  |  |
| T29 | Retire without a reason | Rejected |  |  |
| T30 | Change condition with a reason | History shows old and new |  |  |
| T31 | Search and filter | Only matching rows |  |  |

## Reservations, checkout, returns (current basic version)

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T32 | Submit a valid reservation | Saved as Pending |  |  |
| T33 | Return date before pickup date | Rejected |  |  |
| T34 | Approve a pending reservation | Equipment becomes Reserved |  |  |
| T35 | Check out an available item | Status CheckedOut |  |  |
| T36 | Check out beyond the borrowing limit | Refused |  |  |
| T37 | Return in good condition | Status Available |  |  |
| T38 | Return damaged with notes | Under maintenance; work order created |  |  |

## Maintenance

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T39 | Create a work order | Item under maintenance; history rows |  |  |
| T40 | Try to complete from Reported | Completed is not offered |  |  |
| T41 | Schedule, start, complete with all details | Record created; previous status restored |  |  |
| T42 | Complete without work performed | Rejected |  |  |
| T43 | Cancel a work order on a Reserved item | Status returns to Reserved |  |  |
| T44 | Two open orders on one item, close one | Item stays under maintenance |  |  |
| T45 | Open Service history | Orders and records for that asset only |  |  |

## Reports and dashboard

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T46 | Open each of the 8 reports | Loads without error |  |  |
| T47 | Set From and To dates | Only rows in range |  |  |
| T48 | From later than To | Warning |  |  |
| T49 | Filter by category, location, status | Only matching rows |  |  |
| T50 | Export CSV | File matches the grid |  |  |
| T51 | Print report | Preview shows filtered rows and filter text |  |  |
| T52 | Dashboard with an overdue checkout | Overdue alert counts it |  |  |
| T53 | Schedule maintenance | Scheduled alert updates |  |  |

## Persistence

| ID | Test case | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| T54 | Change data, close and reopen | Changes remain |  |  |
| T55 | Damage the XML file, start the app | Warning; unreadable file is copied aside |  |  |
