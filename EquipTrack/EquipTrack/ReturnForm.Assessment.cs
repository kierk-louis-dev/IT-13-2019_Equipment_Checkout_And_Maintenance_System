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
        private readonly Button btnMarkAll = ActionButton("btnMarkAll", "Mark All as Returned", 456, 230, 210);
        private readonly Button btnClear = ActionButton("btnClear", "Clear Form", 958, 706, 140);
        private CheckoutOption[] options;
        private bool filtering;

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
            cmbActive.TextUpdate += FilterCheckouts;
            cmbActive.SelectedIndexChanged += (s, e) =>
            {
                if (!filtering && cmbActive.SelectedItem is CheckoutOption option)
                    ShowCheckout(option.Checkout);
            };
            cmbActive.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                var match = cmbActive.SelectedItem as CheckoutOption ??
                    options.FirstOrDefault(o => o.Checkout.CheckoutId.ToString() == cmbActive.Text.Trim().TrimStart('#'));
                if (match == null && cmbActive.Items.Count == 1) match = (CheckoutOption)cmbActive.Items[0];
                if (match == null) return;
                cmbActive.DroppedDown = false;
                cmbActive.SelectedItem = match;
                ShowCheckout(match.Checkout);
            };
        }

        private void LoadOptions()
        {
            var people = WorkflowData.Borrowers.GetAll().ToDictionary(b => b.BorrowerId);
            var assets = WorkflowData.Equipment.GetAll().ToDictionary(a => a.EquipmentId);
            options = manager.ActiveCheckouts().Select(c =>
            {
                people.TryGetValue(c.BorrowerId, out var b);
                var labels = c.Items.Select(i => assets.TryGetValue(i.EquipmentId, out var a)
                    ? a.AssetTag + " " + a.Name : "#" + i.EquipmentId);
                return new CheckoutOption(c, $"#{c.CheckoutId}   {b?.BorrowerCode}   {b?.FullName}   |   " +
                    string.Join(", ", labels) + $"   |   Due {c.DueDate:MMM d, yyyy}");
            }).ToArray();
            cmbActive.Items.Clear();
            cmbActive.Items.AddRange(options);
            cmbActive.Text = string.Empty;
            if (options.Length == 0) lblActiveInfo.Text = "No active checkouts.";
        }

        private void FilterCheckouts(object sender, EventArgs e)
        {
            string query = cmbActive.Text;
            int caret = cmbActive.SelectionStart;
            if (selectedCheckout != null) ClearAssessment();
            var words = query.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            var matches = options.Where(o => words.All(word =>
                o.Text.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)).ToArray();
            filtering = true;
            try
            {
                // Close the list while it still has items (see CheckoutForm.FilterOptions).
                if (matches.Length == 0) cmbActive.DroppedDown = false;
                cmbActive.Items.Clear();
                cmbActive.Items.AddRange(matches);
                if (matches.Length > 0) cmbActive.DroppedDown = true;
                cmbActive.Text = query;
                cmbActive.Select(caret, 0);
            }
            finally { filtering = false; }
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
            txtDifferences.Text = $"Equipment returned   {returned}/{units}     Damaged   {damaged}\r\n" +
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
                summary.Add($"Unit {line.UnitNumber}  {item?.AssetTag}  {item?.Name}   —   " +
                    (line.StillOut ? "Still on loan" : line.NewStatus == EquipmentStatus.UnderMaintenance ? "Under Maintenance" : line.NewStatus.ToString()));
            }
            if (txtIssueNotes.TextLength > 0) summary.Add("Notes: " + txtIssueNotes.Text);
            if (photoPath != null) summary.Add("Photo: " + System.IO.Path.GetFileName(photoPath));
            return ShowReturnText("Confirm Equipment Return", string.Join(Environment.NewLine, summary), true);
        }
    }
}