using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class CheckoutForm
    {
        private readonly RadioButton walkIn = new RadioButton { Text = "Walk-in checkout", Checked = true };
        private readonly RadioButton fromReservation = new RadioButton { Text = "From reservation" };
        private readonly TextBox search = new TextBox { Name = "txtSearch", PlaceholderText = "Search asset tag or equipment name" };
        private readonly ComboBox categories = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly CheckBox availableOnly = new CheckBox { Text = "Available only", Checked = true };
        private readonly DataGridView inventory = new DataGridView();
        private readonly ReservationManager bookings = new ReservationManager();
        private Dictionary<int, EquipmentAvailability> stock = new Dictionary<int, EquipmentAvailability>();
        private bool eligibleBorrower;

        private void InitializeInventory()
        {
            var active = Controls["pnlActive"];
            active.SetBounds(236, 110, 1018, 646);
            activeGrid.Height = 578;
            var draft = new Panel { Bounds = active.Bounds };
            Controls.Add(draft);
            draft.Controls.AddRange(new Control[] { pnlBorrower, pnlCheckoutDetails, pnlEquipment,
                pnlItems, btnPrintSlip, btnCancel, btnConfirm });
            var create = new Button { Text = "New Checkout", FlatStyle = FlatStyle.Flat };
            var loans = new Button { Text = "Active Checkouts", FlatStyle = FlatStyle.Flat };
            Controls.AddRange(new Control[] { create, loans });
            create.SetBounds(236, 65, 155, 34);
            loans.SetBounds(391, 65, 180, 34);
            void SwitchPage(bool issuing)
            {
                active.Visible = !issuing;
                draft.Visible = issuing;
                create.BackColor = loans.ForeColor = issuing ? btnConfirm.BackColor : Color.White;
                loans.BackColor = create.ForeColor = issuing ? Color.White : btnConfirm.BackColor;
                if (issuing) RefreshStock();
                else RefreshActiveCheckouts(SelectedActiveId);
            }
            create.Click += (s, e) => SwitchPage(true);
            loans.Click += (s, e) => SwitchPage(false);

            pnlBorrower.SetBounds(0, 0, 501, 140);
            pnlCheckoutDetails.SetBounds(511, 0, 507, 140);
            walkIn.SetBounds(20, 7, 164, 26);
            fromReservation.SetBounds(190, 7, 180, 26);
            pnlBorrower.Controls.AddRange(new Control[] { walkIn, fromReservation });
            lblBorrowerId.Top = 43;
            txtBorrower.Top = 65;
            btnPickBorrower.Top = 64;
            lblBName.Top = 100;
            lblCheckoutDate.Top = lblDueDate.Top = 10;
            dtpCheckoutDate.Top = dtpDueDate.Top = 32;
            dtpCheckoutDate.MaxDate = DateTime.Today;
            dtpDueDate.MinDate = DateTime.Today;
            lblReservation.Location = new Point(20, 72);
            txtReservation.SetBounds(20, 94, 355, 24);
            btnBrowseReservation.SetBounds(383, 92, 102, 28);
            lblReservation.Visible = txtReservation.Visible = btnBrowseReservation.Visible = false;
            fromReservation.CheckedChanged += (s, e) =>
            {
                bool reserved = fromReservation.Checked;
                lblReservation.Visible = txtReservation.Visible = btnBrowseReservation.Visible = reserved;
                txtBorrower.Enabled = btnPickBorrower.Enabled = !reserved;
                if (reserved) LoadReservations();
                if (reservationId.HasValue || reserved)
                {
                    ForgetBorrower();
                    ResetBorrowerSearch();
                    dgvItems.Rows.Clear();
                }
                RefreshStock();
            };

            pnlEquipment.SetBounds(0, 150, 1018, 258);
            search.SetBounds(20, 14, 340, 24);
            categories.SetBounds(374, 14, 220, 24);
            categories.AccessibleName = "Equipment category";
            categories.Items.Add("All categories");
            categories.Items.AddRange(WorkflowData.Categories.GetAll().Select(c => c.Name).OrderBy(n => n).ToArray());
            categories.SelectedIndex = 0;
            availableOnly.SetBounds(612, 12, 145, 26);
            lblItemHint.Location = new Point(20, 232);
            inventory.SetBounds(20, 48, 978, 176);
            inventory.AccessibleName = "Equipment availability for selected dates";
            inventory.AllowUserToAddRows = inventory.AllowUserToDeleteRows = inventory.RowHeadersVisible = false;
            inventory.ReadOnly = true;
            inventory.MultiSelect = false;
            inventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            inventory.BackgroundColor = Color.White;
            inventory.GridColor = dgvItems.GridColor;
            inventory.EnableHeadersVisualStyles = false;
            inventory.ColumnHeadersDefaultCellStyle = dgvItems.ColumnHeadersDefaultCellStyle.Clone();
            inventory.DefaultCellStyle = dgvItems.DefaultCellStyle.Clone();
            inventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            string[] headers = { "Asset tag", "Equipment", "Total", "Available", "Borrowed", "Reserved", "Maintenance", "Status" };
            int[] widths = { 93, 204, 54, 85, 85, 84, 109, 140 };
            for (int i = 0; i < headers.Length; i++)
                inventory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = headers[i], FillWeight = widths[i],
                    SortMode = DataGridViewColumnSortMode.NotSortable });
            inventory.Columns.Add(new DataGridViewButtonColumn { HeaderText = "Action", FillWeight = 74 });
            pnlEquipment.Controls.AddRange(new Control[] { search, categories, availableOnly, inventory });
            inventory.CellContentClick += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != 8) return;
                var row = inventory.Rows[e.RowIndex];
                if (row.Cells[8] is DataGridViewButtonCell)
                {
                    var item = (EquipmentAvailability)row.Tag;
                    AddRow(item.Equipment, 1);
                    RenderStock();
                }
            };

            pnlItems.SetBounds(0, 418, 1018, 182);
            pnlItems.Controls.Add(btnRemoveItem);
            btnRemoveItem.Location = new Point(868, 6);
            dgvItems.SetBounds(20, 43, 978, 125);
            btnPrintSlip.Location = new Point(0, 614);
            btnCancel.Location = new Point(782, 614);
            btnConfirm.Location = new Point(878, 614);
            dgvItems.CellEndEdit += (s, e) =>
            {
                if (e.ColumnIndex != colQuantity.Index) return;
                var row = dgvItems.Rows[e.RowIndex];
                var cell = row.Cells[e.ColumnIndex];
                if (stock.TryGetValue((int)row.Tag, out var item) && item.FreeUnits > 0)
                {
                    int.TryParse(Convert.ToString(cell.Value), out int requested);
                    if (requested < 1 || requested > item.FreeUnits)
                    {
                        cell.Value = Math.Clamp(requested, 1, item.FreeUnits).ToString();
                        Warn($"Quantity adjusted to {cell.Value}. Enter 1 to {item.FreeUnits} units for these dates.", "Quantity");
                    }
                }
                RenderStock();
            };
            dgvItems.SelectionChanged += (s, e) => btnRemoveItem.Enabled =
                dgvItems.CurrentRow != null && (!reservationId.HasValue || dgvItems.CurrentRow.Index != 0);
            search.TextChanged += (s, e) => RenderStock();
            categories.SelectedIndexChanged += (s, e) => RenderStock();
            availableOnly.CheckedChanged += (s, e) => RenderStock();
            dtpCheckoutDate.ValueChanged += (s, e) => RefreshStock();
            dtpDueDate.ValueChanged += (s, e) => RefreshStock();
            Activated += (s, e) => RefreshStock();
            SwitchPage(true);
        }

        private void RefreshStock()
        {
            stock = bookings.Search(null, null, dtpCheckoutDate.Value, dtpDueDate.Value, 1, true,
                reservationId ?? 0).ToDictionary(result => result.Equipment.EquipmentId);
            RenderStock();
        }

        private void RenderStock()
        {
            var selected = new Dictionary<int, int>();
            bool valid = true;
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                int id = (int)row.Tag;
                int.TryParse(Convert.ToString(row.Cells[colQuantity.Index].Value), out int count);
                selected[id] = count;
                bool enough = stock.TryGetValue(id, out var result) && count > 0 && count <= result.FreeUnits;
                row.DefaultCellStyle.ForeColor = enough ? Color.Empty : Color.Firebrick;
                valid &= enough;
            }
            btnConfirm.Enabled = eligibleBorrower && selected.Count > 0 && valid &&
                (!fromReservation.Checked || reservationId.HasValue);
            lblItems.Text = $"Selected equipment  ({selected.Count})     •     {selected.Values.Sum(n => (long)n)} units" +
                (valid ? "" : "     Reduce or remove the highlighted quantities for these dates.");
            lblItems.ForeColor = valid ? lblTitle.ForeColor : Color.Firebrick;
            int first = inventory.FirstDisplayedScrollingRowIndex;
            inventory.Rows.Clear();
            foreach (var result in stock.Values)
            {
                var item = result.Equipment;
                if (categories.SelectedIndex > 0 && item.Category != categories.Text) continue;
                if ((item.AssetTag + " " + item.Name).IndexOf(search.Text.Trim(), StringComparison.OrdinalIgnoreCase) < 0) continue;
                bool listed = selected.TryGetValue(item.EquipmentId, out int quantity);
                int left = Math.Max(0, result.FreeUnits - quantity);
                if (availableOnly.Checked && left == 0) continue;
                string status = listed ? "Selected" : left > 0 ? "Available" :
                    result.Maintenance >= item.Quantity ? "Maintenance" :
                    result.Borrowed >= item.Quantity ? "Borrowed" :
                    result.Reserved >= item.Quantity ? "Reserved" : "Fully allocated";
                bool add = left > 0 && !listed && (!fromReservation.Checked || reservationId.HasValue);
                int index = inventory.Rows.Add(item.AssetTag, item.Name, item.Quantity, left, result.Borrowed,
                    result.Reserved, result.Maintenance, status, "Add");
                var row = inventory.Rows[index];
                row.Tag = result;
                row.Cells[7].Style.ForeColor = left > 0 ? Color.DarkGreen : Color.Firebrick;
                row.Cells[7].ToolTipText = result.Reason;
                if (!add) row.Cells[8] = new DataGridViewTextBoxCell { Value = listed ? "In list" : "—" };
            }
            if (first > 0 && first < inventory.Rows.Count) inventory.FirstDisplayedScrollingRowIndex = first;
            lblItemHint.Text = fromReservation.Checked && !reservationId.HasValue ? "Choose a confirmed reservation due for pickup today." :
                inventory.Rows.Count == 0 ? "No matches. Try another search or clear Available only to see unavailable stock." :
                "Available excludes selected units. Edit Qty below to issue more. Borrowed and reserved counts reflect the busiest day.";
        }
    }
}
