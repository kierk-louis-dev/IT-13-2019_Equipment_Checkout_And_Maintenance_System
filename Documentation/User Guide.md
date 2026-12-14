# EquipTrack User Guide

## Sign in
Enter your username and password, and select **Sign in**. **Log out** is at the bottom of the sidebar.

## Finding records
Press **Ctrl+F** to focus the visible search field. **Esc** clears a text search. On pages without a search field, click a read-only table and press **Ctrl+F** to find text in that table. **F3** moves to the next match. In **Borrowers**, search by ID, name, department or contact and click the matching row to load the record.

## Dashboard
Shows counts, active checkouts and alerts. Select an alert to open the related screen; hover the overdue or scheduled alert to see the items.

## Equipment
Search by asset tag or name and filter by category, location or status. Select a row for details. **View history** lists every logged change and links to service history.

### Registering a purchase (Admin)

1. Choose **Add equipment**. Search by any combination of name, category, brand, model and asset tag.
2. Choose **Use selected equipment** for an existing model. Its identity and current storage location are fixed. For a new model, choose **Register new equipment** and select a category. EquipTrack assigns the next tag automatically. If a similar model appears, review it before registering separately.
3. Enter the whole batch once. Enter quantity, purchase date and price per unit. Add warranty expiry, supplier, receipt and optional serials, one per line. Check the total and projected stock, then select **Add equipment**.

**View history → Acquisitions** lists individual purchases. **Units** lists permanent IDs, stock states and optional serial numbers. Opening balances preserve the stock at migration. These are historical records. **Unit activity** shows who borrowed each unit, its return condition and work orders. Use Ctrl+F to find a permanent ID or serial number. A unit marked In stock may still be subject to a reservation. The checkout screen checks the requested dates.

### Equipment actions for Staff and Admin

- Choose **Edit details** (Staff) or **Edit equipment** (Admin) to change the description or choose or remove a photo on the **Photo** tab. Photos stay on this computer in %LOCALAPPDATA%\EquipTrack\Photos. Previous files are retained for history.
- **Transfer** moves every unit under the asset tag. Return outstanding loans first and enter a reason. Admins use **More actions** for transfers and damage reports.
- **Report damage** lets you select the affected unit IDs and describe the issue. It creates a work order and a damage report for each affected unit in the same order. For borrowed units, assess condition during **Returns**.
- Open **View history → Changes** to check who made a change, when, the previous and new values and any reason supplied.

### Managing equipment (Admin)

- **Edit equipment** lets you update the description and condition. A condition change needs a reason. Identity and original purchase details are locked.
- **More actions → Transfer equipment** moves the whole group to another active location.
- **More actions → Correct inventory** records newly found units or removes specific IDs counted in error. A reason is required. Found units receive new IDs without creating a purchase.
- Stock is the number of active unit records, including loaned, reserved and maintenance units. Lost, written-off, retired and excluded units remain in history.
- **More actions → Write off units** removes units. Writing off all units retires the item.
- **More actions → Retire equipment** takes the item out of use and preserves its history.
- Use **Categories** and **Locations** in the sidebar to add, rename, deactivate or reactivate entries.
- **Categories → Department / Class**: add a new department or class, or pick one in the list and choose **Remove selected**. The list feeds the Department / class dropdown on the Borrowers screen. A department that a borrower still belongs to cannot be removed.

Checked-out items cannot be transferred, written off or retired.

## Reading stock counts

A lot of five with two units on loan appears as three available and two checked out. The catalog can show multiple rows for one asset tag. The quantity on each row belongs to that status. Changes to stock apply to the whole asset record. Future reservations affect the dates requested. Current inventory shows today only.

## Borrowers
Fill in the fields and select **Save borrower** to register. Select a row to edit, see checkout history and check standing. **Clear** starts a new record. **Suspend** and **Reinstate** ask for a reason. Suspended or inactive borrowers cannot check out.

## Reservations
Admin and Staff can both choose an eligible borrower, dates, quantity and equipment, then click **Confirm Reservation**. The booking holds those units immediately for the selected dates. Use **Clear** to reset the form.

Choose **Submit for review** to create a pending request instead. The requested units are held immediately. Select the pending row and choose **Confirm** or **Decline**. Declining releases the hold. The equipment history records reservation changes and custody transfers, including the borrower, quantity and staff member.

Select a confirmed row to **Edit Reservation** or **Cancel Reservation**. When editing, use **Save Changes** or **Discard**. During the pickup window, **Proceed to Checkout** loads the borrower, item, quantity and due date. Complete checkout to mark the reservation fulfilled.

If the requested quantity is unavailable, you can join the waitlist. Filter by **Waitlisted** and look for **(ready)**. Either role can confirm or decline waitlisted and pending requests. The dashboard counts pending requests and waitlisted bookings ready for review.

