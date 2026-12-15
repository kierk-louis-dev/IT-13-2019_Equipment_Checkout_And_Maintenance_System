using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    internal sealed class PurchaseForm : Form
    {
        private readonly IList<Equipment> catalog = new EquipmentManager().GetAll();
        private readonly Panel lookup = new Panel(), entry = new Panel();
        private readonly TextBox search = new TextBox { PlaceholderText = "Search by name, category, brand, model or asset tag" };
        private readonly DataGridView grid = new DataGridView();
        private readonly TextBox tag = new TextBox { ReadOnly = true }, title = new TextBox { MaxLength = 150 },
            brand = new TextBox { MaxLength = 100 }, model = new TextBox { MaxLength = 100 };
        private readonly TextBox supplier = new TextBox { MaxLength = 150 }, receipt = new TextBox { MaxLength = 100 },
            serials = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, MaxLength = 1020000,
                PlaceholderText = "Optional • paste one serial per line" };
        private readonly ComboBox category = new ComboBox(), room = new ComboBox();
        private readonly NumericUpDown qty = new NumericUpDown { Minimum = 1, Maximum = 10000, Value = 1 },
            price = new NumericUpDown { DecimalPlaces = 2, Maximum = 100000000, ThousandsSeparator = true };
        private readonly DateTimePicker purchased = new DateTimePicker { MaxDate = DateTime.Today },
            expiry = new DateTimePicker { ShowCheckBox = true, Checked = false };
        private readonly Label summary = new Label(), heading = new Label();
        private Equipment existing;
        internal int SavedId { get; private set; }

        internal PurchaseForm()
        {
            Text = "Add equipment";
            Font = new Font("Segoe UI", 9);
            BackColor = Color.White;
            ClientSize = new Size(750, 610);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            lookup.Dock = entry.Dock = DockStyle.Fill;
            Controls.AddRange(new Control[] { lookup, entry });
            entry.Visible = false;
            Put(lookup, new Label { Text = "Find an existing model", Font = new Font(Font.FontFamily, 14, FontStyle.Bold) }, 22, 18, 690, 32);
            Put(lookup, search, 24, 65, 702, 28);
            Dialogs.StyleGrid(grid);
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            foreach (var column in new[] { "Asset tag", "Equipment", "Category", "Brand", "Model", "Qty" })
                grid.Columns.Add(column, column);
            grid.Columns[1].FillWeight = 175;
            grid.Columns[5].FillWeight = 48;
            Put(lookup, grid, 24, 108, 702, 390);
            var hint = new Label();
            Put(lookup, hint, 24, 510, 702, 26);
            Button use = ActionButton(lookup, "Use selected equipment", 507, 550, 219, true, () => Open(grid.CurrentRow?.Tag as Equipment));
            ActionButton(lookup, "Register new equipment", 24, 550, 220, false, () => Open(null));
            void Filter()
            {
                grid.Rows.Clear();
                foreach (var item in AcquisitionManager.Search(catalog, search.Text).OrderBy(e => e.Name))
                {
                    int i = grid.Rows.Add(item.AssetTag, item.Name, item.Category, item.Brand, item.Model, item.Quantity);
                    grid.Rows[i].Tag = item;
                }
                use.Enabled = grid.Rows.Count > 0;
                hint.Text = use.Enabled ? "Choose the matching model for another purchase. Register a new one if none match."
                    : "No matching equipment. Try another search or register a new model.";
            }
            search.TextChanged += (s, e) => Filter();
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) use.PerformClick(); };
            search.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && grid.Rows.Count == 1) { e.SuppressKeyPress = true; use.PerformClick(); }
                if (e.KeyCode == Keys.Escape) { e.SuppressKeyPress = true; search.Clear(); }
            };
            Filter();
            Shown += (s, e) => search.Focus();

            heading.Font = new Font(Font.FontFamily, 13, FontStyle.Bold);
            Put(entry, heading, 24, 14, 700, 32);
            Field("Category", category, 24, 57, 220);
            Field("Automatic asset tag", tag, 264, 57, 180);
            Field("Equipment name *", title, 464, 57, 262);
            Field("Brand", brand, 24, 122, 220);
            Field("Model", model, 264, 122, 180);
            Field("Storage location", room, 464, 122, 262);
            foreach (var box in new[] { category, room })
            {
                box.DropDownStyle = ComboBoxStyle.DropDownList;
                box.DisplayMember = "Name";
                box.BindingContext = new BindingContext();
            }
            category.ValueMember = "EquipmentCategoryId";
            room.ValueMember = "LocationId";
            category.SelectedIndexChanged += (s, e) => Preview();
            Field("Quantity purchased", qty, 24, 200, 220);
            Field("Purchase date", purchased, 264, 200, 216);
            Field("Warranty expiry (optional)", expiry, 500, 200, 226);
            Field("Purchase price per unit (₱)", price, 24, 269, 220);
            Field("Supplier / store", supplier, 264, 269, 216);
            Field("Receipt or reference", receipt, 500, 269, 226);
            Field("Serial numbers (optional)", serials, 24, 337, 702, 87);
            Put(entry, summary, 24, 462, 702, 70);
            summary.ForeColor = Color.FromArgb(74, 53, 158);
            summary.Font = new Font(Font, FontStyle.Bold);
            qty.ValueChanged += (s, e) => Preview();
            price.ValueChanged += (s, e) => Preview();
            ActionButton(entry, "Back to search", 24, 550, 152, false, () =>
            {
                entry.Visible = false;
                lookup.Visible = true;
                search.Focus();
            });
            ActionButton(entry, "Add equipment", 536, 550, 190, true, SavePurchase);
        }

        private static void Put(Control parent, Control control, int x, int y, int w, int h)
        {
            control.SetBounds(x, y, w, h);
            parent.Controls.Add(control);
        }

        private void Field(string label, Control input, int x, int y, int width, int height = 26)
        {
            Put(entry, new Label { Text = label }, x, y, width, 20);
            input.AccessibleName = label;
            Put(entry, input, x, y + 22, width, height);
        }

        private static Button ActionButton(Control parent, string text, int x, int y, int width, bool primary, Action action)
        {
            var purple = Color.FromArgb(91, 67, 181);
            var button = new Button { Text = text, FlatStyle = FlatStyle.Flat,
                BackColor = primary ? purple : Color.White, ForeColor = primary ? Color.White : purple };
            button.Click += (s, e) => action();
            Put(parent, button, x, y, width, 36);
            return button;
        }

        private void Open(Equipment item)
        {
            existing = item;
            lookup.Visible = false;
            entry.Visible = true;
            heading.Text = item == null ? "Register a new model and its first purchase" : "Record an additional purchase";
            category.DataSource = new EquipmentCategoryManager().GetSelectable(item?.CategoryId ?? 0);
            room.DataSource = new LocationManager().GetSelectable(item?.LocationId ?? 0);
            if (item != null)
            {
                category.SelectedValue = item.CategoryId;
                room.SelectedValue = item.LocationId;
            }
            title.Text = item?.Name ?? "";
            brand.Text = item?.Brand ?? "";
            model.Text = item?.Model ?? "";
            title.ReadOnly = brand.ReadOnly = model.ReadOnly = item != null;
            category.Enabled = room.Enabled = item == null;
            Preview();
            if (item == null) title.Focus(); else qty.Focus();
        }

        private void Preview()
        {
            tag.Text = existing?.AssetTag ?? (category.SelectedItem is EquipmentCategory c ? AcquisitionManager.NextTag(catalog, c.Name) : "");
            summary.Text = $"Purchase total   ₱{price.Value * qty.Value:N2}       Stock   {existing?.Quantity ?? 0} → {(existing?.Quantity ?? 0) + qty.Value}" +
                Environment.NewLine + (existing == null ? "The asset tag is assigned when saved." :
                "New units join this storage location. Use Transfer to move the whole group.");
        }

        private void SavePurchase()
        {
            if (category.SelectedItem == null || room.SelectedItem == null)
            {
                MessageBox.Show(this, "Choose an active category and storage location.", "Purchase details");
                return;
            }
            var candidate = new Equipment { EquipmentId = existing?.EquipmentId ?? 0,
                CategoryId = category.SelectedValue as int? ?? 0, LocationId = room.SelectedValue as int? ?? 0,
                Name = title.Text.Trim(), Brand = brand.Text.Trim(), Model = model.Text.Trim() };
            bool separate = false;
            if (existing == null)
            {
                var match = AcquisitionManager.Similar(new EquipmentManager().GetAll(), candidate);
                if (match != null)
                {
                    var answer = MessageBox.Show(this, $"{match.AssetTag} • {match.Name} • {match.Brand} {match.Model} ({match.Quantity} units)" +
                        "\n\nUse this existing record?\nYes — review the existing model\nNo — register separately\nCancel — keep editing",
                        "Similar equipment found", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button3);
                    if (answer == DialogResult.Cancel) return;
                    if (answer == DialogResult.Yes)
                    {
                        if (match.Status == EquipmentStatus.Retired || match.Status == EquipmentStatus.Lost)
                            MessageBox.Show(this, "This record is lost or retired. Register the new purchase separately.");
                        else Open(match);
                        return;
                    }
                    separate = true;
                }
            }
            var batch = new Acquisition { Quantity = (int)qty.Value, PurchaseDate = purchased.Value.Date,
                WarrantyExpiry = expiry.Checked ? expiry.Value.Date : (DateTime?)null,
                UnitCost = price.Value, Supplier = supplier.Text.Trim(), Receipt = receipt.Text.Trim(),
                Serials = serials.Lines.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray() };
            if (!AcquisitionManager.Receive(candidate, batch, separate, out string error))
            {
                MessageBox.Show(this, error, "Purchase not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SavedId = batch.EquipmentId;
            DialogResult = DialogResult.OK;
        }
    }
}
