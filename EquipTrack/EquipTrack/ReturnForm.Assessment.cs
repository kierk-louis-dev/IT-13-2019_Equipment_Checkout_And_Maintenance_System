using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class ReturnForm
    {
        private readonly Button btnMarkAll = ActionButton("btnMarkAll", "Mark unchecked accessories returned", 386, 230, 280);
        private readonly Button btnClear = ActionButton("btnClear", "Clear Form", 958, 706, 140);
        private readonly Panel picker = new Panel { BackColor = Color.White, Bounds = new Rectangle(0, 0, 678, 482) };
        private readonly DataGridView outstanding = new DataGridView();
        private readonly Label pickupCount = new Label { Bounds = new Rectangle(14, 12, 640, 23) };
        private CheckoutOption[] options;

        private void ShowPicker(bool choosing)
        {
            foreach (Control child in pnlChecklist.Controls)
                child.Visible = child == picker ? choosing : !choosing;
            pnlIssue.Enabled = pnlReturnDate.Enabled = !choosing;
        }

        private void InitializePicker()
        {
            Dialogs.StyleGrid(outstanding);
            outstanding.Name = "dgvOutstanding";
            outstanding.SetBounds(14, 40, 650, 425);
            outstanding.AccessibleName = "Outstanding checkouts";
            outstanding.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            outstanding.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            outstanding.Columns.Add("Loan", "Checkout");
            outstanding.Columns.Add("Person", "Borrower");
            outstanding.Columns.Add("Assets", "Equipment");
            outstanding.Columns.Add("Due", "Due date");
            outstanding.Columns.Add(new DataGridViewButtonColumn { HeaderText = "Action", Text = "Assess", UseColumnTextForButtonValue = true });
            outstanding.Columns[1].FillWeight = 180;
            outstanding.Columns[2].FillWeight = 230;
            void Assess(int index)
            {
                if (index >= 0 && outstanding.Rows[index].Tag is CheckoutOption chosen) SelectCheckout(chosen);
            }
            outstanding.CellContentClick += (s, e) => { if (e.ColumnIndex == 4) Assess(e.RowIndex); };
            outstanding.CellDoubleClick += (s, e) => Assess(e.RowIndex);
            outstanding.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                Assess(outstanding.CurrentCell?.RowIndex ?? -1);
            };
            picker.Controls.AddRange(new Control[] { pickupCount, outstanding });
            pnlChecklist.Controls.Add(picker);
            picker.BringToFront();
        }

        private void ListOutstanding(IEnumerable<CheckoutOption> matches)
        {
            outstanding.Rows.Clear();
            foreach (var option in matches.OrderBy(o => o.Checkout.DueDate))
            {
                var loan = option.Checkout;
                bool late = loan.DueDate.Date < DateTime.Today;
                int i = outstanding.Rows.Add("#" + loan.CheckoutId, option.Person, option.Assets,
                    loan.DueDate.ToString("MMM d, yyyy") + (late ? " • Overdue" : ""));
                outstanding.Rows[i].Tag = option;
                if (late) outstanding.Rows[i].Cells[3].Style.ForeColor = Color.Firebrick;
            }
            pickupCount.Text = outstanding.Rows.Count == 0 ? "No outstanding checkouts match." :
                $"Outstanding checkouts ({outstanding.Rows.Count})     Select Assess to inspect the returned items.";
        }

        private static Button ActionButton(string name, string text, int x, int y, int width)
        {
            var button = new Button
            {
                Name = name,
                Text = text,
                Bounds = new Rectangle(x, y, width, 30),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(91, 67, 181),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            return button;
        }

        private void InitializeAssessment()
        {
            pnlChecklist.Controls.Add(btnMarkAll);
            Controls.Add(btnClear);
            InitializePicker();
            lblCL.Width = 650;
            lblCL.Text = "Inspect each unit. Use Still out for a later return, or Missing for a lost unit.";
            txtAccessory.PlaceholderText = "Accessory or component name";
            txtIssueNotes.PlaceholderText = "Describe any damage or missing parts";
            dgvChecklist.Columns["StillOut"].ToolTipText = "Leave this unit on the active loan.";
            colMissing.ToolTipText = "Record this unit as lost.";
            colStatus.ToolTipText = "Calculated from the inspection. Review when accessories are missing.";
            dgvChecklist.AutoSizeRowsMode = dgvAccessories.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            colItem.DefaultCellStyle.WrapMode = colAccItem.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colStatus.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            btnClear.Click += (s, e) => ResetForm();
            btnMarkAll.Click += (s, e) =>
            {
                dgvAccessories.EndEdit();
                syncing = true;
                foreach (DataGridViewRow row in dgvAccessories.Rows)
                {
                    var result = row.Cells[colAccResult.Index];
                    if (!result.ReadOnly && string.IsNullOrEmpty(Convert.ToString(result.Value)))
                        result.Value = "Returned";
                }
                syncing = false;
                UpdateSummary();
            };
            activeSuggestions = new TypeaheadBox<CheckoutOption>(txtActive,
                () => options ?? new CheckoutOption[0],
                SuggestionText,
                o => o.Text,
                SelectCheckout,
                () =>
                {
                    // Typed text that was not picked from the suggestions: the table below stays filtered,
                    // but a finished selection keeps its own label.
                    if (selectedCheckout != null)
                    {
                        var current = options.FirstOrDefault(o => o.Checkout.CheckoutId == selectedCheckout.CheckoutId);
                        if (current != null) SetActiveText(SelectedText(current));
                    }
                });
            txtActive.TextChanged += FilterCheckouts;
            btnPickActive.Click += (s, e) => PickCheckout();
            txtActive.KeyDown += (s, e) =>
            {
                if (e.Handled || e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                string typed = txtActive.Text.Trim().TrimStart('#');
                var match = options.FirstOrDefault(o => o.Checkout.CheckoutId.ToString() == typed);
                if (match == null)
                {
                    var found = MatchingCheckouts();
                    if (found.Length == 1) match = found[0];
                }
                if (match != null) SelectCheckout(match);
            };
        }

        private TypeaheadBox<CheckoutOption> activeSuggestions;
        private bool settingActiveText;

        private static string SelectedText(CheckoutOption o) => $"#{o.Checkout.CheckoutId}   {o.Person}";

        // Suggestions show only the checkout ID and borrower; the search still covers equipment and asset tags.
        private static string SuggestionText(CheckoutOption o) => SelectedText(o);

        // Sets the box text without treating it as the user typing (which would clear the assessment).
        private void SetActiveText(string text)
        {
            settingActiveText = true;
            try
            {
                if (activeSuggestions != null) activeSuggestions.SetText(text);
                else txtActive.Text = text;
            }
            finally { settingActiveText = false; }
        }

        private void SelectCheckout(CheckoutOption option)
        {
            if (option == null) return;
            SetActiveText(SelectedText(option));
            ShowCheckout(option.Checkout);
        }

        // Pop-up table of active checkouts: type to filter, double-click or Enter to pick.
        private void PickCheckout()
        {
            if (options == null || options.Length == 0)
            {
                MessageBox.Show(this, "There are no active checkouts.", "Select Checkout",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var chosen = SearchPicker.Pick(this, "Select Checkout",
                "Search by checkout ID, borrower, equipment or asset tag:",
                options.OrderBy(o => o.Checkout.DueDate).ToList(),
                o => o.Text,
                txtActive.Text.Trim().TrimStart('#'),
                new SearchPicker.Column<CheckoutOption>("Checkout", 75, o => "#" + o.Checkout.CheckoutId),
                new SearchPicker.Column<CheckoutOption>("Borrower", 190, o => o.Person),
                new SearchPicker.Column<CheckoutOption>("Equipment", 300, o => o.Assets),
                new SearchPicker.Column<CheckoutOption>("Due date", 120, o => o.Checkout.DueDate.ToString("MMM d, yyyy")));
            if (chosen != null) SelectCheckout(chosen);
        }

        private CheckoutOption[] MatchingCheckouts()
        {
            var words = txtActive.Text.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            return (options ?? new CheckoutOption[0]).Where(o => words.All(word =>
                o.Text.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)).ToArray();
        }

        private void LoadOptions()
        {
            var people = WorkflowData.Borrowers.GetAll().ToDictionary(b => b.BorrowerId);
            var assets = WorkflowData.Equipment.GetAll().ToDictionary(a => a.EquipmentId);
            options = manager.ActiveCheckouts().Select(c =>
            {
                people.TryGetValue(c.BorrowerId, out var b);
                var labels = c.Items.Select(i => assets.TryGetValue(i.EquipmentId, out var a)
                    ? UnitTracking.Labels(a.AssetTag, i.StockNumbers()) + " " + a.Name : "#" + i.EquipmentId);
                string person = $"{b?.BorrowerCode}   {(b != null ? BorrowerManager.FormatNameForDisplay(b.FullName) : string.Empty)}";
                string items = string.Join(", ", labels);
                return new CheckoutOption(c, $"#{c.CheckoutId}   {person}   |   {items}   |   Due {c.DueDate:MMM d, yyyy}")
                    { Person = person, Assets = items };
            }).ToArray();
            ListOutstanding(options);
            SetActiveText(string.Empty);
            if (options.Length == 0) lblActiveInfo.Text = "No active checkouts.";
        }

        // Typing narrows the outstanding-checkouts table and clears any assessment in progress.
        private void FilterCheckouts(object sender, EventArgs e)
        {
            if (settingActiveText) return;
            if (selectedCheckout != null) ClearAssessment();
            var matches = MatchingCheckouts();
            ListOutstanding(matches);
            lblActiveInfo.Text = matches.Length == 0 ? "No matching checkouts." : "Select a checkout to assess.";
        }

        private void RefreshAssessment()
        {
            var details = new List<string>();
            var assigned = new HashSet<int>();
            var deferred = new HashSet<int>(dgvChecklist.Rows.Cast<DataGridViewRow>()
                .Where(row => Convert.ToBoolean(row.Cells["StillOut"].Value))
                .Select(row => ((CheckoutItem)row.Tag).EquipmentId));
            int units = 0, returned = 0, damaged = 0, issued = 0, received = 0, missingParts = 0;
            bool uncheckedParts = false;
            syncing = true;
            try
            {
                foreach (DataGridViewRow part in dgvAccessories.Rows)
                {
                    if (!(part.Tag is int key) || !deferred.Contains(key)) continue;
                    part.Cells[colAccResult.Index].ReadOnly = true;
                    part.Cells[colAccResult.Index].Style.BackColor = Color.WhiteSmoke;
                }
                foreach (DataGridViewRow row in dgvChecklist.Rows)
                {
                    var item = (CheckoutItem)row.Tag;
                    string name = Convert.ToString(row.Cells[colItem.Index].Value);
                    bool stillOut = Convert.ToBoolean(row.Cells["StillOut"].Value);
                    row.Cells[colMissing.Index].ReadOnly = stillOut;
                    if (stillOut)
                    {
                        row.Cells[colMissing.Index].Value = false;
                        row.Cells[colBack.Index].ReadOnly = true;
                        var next = (DataGridViewComboBoxCell)row.Cells[colStatus.Index];
                        next.ReadOnly = true;
                        next.Value = null;
                        details.Add(name + "   Still on loan");
                        continue;
                    }
                    bool missing = Convert.ToBoolean(row.Cells[colMissing.Index].Value);
                    var condition = (EquipmentCondition)row.Cells[colBack.Index].Value;
                    bool broken = condition == EquipmentCondition.Damaged;
                    units++;
                    if (!missing) returned++;
                    if (!missing && broken) damaged++;
                    row.Cells[colBack.Index].ReadOnly = missing;
                    row.Cells[colBack.Index].Style.BackColor = missing || condition > item.ConditionAtCheckout
                        ? Color.MistyRose : Color.White;
                    details.Add(name + "   " + item.ConditionAtCheckout + " → " + (missing ? "Missing" : condition.ToString()));
                    bool missingPart = false;
                    if (!deferred.Contains(item.EquipmentId) && !assigned.Contains(item.EquipmentId))
                        foreach (DataGridViewRow part in dgvAccessories.Rows)
                        {
                            if (!(part.Tag is int id) || id != item.EquipmentId) continue;
                            var cell = part.Cells[colAccResult.Index];
                            cell.ReadOnly = missing;
                            cell.Style.BackColor = missing ? Color.WhiteSmoke : Color.White;
                            if (missing) continue;
                            string result = Convert.ToString(cell.Value);
                            if (result == "Not issued") continue;
                            issued++;
                            if (result == "Returned") received++;
                            else if (result == "Missing")
                            {
                                missingParts++;
                                missingPart = true;
                                details.Add("Missing: " + part.Cells[colAccName.Index].Value);
                            }
                            else uncheckedParts = true;
                        }
                    if (!missing) assigned.Add(item.EquipmentId);
                    var status = (DataGridViewComboBoxCell)row.Cells[colStatus.Index];
                    bool optionalService = missingPart && !missing && !broken;
                    status.ReadOnly = !optionalService;
                    status.DisplayStyle = optionalService ? DataGridViewComboBoxDisplayStyle.DropDownButton
                        : DataGridViewComboBoxDisplayStyle.Nothing;
                    if (optionalService)
                    {
                        if (status.Items.Contains("Lost") || status.Value == null)
                        {
                            status.Value = "Available";
                            status.Items.Remove("Lost");
                        }
                        details.Add("Choose Available or Under Maintenance in Next status.");
                    }
                    else
                    {
                        if (!status.Items.Contains("Lost")) status.Items.Add("Lost");
                        status.Value = missing ? "Lost" : broken ? "Under Maintenance" : "Available";
                    }
                }
            }
            finally { syncing = false; }
            btnMarkAll.Enabled = uncheckedParts;
            btnRecordReturn.Enabled = units > 0 && !uncheckedParts;
            var date = dtpReturnDate.Value.Date;
            int late = (date - selectedCheckout.DueDate.Date).Days;
            decimal penalty = manager.Penalty(selectedCheckout, date, out int chargeable);
            chipOverdue.Text = late > 0 ? $"Overdue by {late} day(s)" : late < 0 ? "On time"
                : date == DateTime.Today ? "Due today" : "On due date";
            chipOverdue.BackColor = ColorTranslator.FromHtml(late > 0 ? "#FEE2E2" : late == 0 ? "#FEF3C7" : "#D1FAE5");
            chipOverdue.ForeColor = ColorTranslator.FromHtml(late > 0 ? "#991B1B" : late == 0 ? "#854D0E" : "#065F46");
            lblPenalty.Text = $"Estimated penalty   ₱{penalty:N2}" +
                Environment.NewLine + $"Chargeable days after grace period   {chargeable}";
            if (deferred.Count > 0)
            {
                lblPenalty.Text = "Partial return. Penalty assessed at final return.";
                details.Add("Check shared accessories when the last unit of that item comes back.");
            }
            txtDifferences.Text = $"Returned   {returned}     Damaged   {damaged}\r\nLost   {units - returned}     Still on loan   {dgvChecklist.Rows.Count - units}\r\n" +
                $"Accessories returned   {received}/{issued}     Missing   {missingParts}\r\n" +
                $"Unchecked accessories   {issued - received - missingParts}\r\nOverdue days   {Math.Max(0, late)}\r\n\r\n" +
                string.Join(Environment.NewLine, details);
        }

        private bool ConfirmAssessment(DateTime date, IList<ReturnLine> lines)
        {
            var summary = new List<string> { lblActiveInfo.Text, $"Return date: {date:MMM d, yyyy}",
                chipOverdue.Text, lblPenalty.Text, "", txtDifferences.Text, "", "Equipment assessment" };
            var assets = lines.Select(x => x.EquipmentId).Distinct().ToDictionary(id => id, id => WorkflowData.Equipment.GetById(id));
            foreach (var line in lines)
            {
                var item = assets[line.EquipmentId];
                var issued = selectedCheckout.Items.Single(i => i.EquipmentId == line.EquipmentId);
                summary.Add($"{UnitTracking.Labels(item?.AssetTag, issued.StockNumbers(line.UnitNumber))}  {item?.Name}   —   " +
                    (line.StillOut ? "Still on loan" : line.NewStatus == EquipmentStatus.UnderMaintenance ? "Under Maintenance" : line.NewStatus.ToString()));
            }
            if (txtIssueNotes.TextLength > 0) summary.Add("Notes: " + txtIssueNotes.Text);
            if (photoPath != null) summary.Add("Photo: " + System.IO.Path.GetFileName(photoPath));
            return ShowReturnText("Confirm Equipment Return", string.Join(Environment.NewLine, summary), true);
        }
    }
}