## Checkout and returns
Choose **New Checkout**. For a walk-in, select a borrower by name or ID and set the due date. No reservation is required. For a scheduled pickup, choose **From reservation** and select a confirmed booking whose pickup window includes today. This fills in the borrower, due date and confirmed quantity. Switching modes clears the current selection.

Search by asset tag or name and filter by category. **Available only** hides equipment with no units free for the whole loan period. Clear it to see unavailable stock. Borrowed and reserved counts refer to the busiest day in the period. Maintenance includes scheduled work through the due date. Click **Add**, edit **Qty** in the selected equipment list, check condition and accessories, then choose **Select units**. Match the permanent IDs and optional serial numbers to the items in hand. Select exactly the requested quantity for each model and choose **Confirm issue**. Reservations hold a quantity until pickup. Change a confirmed quantity in Reservations first.

### Active Checkouts

Open **Active Checkouts** to find issued equipment, print a slip or start a return.

Search by borrower name, borrower ID, checkout number, equipment name or asset tag. **All** shows every unreturned transaction. **Active** includes items due today or later. **Overdue** shows items past their due date.

Select a row and choose **Print Checkout Slip** to preview the full transaction. **Proceed to Return** opens the selected checkout for assessment. Save the return to go back to Checkout. The checkout stays active until staff account for every unit. The original issue stays in the borrower's history.

### Assess a return

Outstanding checkouts appear in due-date order. Choose **Assess** on a row to inspect its equipment. Admin and Staff can also type a checkout number, borrower ID or name, equipment name or asset tag in **Returns**. Select a match and check the borrower, dates and equipment. Set the actual return date before reviewing the penalty. The due-date indicator shows calendar days late. The penalty uses days beyond the configured grace period.

Each row identifies a physical unit by permanent ID and shows its serial number if recorded. Match the label to the returned item. When marking a loss, check the permanent ID carefully. The same ID will be removed from stock.

- For equipment received, select the returned condition. A damaged unit goes to maintenance. Other usable units remain available.
- Tick **Still out?** for units the borrower will bring back later. The same checkout stays open with the original due date. Each visit has a separate receipt. Check shared accessories on the final return of that equipment line.
- Tick **Missing?** only to record a loss. Enter notes for damage or loss. For example, when four of five units come back and the fifth is lost, mark only the fifth missing. The four good units return to stock.

The penalty is recorded once when the last unit is accounted for. For a missing accessory, use **Next status** to decide whether the equipment also needs maintenance. Mark exceptions first. **Mark unchecked accessories returned** fills only unchecked accessories for equipment that came back. Use **Clear Form** to discard an unfinished assessment.

Add notes for damage or loss and attach a photo if needed. Choose **Record return**, review the summary and select **Confirm Return** to save, or **Cancel** to keep editing. After saving, choose whether to preview and print the receipt.

### Return History

In **Returns**, select **Return History** to view saved returns, newest first. Each equipment line shows the borrower on the checkout, quantity, return date and condition at return. Search by borrower name, borrower ID, checkout number, asset tag, equipment name or condition. Choose **Back to Returns** to resume an unfinished assessment.

Check **From** or **To** to set inclusive dates. Combine the condition and timing filters, then use **Export CSV** to save the visible rows. Select a row for **View Details**, **View Photo** or **Reprint Receipt**. Photos open on computers with access to the stored file. **Received by** identifies the signed-in staff member or admin. Older transactions without a saved receipt use available records and show **Not recorded** for an unknown receiver.

## Maintenance
The list opens on active orders. Search by order number, asset tag, equipment, issue or technician. Choose **All statuses** to include closed work and show completion details. Double-click an active order to update it. **Clear filters** restores the active list.

**New work order** lets you select the exact units to service. Borrowed units and units with open orders are excluded. Describe the issue and optionally enter the technician, vendor and service date. Damaged returns automatically link the affected IDs to a repair order. **Update status** moves it from Reported to Scheduled, In Progress and Completed, or cancels it. A future maintenance appointment blocks bookings that reach the scheduled day. Earlier bookings remain possible. Starting work early blocks the item immediately. Damaged units remain blocked while awaiting repair. Completing requires the technician and work performed. Any other open work and active loans still count. **Service history** shows past work for any asset.

## Reports
Pick a report, set filters (date filters apply to the activity reports, not inventory), then **Export CSV** or **Print report**.

## Users and policy (Administrator)
**Users** adds, edits, deactivates and resets passwords for staff accounts (minimum 6 characters) and sets the borrowing limit, loan days, penalty per day, grace days and reminder interval.

## Overdue reminders

The overdue list counts calendar days after the due date. Grace days reduce chargeable days only. The first reminder is due the next day after the due date. In **Users**, set **Remind every (days)** from 1 to 365. The default is 1. After contacting the borrower, record a reminder in the overdue screen. **Next reminder** shows the date calculated from the last entry, or **Due now**. This is a staff prompt. It does not send messages.
