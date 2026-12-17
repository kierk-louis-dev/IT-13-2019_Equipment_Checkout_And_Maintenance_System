using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class ReturnForm
    {
        private readonly DataGridView historyGrid = new DataGridView();
        private readonly TextBox historySearch = new TextBox();
        private readonly Label historyCount = new Label();
        private readonly DateTimePicker fromDate = HistoryDate("fromDate");
        private readonly DateTimePicker toDate = HistoryDate("toDate");
        private readonly ComboBox conditionFilter = new ComboBox { Name = "conditionFilter", DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox timingFilter = new ComboBox { Name = "timingFilter", DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button details = ActionButton("btnDetails", "View Details", 16, 617, 146);
        private readonly Button photo = ActionButton("btnViewPhoto", "View Photo", 174, 617, 146);
        private readonly Button reprint = ActionButton("btnReprint", "Reprint Receipt", 332, 617, 164);
        private readonly Button export = ActionButton("btnExportHistory", "Export CSV", 850, 617, 152);
        private ReturnRecord SelectedReturn => historyGrid.CurrentRow?.Tag as ReturnRecord;

        private static DateTimePicker HistoryDate(string name) => new DateTimePicker {
            Name = name, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };

        private void InitializeReturnHistory()
        {
            var toggle = new Button
            {
                Name = "btnReturnHistory", Text = "Return History", Bounds = new Rectangle(840, 20, 142, 34),
                FlatStyle = FlatStyle.Flat, Font = btnOverdue.Font, Cursor = Cursors.Hand,
                BackColor = btnOverdue.ForeColor, ForeColor = Color.White
            };
            toggle.FlatAppearance.BorderSize = 0;
            var panel = new Panel
            {
                Name = "pnlReturnHistory", Bounds = new Rectangle(236, 76, 1018, 664),
                BackColor = Color.White, Visible = false
            };
            historySearch.Name = "txtHistorySearch";
            historySearch.AccessibleName = "Search return history";
            historySearch.PlaceholderText = "Search borrower, checkout ID, equipment or condition";
            historySearch.SetBounds(16, 16, 450, 26);
            historyCount.SetBounds(810, 15, 192, 26);
            conditionFilter.SetBounds(478, 16, 160, 26);
            timingFilter.SetBounds(650, 16, 156, 26);
            conditionFilter.Items.Add("All conditions");
            conditionFilter.Items.AddRange(Enum.GetNames(typeof(EquipmentCondition)));
            timingFilter.Items.AddRange(new object[] { "All returns", "On time", "Overdue" });
            conditionFilter.SelectedIndex = timingFilter.SelectedIndex = 0;
            fromDate.SetBounds(70, 55, 165, 25);
            toDate.SetBounds(280, 55, 165, 25);
            var reset = ActionButton("btnResetHistory", "Reset Filters", 478, 51, 160);
            panel.Controls.AddRange(new Control[] {
                new Label { Text = "From", Location = new Point(16, 58), AutoSize = true },
                new Label { Text = "To", Location = new Point(249, 58), AutoSize = true },
                conditionFilter, timingFilter, fromDate, toDate, reset, details, photo, reprint, export });
            reset.Click += (s, e) => ResetFilters();
            conditionFilter.SelectedIndexChanged += (s, e) => FilterHistory();
            timingFilter.SelectedIndexChanged += (s, e) => FilterHistory();
            fromDate.ValueChanged += (s, e) => FilterHistory();
            toDate.ValueChanged += (s, e) => FilterHistory();
            details.Click += (s, e) => { if (SelectedReturn != null) ShowReturnText("Return Details", ReturnReceipt.Text(SelectedReturn), false); };
            photo.Click += (s, e) => ViewPhoto(SelectedReturn?.PhotoPath);
            reprint.Click += (s, e) => PrintReceipt(SelectedReturn);
            export.Click += (s, e) => ExportHistory();
            historyGrid.SelectionChanged += (s, e) => UpdateHistoryButtons();
            historyGrid.CurrentCellChanged += (s, e) => UpdateHistoryButtons();
            historyCount.TextAlign = ContentAlignment.MiddleRight;
            historyGrid.Name = "dgvReturnHistory";
            historyGrid.AccessibleName = "Return history";
            historyGrid.SetBounds(16, 96, 986, 506);
            historyGrid.ReadOnly = true;
            historyGrid.AllowUserToAddRows = historyGrid.AllowUserToDeleteRows = false;
            historyGrid.MultiSelect = historyGrid.RowHeadersVisible = false;
            historyGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            historyGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            historyGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            historyGrid.DefaultCellStyle.Padding = new Padding(4);
            historyGrid.BackgroundColor = Color.White;
            historyGrid.GridColor = Color.FromArgb(221, 225, 235);
            historyGrid.EnableHeadersVisualStyles = false;
            historyGrid.ColumnHeadersDefaultCellStyle = dgvChecklist.ColumnHeadersDefaultCellStyle.Clone();
            historyGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252);
            string[] columns = { "Checkout", "Borrower ID", "Borrower", "Equipment", "Qty", "Return date", "Condition", "Timing", "Received by", "Receipt" };
            int[] widths = { 76, 92, 135, 175, 45, 104, 94, 80, 120, 65 };
            for (int i = 0; i < columns.Length; i++)
                historyGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = columns[i], FillWeight = widths[i] });
            historyGrid.Columns[5].DefaultCellStyle.Format = "MMM d, yyyy";
            panel.Controls.AddRange(new Control[] { historySearch, historyCount, historyGrid });
            Controls.AddRange(new Control[] { toggle, panel });

            string assessmentTitle = lblTitle.Text;
            historySearch.TextChanged += (sender, args) => FilterHistory();
            toggle.Click += (sender, args) =>
            {
                bool opening = !panel.Visible;
                if (opening)
                {
                    ResetFilters();
                    LoadReturnHistory();
                }
                foreach (Control control in new Control[] { pnlActive, pnlReturnDate, pnlChecklist, pnlIssue, btnRecordReturn, btnClear })
                    control.Visible = !opening;
                panel.Visible = opening;
                lblTitle.Text = opening ? "Return History" : assessmentTitle;
                toggle.Text = opening ? "Back to Returns" : "Return History";
                if (opening) historySearch.Focus();
            };
        }

        private void LoadReturnHistory()
        {
            var users = WorkflowData.Users.GetAll().ToDictionary(u => u.UserId, u => u.FullName);
            var checkouts = WorkflowData.Checkouts.GetAll().ToDictionary(c => c.CheckoutId);
            var borrowers = WorkflowData.Borrowers.GetAll().ToDictionary(b => b.BorrowerId);
            var equipment = WorkflowData.Equipment.GetAll().ToDictionary(e => e.EquipmentId);
            historyGrid.Rows.Clear();
            foreach (var record in WorkflowData.Returns.GetAll().OrderByDescending(r => r.ReturnedAt)
                .ThenByDescending(r => r.ReturnRecordId))
            {
                if (!checkouts.TryGetValue(record.CheckoutId, out var checkout)) continue;
                borrowers.TryGetValue(checkout.BorrowerId, out var borrower);
                foreach (var item in checkout.Items.Where(i => record.Items.Count == 0 || record.Items.Any(a => a.EquipmentId == i.EquipmentId)))
                foreach (var assessment in record.Items.Where(a => a.EquipmentId == item.EquipmentId).DefaultIfEmpty())
                {
                    bool numbered = assessment?.UnitNumber > 0;
                    string condition = assessment == null
                        ? record.ReturnedCondition + (checkout.Items.Count > 1 ? " (overall)" : "")
                        : assessment.Missing ? "Missing" : assessment.ConditionAtReturn.ToString();
                    string label = equipment.TryGetValue(item.EquipmentId, out var asset)
                        ? asset.AssetTag + " - " + asset.Name : "Equipment #" + item.EquipmentId;
                    label += " • " + UnitTracking.Labels(asset?.AssetTag, item.StockNumbers(assessment?.UnitNumber ?? 0));
                    int index = historyGrid.Rows.Add(record.CheckoutId, borrower?.BorrowerCode ?? "#" + checkout.BorrowerId,
                        borrower != null ? BorrowerManager.FormatNameForDisplay(borrower.FullName) : "Unknown", label, numbered ? 1 : item.Quantity, record.ReturnedAt, condition,
                        record.ReturnedAt.Date > checkout.DueDate.Date ? "Overdue" : "On time",
                        users.TryGetValue(record.ReceivedByUserId ?? 0, out var receiver) ? receiver : "Not recorded",
                        record.ReturnRecordId);
                    var row = historyGrid.Rows[index];
                    row.Tag = record;
                }
            }
            FilterHistory();
        }

        private void ResetFilters()
        {
            historySearch.Clear();
            fromDate.Checked = toDate.Checked = false;
            conditionFilter.SelectedIndex = timingFilter.SelectedIndex = 0;
            FilterHistory();
        }

        private void UpdateHistoryButtons()
        {
            details.Enabled = reprint.Enabled = SelectedReturn != null;
            photo.Enabled = !string.IsNullOrWhiteSpace(SelectedReturn?.PhotoPath);
        }

        private void FilterHistory()
        {
            var words = historySearch.Text.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            int count = 0;
            historyGrid.CurrentCell = null;
            foreach (DataGridViewRow row in historyGrid.Rows)
            {
                var date = ((ReturnRecord)row.Tag).ReturnedAt.Date;
                string text = string.Join(" ", row.Cells.Cast<DataGridViewCell>().Select(c => c.FormattedValue));
                row.Visible = (!fromDate.Checked || date >= fromDate.Value.Date)
                    && (!toDate.Checked || date <= toDate.Value.Date)
                    && (conditionFilter.SelectedIndex == 0 || row.Cells[6].Value.ToString().StartsWith(conditionFilter.Text))
                    && (timingFilter.SelectedIndex == 0 || row.Cells[7].Value.ToString() == timingFilter.Text)
                    && words.All(word => text.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0);
                if (row.Visible) count++;
            }
            historyCount.Text = fromDate.Checked && toDate.Checked && fromDate.Value.Date > toDate.Value.Date
                ? "Check date range" : count == 0 ? "No matching returns" : count + (count == 1 ? " entry" : " entries");
            export.Enabled = count > 0;
            if (count > 0) historyGrid.CurrentCell = historyGrid.Rows.Cast<DataGridViewRow>().First(r => r.Visible).Cells[0];
            UpdateHistoryButtons();
        }

        private static string CsvCell(object value)
        {
            string text = Convert.ToString(value);
            if ("=+-@".Contains(text.TrimStart().FirstOrDefault())) text = "'" + text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        private string HistoryCsv()
        {
            var csv = new StringBuilder();
            csv.AppendLine(string.Join(",", historyGrid.Columns.Cast<DataGridViewColumn>().Select(c => CsvCell(c.HeaderText))));
            foreach (DataGridViewRow row in historyGrid.Rows)
                if (row.Visible)
                    csv.AppendLine(string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => CsvCell(c.FormattedValue))));
            return csv.ToString();
        }

        private void ExportHistory()
        {
            using (var save = new SaveFileDialog { Filter = "CSV files|*.csv", FileName = "Return-history.csv" })
            {
                if (save.ShowDialog(this) != DialogResult.OK) return;
                try { File.WriteAllText(save.FileName, HistoryCsv(), new UTF8Encoding(true)); }
                catch (Exception ex) { Warn(ex.Message, "Export failed"); }
            }
        }

        private bool ShowReturnText(string title, string text, bool confirm)
        {
            using (var dialog = new Form { Text = title, StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(610, 490), MinimumSize = new Size(460, 360), ShowInTaskbar = false })
            {
                var content = new TextBox { Text = text, Multiline = true, ReadOnly = true, BackColor = Color.White,
                    ScrollBars = ScrollBars.Vertical, Font = new Font("Segoe UI", 10F), Bounds = new Rectangle(14, 14, 582, 414),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom };
                var close = ActionButton("btnClose", confirm ? "Cancel" : "Close", confirm ? 280 : 456, 444, 140);
                close.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                close.DialogResult = DialogResult.Cancel;
                dialog.Controls.AddRange(new Control[] { content, close });
                dialog.CancelButton = close;
                if (confirm)
                {
                    var accept = ActionButton("btnConfirmReturn", "Confirm Return", 434, 444, 162);
                    accept.Anchor = close.Anchor;
                    accept.BackColor = btnRecordReturn.BackColor;
                    accept.ForeColor = Color.White;
                    accept.DialogResult = DialogResult.OK;
                    dialog.Controls.Add(accept);
                }
                dialog.ActiveControl = close;
                return dialog.ShowDialog(this) == DialogResult.OK;
            }
        }

        private void ViewPhoto(string path)
        {
            if (!File.Exists(path)) { Warn("The saved photo is unavailable on this computer.", "Return photo"); return; }
            try
            {
                using (var image = Image.FromFile(path))
                using (var viewer = new Form { Text = "Return Photo", Width = 780, Height = 560,
                    StartPosition = FormStartPosition.CenterParent })
                {
                    viewer.Controls.Add(new PictureBox { Image = image, SizeMode = PictureBoxSizeMode.Zoom, Dock = DockStyle.Fill });
                    viewer.ShowDialog(this);
                }
            }
            catch (Exception ex) { Warn(ex.Message, "Cannot open photo"); }
        }

        private void PrintReceipt(ReturnRecord record)
        {
            if (record == null) return;
            try
            {
                using (var document = ReturnReceipt.Create(record))
                using (var preview = new PrintPreviewDialog { Document = document, Width = 900, Height = 700 })
                    preview.ShowDialog(this);
            }
            catch (Exception ex) { Warn(ex.Message, "Cannot print receipt"); }
        }
    }
}
