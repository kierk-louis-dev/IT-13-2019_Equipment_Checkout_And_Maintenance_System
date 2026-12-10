using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class ReportsForm : Form
    {
        private sealed class ReportTable
        {
            public string Title;
            public string[] Headers;
            public float[] Weights;
            public int[] NumericColumns = new int[0];
            public readonly List<string[]> Rows = new List<string[]>();
            public string Summary = string.Empty;
            public string EmptyMessage = "No data to show for this report yet.";
        }

        private static readonly string[] ReportNames =
        {
            "Inventory by category",
            "Inventory by location",
            "Inventory by status",
            "Active, overdue and upcoming checkouts",
            "Equipment utilization (last 30 days)",
            "Most frequently borrowed items",
            "Maintenance schedule",
            "Repair history and maintenance costs"
        };

        private ReportTable current;
        private int printRowIndex;
        private int printPageNumber;

        public ReportsForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            cmbReport.Items.AddRange(ReportNames);
            cmbReport.SelectedIndexChanged += (sender, args) => ShowReport();
            btnExport.Click += ExportCsv;
            btnPrint.Click += PrintReport;
            cmbReport.SelectedIndex = 0;
            FormNavigation.Wire(this);
        }

        // ------------------------------------------------------------------ display

        private void ShowReport()
        {
            current = BuildReport(cmbReport.SelectedIndex);

            dgvReport.SuspendLayout();
            dgvReport.Columns.Clear();
            dgvReport.Rows.Clear();
            for (int i = 0; i < current.Headers.Length; i++)
            {
                var column = new DataGridViewTextBoxColumn
                {
                    HeaderText = current.Headers[i],
                    Name = "reportCol" + i,
                    FillWeight = current.Weights[i],
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                if (current.NumericColumns.Contains(i))
                {
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                dgvReport.Columns.Add(column);
            }

            if (current.Rows.Count == 0)
            {
                var message = new object[current.Headers.Length];
                message[0] = current.EmptyMessage;
                for (int i = 1; i < message.Length; i++)
                    message[i] = string.Empty;
                dgvReport.Rows.Add(message);
            }
            else
            {
                using (var bold = new Font(dgvReport.Font, FontStyle.Bold))
                {
                    foreach (string[] row in current.Rows)
                    {
                        int index = dgvReport.Rows.Add(row.Cast<object>().ToArray());
                        DataGridViewRow gridRow = dgvReport.Rows[index];
                        if (row[0] == "Total")
                        {
                            gridRow.DefaultCellStyle.Font = bold;
                            gridRow.DefaultCellStyle.BackColor = Color.FromArgb(239, 235, 250);
                        }
                        foreach (DataGridViewCell cell in gridRow.Cells)
                        {
                            string text = Convert.ToString(cell.Value);
                            if (text.StartsWith("Overdue", StringComparison.Ordinal) || text.StartsWith("Past due", StringComparison.Ordinal))
                            {
                                cell.Style.ForeColor = Color.FromArgb(153, 27, 27);
                                cell.Style.SelectionForeColor = cell.Style.ForeColor;
                            }
                        }
                    }
                }
            }

            dgvReport.ClearSelection();
            dgvReport.ResumeLayout();
            lblSummary.Text = current.Summary;
        }

        private ReportTable BuildReport(int index)
        {
            switch (index)
            {
                case 0: return InventoryGrouped("Inventory by category", "Category", item => item.Category);
                case 1: return InventoryGrouped("Inventory by location", "Storage location", item => item.StorageLocation);
                case 2: return InventoryByStatus();
                case 3: return CheckoutsReport();
                case 4: return UtilizationReport();
                case 5: return MostBorrowedReport();
                case 6: return MaintenanceScheduleReport();
                default: return RepairHistoryReport();
            }
        }

        // ------------------------------------------------------------------ helpers

        private static string SpaceOut(string value)
        {
            return Regex.Replace(value ?? string.Empty, "(?<=[a-z])(?=[A-Z])", " ");
        }

        private static string Date(DateTime? value)
        {
            return value.HasValue ? value.Value.ToShortDateString() : "-";
        }

        private static string BorrowerName(int borrowerId)
        {
            Borrower borrower = InMemoryStore.Borrowers.FirstOrDefault(item => item.UserId == borrowerId);
            return borrower == null ? "Unknown borrower" : borrower.FullName;
        }

        private static Equipment FindEquipment(int equipmentId)
        {
            return InMemoryStore.Equipment.FirstOrDefault(item => item.EquipmentId == equipmentId);
        }

        private static string EquipmentLabel(int equipmentId)
        {
            Equipment item = FindEquipment(equipmentId);
            return item == null ? "Unknown equipment" : item.Name + " (" + item.AssetTag + ")";
        }

        private static string Number(int value)
        {
            return value.ToString(CultureInfo.CurrentCulture);
        }

        private static string Percent(double value)
        {
            return value.ToString("0.0", CultureInfo.CurrentCulture) + "%";
        }

        private static int QuantityOf(IEnumerable<Equipment> items, params EquipmentStatus[] statuses)
        {
            return items.Where(item => statuses.Contains(item.Status)).Sum(item => item.Quantity);
        }

        // ------------------------------------------------------------------ 1-3 inventory

        private static ReportTable InventoryGrouped(string title, string firstHeader, Func<Equipment, string> keySelector)
        {
            var table = new ReportTable
            {
                Title = title,
                Headers = new[] { firstHeader, "Item records", "Total quantity", "Available", "Reserved", "Checked out", "Under maintenance", "Lost / retired" },
                Weights = new float[] { 160, 80, 90, 80, 80, 90, 110, 90 },
                NumericColumns = new[] { 1, 2, 3, 4, 5, 6, 7 },
                EmptyMessage = "No equipment has been added yet."
            };

            List<Equipment> all = InMemoryStore.Equipment.ToList();
            var groups = all
                .GroupBy(item => string.IsNullOrWhiteSpace(keySelector(item)) ? "(Not set)" : keySelector(item).Trim(), StringComparer.OrdinalIgnoreCase)
                .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase);
            foreach (var group in groups)
            {
                table.Rows.Add(new[]
                {
                    group.Key,
                    Number(group.Count()),
                    Number(group.Sum(item => item.Quantity)),
                    Number(QuantityOf(group, EquipmentStatus.Available)),
                    Number(QuantityOf(group, EquipmentStatus.Reserved)),
                    Number(QuantityOf(group, EquipmentStatus.CheckedOut)),
                    Number(QuantityOf(group, EquipmentStatus.UnderMaintenance)),
                    Number(QuantityOf(group, EquipmentStatus.Lost, EquipmentStatus.Retired))
                });
            }

            if (table.Rows.Count > 0)
            {
                table.Rows.Add(new[]
                {
                    "Total",
                    Number(all.Count),
                    Number(all.Sum(item => item.Quantity)),
                    Number(QuantityOf(all, EquipmentStatus.Available)),
                    Number(QuantityOf(all, EquipmentStatus.Reserved)),
                    Number(QuantityOf(all, EquipmentStatus.CheckedOut)),
                    Number(QuantityOf(all, EquipmentStatus.UnderMaintenance)),
                    Number(QuantityOf(all, EquipmentStatus.Lost, EquipmentStatus.Retired))
                });
            }
            table.Summary = groups.Count() + " group(s), " + all.Sum(item => item.Quantity) + " unit(s) in total";
            return table;
        }

        private static ReportTable InventoryByStatus()
        {
            var table = new ReportTable
            {
                Title = "Inventory by status",
                Headers = new[] { "Status", "Item records", "Total quantity", "Share of inventory" },
                Weights = new float[] { 200, 100, 110, 130 },
                NumericColumns = new[] { 1, 2, 3 },
                EmptyMessage = "No equipment has been added yet."
            };

            List<Equipment> all = InMemoryStore.Equipment.ToList();
            int totalQuantity = all.Sum(item => item.Quantity);
            if (all.Count > 0)
            {
                foreach (EquipmentStatus status in Enum.GetValues(typeof(EquipmentStatus)).Cast<EquipmentStatus>())
                {
                    List<Equipment> matching = all.Where(item => item.Status == status).ToList();
                    int quantity = matching.Sum(item => item.Quantity);
                    table.Rows.Add(new[]
                    {
                        SpaceOut(status.ToString()),
                        Number(matching.Count),
                        Number(quantity),
                        Percent(totalQuantity == 0 ? 0 : quantity * 100.0 / totalQuantity)
                    });
                }
                table.Rows.Add(new[] { "Total", Number(all.Count), Number(totalQuantity), Percent(totalQuantity == 0 ? 0 : 100) });
            }
            table.Summary = totalQuantity + " unit(s) across " + all.Count + " item record(s)";
            return table;
        }

        // ------------------------------------------------------------------ 4 checkouts

        private static ReportTable CheckoutsReport()
        {
            var table = new ReportTable
            {
                Title = "Active, overdue and upcoming checkouts",
                Headers = new[] { "Type", "Borrower", "Equipment", "Start", "Due / return", "Detail" },
                Weights = new float[] { 90, 150, 200, 90, 100, 170 },
                EmptyMessage = "No active, overdue or upcoming checkouts."
            };

            DateTime today = DateTime.Today;
            var overdue = new List<string[]>();
            var active = new List<string[]>();
            foreach (Checkout checkout in InMemoryStore.Checkouts.Where(item => !item.ActualReturnDate.HasValue).OrderBy(item => item.DueDate))
            {
                foreach (CheckoutItem line in checkout.Items)
                {
                    int daysLeft = (checkout.DueDate.Date - today).Days;
                    if (checkout.IsOverdue())
                    {
                        overdue.Add(new[]
                        {
                            "Overdue", BorrowerName(checkout.BorrowerId), EquipmentLabel(line.EquipmentId),
                            checkout.CheckoutDate.ToShortDateString(), checkout.DueDate.ToShortDateString(),
                            "Overdue by " + checkout.OverdueDays() + " day(s)"
                        });
                    }
                    else
                    {
                        active.Add(new[]
                        {
                            "Active", BorrowerName(checkout.BorrowerId), EquipmentLabel(line.EquipmentId),
                            checkout.CheckoutDate.ToShortDateString(), checkout.DueDate.ToShortDateString(),
                            daysLeft == 0 ? "Due today" : "Due in " + daysLeft + " day(s)"
                        });
                    }
                }
            }

            var upcoming = new List<string[]>();
            foreach (Reservation reservation in InMemoryStore.Reservations
                .Where(item => (item.Status == ReservationStatus.Pending || item.Status == ReservationStatus.Approved) && item.PickupDate.Date >= today)
                .OrderBy(item => item.PickupDate))
            {
                int daysAway = (reservation.PickupDate.Date - today).Days;
                upcoming.Add(new[]
                {
                    "Upcoming", BorrowerName(reservation.BorrowerId), EquipmentLabel(reservation.EquipmentId),
                    reservation.PickupDate.ToShortDateString(), reservation.ReturnDate.ToShortDateString(),
                    (daysAway == 0 ? "Pickup today" : "Pickup in " + daysAway + " day(s)") + " - " + reservation.Status
                });
            }

            table.Rows.AddRange(overdue);
            table.Rows.AddRange(active);
            table.Rows.AddRange(upcoming);
            table.Summary = overdue.Count + " overdue  |  " + active.Count + " active  |  " + upcoming.Count + " upcoming reservation(s)";
            return table;
        }

        // ------------------------------------------------------------------ 5-6 usage

        private static IEnumerable<KeyValuePair<Checkout, CheckoutItem>> AllCheckoutLines()
        {
            foreach (Checkout checkout in InMemoryStore.Checkouts)
                foreach (CheckoutItem line in checkout.Items)
                    yield return new KeyValuePair<Checkout, CheckoutItem>(checkout, line);
        }

        private static ReportTable UtilizationReport()
        {
            const int windowDays = 30;
            var table = new ReportTable
            {
                Title = "Equipment utilization (last 30 days)",
                Headers = new[] { "Asset tag", "Equipment", "Category", "Times checked out", "Days out (30 days)", "Utilization", "Status" },
                Weights = new float[] { 90, 190, 110, 110, 120, 90, 110 },
                NumericColumns = new[] { 3, 4, 5 },
                EmptyMessage = "No equipment has been added yet."
            };

            DateTime today = DateTime.Today;
            DateTime windowStart = today.AddDays(-(windowDays - 1));
            var rows = new List<Tuple<double, string, string[]>>();
            foreach (Equipment item in InMemoryStore.Equipment.Where(e => e.Status != EquipmentStatus.Retired))
            {
                var lines = AllCheckoutLines().Where(pair => pair.Value.EquipmentId == item.EquipmentId).ToList();
                int daysOut = 0;
                foreach (var pair in lines)
                {
                    DateTime start = pair.Key.CheckoutDate.Date > windowStart ? pair.Key.CheckoutDate.Date : windowStart;
                    DateTime returned = (pair.Key.ActualReturnDate ?? today).Date;
                    DateTime end = returned < today ? returned : today;
                    if (end >= start)
                        daysOut += (end - start).Days + 1;
                }
                daysOut = Math.Min(daysOut, windowDays);
                double utilization = daysOut * 100.0 / windowDays;
                rows.Add(Tuple.Create(utilization, item.Name ?? string.Empty, new[]
                {
                    item.AssetTag, item.Name, item.Category, Number(lines.Count), Number(daysOut), Percent(utilization), SpaceOut(item.Status.ToString())
                }));
            }

            foreach (var row in rows.OrderByDescending(r => r.Item1).ThenBy(r => r.Item2, StringComparer.OrdinalIgnoreCase))
                table.Rows.Add(row.Item3);
            int inUse = rows.Count(r => r.Item1 > 0);
            table.Summary = inUse + " of " + rows.Count + " item(s) were out on loan in the last " + windowDays + " days";
            return table;
        }

        private static ReportTable MostBorrowedReport()
        {
            var table = new ReportTable
            {
                Title = "Most frequently borrowed items",
                Headers = new[] { "Rank", "Asset tag", "Equipment", "Category", "Times borrowed", "Last borrowed" },
                Weights = new float[] { 60, 100, 220, 130, 110, 110 },
                NumericColumns = new[] { 0, 4 },
                EmptyMessage = "No checkouts have been recorded yet."
            };

            var ranked = AllCheckoutLines()
                .GroupBy(pair => pair.Value.EquipmentId)
                .Select(group => new
                {
                    Equipment = FindEquipment(group.Key),
                    Count = group.Count(),
                    Last = group.Max(pair => pair.Key.CheckoutDate)
                })
                .Where(entry => entry.Equipment != null)
                .OrderByDescending(entry => entry.Count)
                .ThenByDescending(entry => entry.Last)
                .Take(10)
                .ToList();

            int rank = 1;
            foreach (var entry in ranked)
            {
                table.Rows.Add(new[]
                {
                    Number(rank++), entry.Equipment.AssetTag, entry.Equipment.Name, entry.Equipment.Category,
                    Number(entry.Count), entry.Last.ToShortDateString()
                });
            }
            table.Summary = ranked.Count == 0 ? "No borrowing history yet" : "Top " + ranked.Count + " item(s) by number of checkouts";
            return table;
        }

        // ------------------------------------------------------------------ 7-8 maintenance

        private static ReportTable MaintenanceScheduleReport()
        {
            var table = new ReportTable
            {
                Title = "Maintenance schedule",
                Headers = new[] { "Asset tag", "Equipment", "Issue", "Technician", "Scheduled", "Status", "Timing" },
                Weights = new float[] { 80, 150, 220, 110, 90, 100, 90 },
                EmptyMessage = "No open maintenance work orders."
            };

            DateTime today = DateTime.Today;
            var open = InMemoryStore.MaintenanceRequests
                .Where(item => item.Status == MaintenanceStatus.Reported || item.Status == MaintenanceStatus.Scheduled || item.Status == MaintenanceStatus.InProgress)
                .OrderBy(item => item.ScheduledDate.HasValue ? 0 : 1)
                .ThenBy(item => item.ScheduledDate ?? DateTime.MaxValue)
                .ThenBy(item => item.ReportedAt)
                .ToList();

            int dueThisWeek = 0;
            foreach (MaintenanceRequest request in open)
            {
                string timing;
                if (!request.ScheduledDate.HasValue)
                    timing = "Unscheduled";
                else if (request.ScheduledDate.Value.Date < today)
                    timing = "Past due";
                else if (request.ScheduledDate.Value.Date <= today.AddDays(7))
                {
                    timing = "This week";
                    dueThisWeek++;
                }
                else
                    timing = "Later";

                Equipment item = FindEquipment(request.EquipmentId);
                table.Rows.Add(new[]
                {
                    item == null ? "-" : item.AssetTag,
                    item == null ? "Unknown equipment" : item.Name,
                    request.IssueDescription ?? string.Empty,
                    string.IsNullOrWhiteSpace(request.AssignedTechnician) ? "-" : request.AssignedTechnician,
                    Date(request.ScheduledDate),
                    SpaceOut(request.Status.ToString()),
                    timing
                });
            }
            table.Summary = open.Count + " open work order(s)  |  " + dueThisWeek + " due this week";
            return table;
        }

        private static ReportTable RepairHistoryReport()
        {
            var table = new ReportTable
            {
                Title = "Repair history and maintenance costs",
                Headers = new[] { "Reported", "Asset tag", "Equipment", "Issue", "Work performed", "Status", "Completed", "Cost" },
                Weights = new float[] { 80, 80, 140, 170, 170, 90, 85, 80 },
                NumericColumns = new[] { 7 },
                EmptyMessage = "No maintenance work orders have been recorded yet."
            };

            List<MaintenanceRequest> history = InMemoryStore.MaintenanceRequests.OrderByDescending(item => item.ReportedAt).ToList();
            foreach (MaintenanceRequest request in history)
            {
                Equipment item = FindEquipment(request.EquipmentId);
                table.Rows.Add(new[]
                {
                    request.ReportedAt.ToShortDateString(),
                    item == null ? "-" : item.AssetTag,
                    item == null ? "Unknown equipment" : item.Name,
                    request.IssueDescription ?? string.Empty,
                    string.IsNullOrWhiteSpace(request.WorkPerformed) ? "-" : request.WorkPerformed,
                    SpaceOut(request.Status.ToString()),
                    Date(request.CompletedDate),
                    request.Cost.ToString("N2", CultureInfo.CurrentCulture)
                });
            }

            decimal total = history.Where(item => item.Status != MaintenanceStatus.Cancelled).Sum(item => item.Cost);
            if (history.Count > 0)
            {
                table.Rows.Add(new[] { "Total", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, total.ToString("N2", CultureInfo.CurrentCulture) });
            }
            table.Summary = history.Count + " work order(s)  |  Total cost (excluding cancelled): " + total.ToString("N2", CultureInfo.CurrentCulture);
            return table;
        }

        // ------------------------------------------------------------------ export

        private static string CsvCell(string value)
        {
            value = value ?? string.Empty;
            // Stop spreadsheet programs from running text that starts like a formula.
            if (value.Length > 0 && (value[0] == '=' || value[0] == '+' || value[0] == '@'))
                value = "'" + value;
            bool quote = value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0;
            value = value.Replace("\"", "\"\"");
            return quote ? "\"" + value + "\"" : value;
        }

        private static string FileSafe(string value)
        {
            foreach (char invalid in Path.GetInvalidFileNameChars())
                value = value.Replace(invalid, '_');
            return value.Replace(' ', '_');
        }

        private bool HasReportData()
        {
            if (current != null && current.Rows.Count > 0)
                return true;
            MessageBox.Show("This report has no data yet.", "Nothing to export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private void ExportCsv(object sender, EventArgs e)
        {
            if (!HasReportData())
                return;

            using (var dialog = new SaveFileDialog
            {
                Title = "Export report",
                Filter = "CSV file (*.csv)|*.csv",
                FileName = FileSafe(current.Title) + "_" + DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".csv"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    var builder = new StringBuilder();
                    builder.AppendLine(string.Join(",", current.Headers.Select(CsvCell)));
                    foreach (string[] row in current.Rows)
                        builder.AppendLine(string.Join(",", row.Select(CsvCell)));
                    File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Report exported to:\n" + dialog.FileName, "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("The report could not be exported: " + ex.Message, "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ------------------------------------------------------------------ print

        private void PrintReport(object sender, EventArgs e)
        {
            if (!HasReportData())
                return;

            try
            {
                using (var document = new PrintDocument())
                using (var preview = new PrintPreviewDialog())
                {
                    document.DocumentName = "EquipTrack - " + current.Title;
                    document.DefaultPageSettings.Landscape = true;
                    document.BeginPrint += (s, args) => { printRowIndex = 0; printPageNumber = 0; };
                    document.PrintPage += PrintPage;
                    preview.Document = document;
                    preview.StartPosition = FormStartPosition.CenterParent;
                    preview.Size = new Size(1000, 720);
                    preview.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("The report could not be printed: " + ex.Message, "Print failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle area = e.MarginBounds;
            printPageNumber++;

            using (var titleFont = new Font("Segoe UI", 15F, FontStyle.Bold))
            using (var smallFont = new Font("Segoe UI", 8.5F))
            using (var headFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (var cellFont = new Font("Segoe UI", 8.5F))
            using (var left = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center })
            using (var right = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Far })
            using (var linePen = new Pen(Color.FromArgb(200, 205, 220)))
            using (var headBrush = new SolidBrush(Color.FromArgb(239, 235, 250)))
            {
                int y = area.Top;
                g.DrawString("EquipTrack - " + current.Title, titleFont, Brushes.Black, area.Left, y);
                y += (int)titleFont.GetHeight(g) + 2;
                g.DrawString("Generated " + DateTime.Now.ToString("g", CultureInfo.CurrentCulture) + "   |   " + current.Summary, smallFont, Brushes.DimGray, area.Left, y);
                y += (int)smallFont.GetHeight(g) + 12;

                float totalWeight = current.Weights.Sum();
                int count = current.Headers.Length;
                var widths = new int[count];
                for (int i = 0; i < count; i++)
                    widths[i] = (int)(area.Width * current.Weights[i] / totalWeight);

                const int rowHeight = 24;
                int x = area.Left;
                g.FillRectangle(headBrush, area.Left, y, area.Width, rowHeight);
                for (int i = 0; i < count; i++)
                {
                    var cell = new Rectangle(x + 4, y, widths[i] - 8, rowHeight);
                    g.DrawString(current.Headers[i], headFont, Brushes.Black, cell, current.NumericColumns.Contains(i) ? right : left);
                    x += widths[i];
                }
                y += rowHeight;
                g.DrawLine(linePen, area.Left, y, area.Right, y);

                while (printRowIndex < current.Rows.Count && y + rowHeight <= area.Bottom - 24)
                {
                    string[] row = current.Rows[printRowIndex];
                    Font font = row[0] == "Total" ? headFont : cellFont;
                    x = area.Left;
                    for (int i = 0; i < count; i++)
                    {
                        var cell = new Rectangle(x + 4, y, widths[i] - 8, rowHeight);
                        g.DrawString(row[i], font, Brushes.Black, cell, current.NumericColumns.Contains(i) ? right : left);
                        x += widths[i];
                    }
                    y += rowHeight;
                    g.DrawLine(linePen, area.Left, y, area.Right, y);
                    printRowIndex++;
                }

                g.DrawString("Page " + printPageNumber, smallFont, Brushes.DimGray, area.Right - 50, area.Bottom);
            }

            e.HasMorePages = printRowIndex < current.Rows.Count;
        }
    }
}
