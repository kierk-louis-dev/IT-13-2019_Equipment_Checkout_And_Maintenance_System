# EquipTrack User Guide

## Sign in
Enter your username and password, and select **Sign in**. **Log out** is at the bottom of the sidebar.

## Dashboard
Shows counts, active checkouts and alerts. Select an alert to open the related screen; hover the overdue or scheduled alert to see the items.

## Equipment
Search by asset tag or name and filter by category, location or status. Select a row for details. **History** lists every logged change and links to service history.

Administrators also have:
- **Add equipment**: record a new acquisition with a reason or reference.
- **Edit**: change details. A condition change needs a reason.
- **Transfer**: move an item to another location.
- **Stock adjustment**: add or subtract units.
- **Write off**: remove units. Writing off all of them retires the item.
- **Retire item**: keeps the record but takes it out of use.
- **Categories** / **Locations**: add, rename, deactivate or reactivate.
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
In **Checkout**, type part of a borrower ID or name, select the matching borrower and check their eligibility. Set the due date. Type part of an asset tag or equipment name in the equipment dropdown. Select the matching entry and click **Add equipment**. Repeat for additional items, then confirm checkout. In **Returns**, search by checkout ID or borrower ID, assess each item and record the return.

### Active Checkouts

The upper table holds the items you are preparing to issue. Confirming checkout clears that table and selects the saved transaction in **Active Checkouts** below it.

Search by borrower name, borrower ID, checkout number, equipment name or asset tag. **All** shows every unreturned transaction. **Active** includes items due today or later. **Overdue** shows items past their due date.

Select a row and choose **Print Checkout Slip** to preview the full transaction. **Proceed to Return** opens the selected checkout for assessment. Save the return to go back to Checkout. The checkout stays active until staff account for every unit. The original issue stays in the borrower's history.

### Assess a return

Admin and Staff can type a checkout number, borrower ID or name, equipment name or asset tag in **Returns**. Select a match and check the borrower, dates and equipment. Set the actual return date before reviewing the penalty. The due-date indicator shows calendar days late. The penalty uses days beyond the configured grace period.

Each unit has its own row. Unit numbers refer to positions on this checkout, not permanent serial numbers.

- For equipment received, select the returned condition. A damaged unit goes to maintenance. Other usable units remain available.
- Tick **Still out?** for units the borrower will bring back later. The same checkout stays open with the original due date. Each visit has a separate receipt. Check shared accessories on the final return of that equipment line.
- Tick **Missing?** only to record a loss. Enter notes for damage or loss. For example, when four of five units come back and the fifth is lost, mark only the fifth missing. The four good units return to stock.

The penalty is recorded once when the last unit is accounted for. For a missing accessory, use **Next status** to decide whether the equipment also needs maintenance. Mark exceptions first. **Mark All as Returned** fills only unchecked accessories for equipment that came back. Use **Clear Form** to discard an unfinished assessment.

Add notes for damage or loss and attach a photo if needed. Choose **Record return**, review the summary and select **Confirm Return** to save, or **Cancel** to keep editing. After saving, choose whether to preview and print the receipt.

### Return History

In **Returns**, select **Return History** to view saved returns, newest first. Each equipment line shows the borrower on the checkout, quantity, return date and condition at return. Search by borrower name, borrower ID, checkout number, asset tag, equipment name or condition. Choose **Back to Returns** to resume an unfinished assessment.

Check **From** or **To** to set inclusive dates. Combine the condition and timing filters, then use **Export CSV** to save the visible rows. Select a row for **View Details**, **View Photo** or **Reprint Receipt**. Photos open on computers with access to the stored file. **Received by** identifies the signed-in staff member or admin. Older transactions without a saved receipt use available records and show **Not recorded** for an unknown receiver.

## Maintenance
**New work order** takes an item, the issue, and optionally technician, vendor and date. **Update status** moves it from Reported to Scheduled, In Progress and Completed, or cancels it. A future maintenance appointment blocks bookings that reach the scheduled day. Earlier bookings remain possible. Starting work early blocks the item immediately. Damaged units remain blocked while awaiting repair. Completing requires the technician and work performed. Any other open work and active loans still count. **Service history** shows past work for any asset.

## Reports
Pick a report, set filters (date filters apply to the activity reports, not inventory), then **Export CSV** or **Print report**.

## Users and policy (Administrator)
**Users** adds, edits, deactivates and resets passwords for staff accounts (minimum 6 characters) and sets the borrowing limit, loan days, penalty per day, grace days and reminder interval.

## Overdue reminders

The overdue list counts calendar days after the due date. Grace days reduce chargeable days only. The first reminder is due the next day after the due date. In **Users**, set **Remind every (days)** from 1 to 365. The default is 1. After contacting the borrower, record a reminder in the overdue screen. **Next reminder** shows the date calculated from the last entry, or **Due now**. This is a staff prompt. It does not send messages.
