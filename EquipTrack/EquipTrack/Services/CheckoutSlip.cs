using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using EquipTrack.Models;

namespace EquipTrack.Services
{
    /// <summary>Builds the printable checkout receipt.</summary>
    public static class CheckoutSlip
    {
        public static PrintDocument Create(int checkoutId)
        {
            Checkout checkout = WorkflowData.Checkouts.GetById(checkoutId);
            if (checkout == null)
                throw new InvalidOperationException("Checkout #" + checkoutId + " was not found.");

            return CreateDocument("EquipTrack checkout " + checkoutId, BuildLines(checkout));
        }

        internal static PrintDocument CreateDocument(string name, IList<string> lines)
        {
            var document = new PrintDocument { DocumentName = name };
            int next = 0;
            document.BeginPrint += (sender, args) => next = 0;
            document.PrintPage += (sender, args) =>
            {
                using (var font = new Font("Segoe UI", 10F))
                using (var titleFont = new Font("Segoe UI", 16F, FontStyle.Bold))
                {
                    float y = args.MarginBounds.Top;
                    int printedOnPage = 0;
                    while (next < lines.Count)
                    {
                        Font current = next == 0 ? titleFont : font;
                        string text = lines[next].Length == 0 ? " " : lines[next];
                        SizeF size = args.Graphics.MeasureString(text, current, args.MarginBounds.Width);
                        if (printedOnPage > 0 && y + size.Height > args.MarginBounds.Bottom)
                            break;
                        args.Graphics.DrawString(text, current, Brushes.Black,
                            new RectangleF(args.MarginBounds.Left, y, args.MarginBounds.Width, size.Height));
                        y += size.Height + 3;
                        next++;
                        printedOnPage++;
                    }
                }
                args.HasMorePages = next < lines.Count;
            };
            return document;
        }

        private static IList<string> BuildLines(Checkout checkout)
        {
            var manager = new CheckoutManager();
            Borrower borrower = WorkflowData.Borrowers.GetById(checkout.BorrowerId);
            User staff = WorkflowData.Users.GetById(checkout.IssuedByUserId);
            var lines = new List<string>
            {
                "EquipTrack checkout slip",
                "Checkout #" + checkout.CheckoutId +
                    (checkout.ReservationId.HasValue ? "   Reservation #" + checkout.ReservationId : string.Empty),
                "",
                "Borrower: " + (borrower == null ? "Unknown" : borrower.FullName + " (" + borrower.BorrowerCode + ")"),
                "Department or class: " + (borrower?.DepartmentOrClass ?? "-"),
                "Contact: " + (borrower?.ContactNumber ?? "-"),
                "Checkout date: " + checkout.CheckoutDate.ToString("MMM d, yyyy"),
                "Due date: " + checkout.DueDate.ToString("MMM d, yyyy"),
                "Issued by: " + (staff?.FullName ?? "User #" + checkout.IssuedByUserId),
                "",
                "Items"
            };
            foreach (CheckoutItem item in checkout.Items)
            {
                Equipment equipment = WorkflowData.Equipment.GetById(item.EquipmentId);
                lines.Add(item.Quantity + " x " + (equipment == null ? "Equipment #" + item.EquipmentId
                    : equipment.AssetTag + "  " + equipment.Name) + "   Condition: " + item.ConditionAtCheckout);
                if (equipment != null && item.UnitNumbers.Length > 0)
                {
                    var labels = UnitTracking.UnitLabels(equipment);
                    foreach (int number in item.UnitNumbers)
                        lines.Add("    " + labels[number]);
                }
                else lines.Add("    Unit ID not recorded");
                IList<string> accessories = manager.IssuedAccessories(checkout.CheckoutId, item.EquipmentId);
                if (accessories != null && accessories.Count > 0)
                    lines.Add("      Includes: " + string.Join(", ", accessories));
            }
            lines.Add("");
            lines.Add("Return every item and accessory by the due date. Late returns, damage, and losses may be charged.");
            lines.Add("");
            lines.Add("Borrower signature: ______________________________");
            lines.Add("");
            lines.Add("Staff signature: _________________________________");
            return lines;
        }
    }
}
