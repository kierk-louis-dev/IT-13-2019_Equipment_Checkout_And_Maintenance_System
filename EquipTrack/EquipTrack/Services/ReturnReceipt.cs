using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using EquipTrack.Models;

namespace EquipTrack.Services
{
    public static class ReturnReceipt
    {
        internal static string BuildBody(ReturnRecord record, Checkout checkout, IList<ReturnLine> lines)
        {
            var borrower = WorkflowData.Borrowers.GetById(checkout.BorrowerId);
            var receiver = record.ReceivedByUserId.HasValue
                ? WorkflowData.Users.GetById(record.ReceivedByUserId.Value) : null;
            var text = new List<string>
            {
                $"Checkout #{checkout.CheckoutId}    Issued {checkout.CheckoutDate:MMM d, yyyy}    Due {checkout.DueDate:MMM d, yyyy}",
                $"Return date: {record.ReturnedAt:MMM d, yyyy}",
                $"Borrower: {borrower?.BorrowerCode}  {borrower?.FullName}",
                $"Department: {borrower?.DepartmentOrClass}",
                "Received by: " + (receiver?.FullName ?? "Not recorded"),
                ""
            };
            var outcomes = lines?.ToDictionary(line => (line.EquipmentId, line.UnitNumber));
            foreach (var item in checkout.Items)
            {
                if (record.Items.Count > 0 && !record.Items.Any(a => a.EquipmentId == item.EquipmentId)) continue;
                var asset = WorkflowData.Equipment.GetById(item.EquipmentId);
                var labels = asset == null ? null : UnitTracking.UnitLabels(asset);
                foreach (var assessment in record.Items.Where(a => a.EquipmentId == item.EquipmentId).DefaultIfEmpty())
                {
                int unit = assessment?.UnitNumber ?? 0;
                ReturnLine line = null;
                if (outcomes != null) outcomes.TryGetValue((item.EquipmentId, unit), out line);
                string condition = assessment == null ? record.ReturnedCondition + " (overall)"
                    : assessment.Missing ? "Missing" : assessment.ConditionAtReturn.ToString();
                string prefix = unit == 0 ? item.Quantity + " x" : "Unit " + unit + " of " + item.Quantity;
                text.Add($"{prefix} {asset?.AssetTag}  {asset?.Name}    {item.ConditionAtCheckout} → {condition}");
                var numbers = item.StockNumbers(unit);
                if (numbers.Length == 0) text.Add("    Unit ID not recorded");
                foreach (int n in numbers)
                    text.Add("    " + (labels != null && labels.TryGetValue(n, out var label) ? label : $"{asset?.AssetTag}-{n:D3}"));
                if (line == null) continue;
                text.Add("    Assessment: " + (line.NewStatus == EquipmentStatus.UnderMaintenance
                    ? "Under Maintenance" : line.NewStatus.ToString()));
                foreach (var accessory in line.Accessories)
                    text.Add("    " + accessory.Name + ": " + (accessory.Result == AccessoryResult.NotIssued
                        ? "Not issued" : accessory.Result == AccessoryResult.NotChecked ? "Not checked" : accessory.Result.ToString()));
                }
            }
            if (!string.IsNullOrWhiteSpace(record.MissingAccessories))
                text.Add("Missing accessories: " + record.MissingAccessories);
            if (!string.IsNullOrWhiteSpace(record.IssueType)) text.Add("Issues: " + record.IssueType);
            if (record.RequiresMaintenance) text.Add("Maintenance required");
            text.Add(checkout.ActualReturnDate.HasValue ? $"Late penalty: ₱{checkout.PenaltyAmount:N2}"
                : "Partial return. Remaining units are still on loan. Penalty is calculated at final return.");
            if (!string.IsNullOrWhiteSpace(record.Notes)) text.Add("Notes: " + record.Notes);
            return string.Join(Environment.NewLine, text);
        }

        public static string Text(ReturnRecord record)
        {
            string body = record.ReceiptText ?? BuildBody(record, WorkflowData.Checkouts.GetById(record.CheckoutId), null);
            return "EquipTrack   |   Return receipt #" + record.ReturnRecordId + Environment.NewLine + body;
        }

        public static PrintDocument Create(ReturnRecord record)
        {
            var lines = new List<string>();
            foreach (var line in Text(record).Replace("\r", "").Split('\n'))
            {
                // Bound individual print blocks so a long note can span pages.
                for (int start = 0; start < Math.Max(1, line.Length); start += 300)
                    lines.Add(line.Substring(start, Math.Min(300, line.Length - start)));
            }
            return CheckoutSlip.CreateDocument("EquipTrack return " + record.ReturnRecordId, lines);
        }
    }
}
