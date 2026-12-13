using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class EquipmentForm : Form
    {
        private readonly EquipmentManager equipmentManager = new EquipmentManager();
        private int? selectedEquipmentId;

        public EquipmentForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            RefreshFilterOptions();
            dgvEquipment.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Qty", ReadOnly = true, FillWeight = 45 });
            txtSearch.TextChanged += FilterChanged;
            cmbCategory.SelectedIndexChanged += FilterChanged;
            cmbLocation.SelectedIndexChanged += FilterChanged;
            cmbStatus.SelectedIndexChanged += FilterChanged;
            dgvEquipment.CellClick += EquipmentSelected;
            btnAddEquipment.Click += (sender, args) => OpenEquipmentEditor(null);
            btnEditItem.Click += EditSelectedEquipment;
            btnStockAdjust.Click += AdjustStock;
            btnRetire.Click += RetireEquipment;
            btnTransfer.Click += TransferEquipment;
            btnWriteOff.Click += WriteOffEquipment;
            btnCategories.Click += (sender, args) => FormNavigation.Navigate(this, "Categories");
            btnLocations.Click += (sender, args) => FormNavigation.Navigate(this, "Locations");
            VisibleChanged += (sender, args) =>
            {
                if (!Visible) return;
                RefreshFilterOptions();
                LoadEquipment();
            };
            btnItemHistory.Click += ShowItemHistory;
            LoadEquipment();
            FormNavigation.Wire(this);
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            LoadEquipment();
        }

        private void LoadEquipment()
        {
            string search = txtSearch.Text.Trim();
            string category = cmbCategory.SelectedItem == null ? "All" : cmbCategory.SelectedItem.ToString();
            string location = cmbLocation.SelectedItem == null ? "All" : cmbLocation.SelectedItem.ToString();
            string statusText = cmbStatus.SelectedItem == null ? "All" : cmbStatus.SelectedItem.ToString();

            EquipmentStatus parsed;
            EquipmentStatus? status = Enum.TryParse(statusText.Replace(" ", string.Empty), true, out parsed) ? parsed : (EquipmentStatus?)null;
            var items = equipmentManager.Search(search,
                category.StartsWith("All ", StringComparison.OrdinalIgnoreCase) || category == "All" ? null : category,
                location.StartsWith("All ", StringComparison.OrdinalIgnoreCase) || location == "All" ? null : location, status);

            dgvEquipment.Rows.Clear();
            foreach (Equipment item in items)
            {
                int rowIndex = dgvEquipment.Rows.Add(item.AssetTag, item.Name, item.Category, item.StorageLocation, item.Status.ToString(), item.Quantity);
                dgvEquipment.Rows[rowIndex].Tag = item.EquipmentId;
                DataGridViewCellStyle statusStyle = dgvEquipment.Rows[rowIndex].Cells[4].Style;
                statusStyle.ForeColor = GetStatusColor(item.Status);
                statusStyle.SelectionForeColor = statusStyle.ForeColor;
            }

            if (selectedEquipmentId.HasValue && !items.Any(item => item.EquipmentId == selectedEquipmentId.Value))
                selectedEquipmentId = null;
        }

        private void RefreshFilterOptions()
        {
            string currentCategory = cmbCategory.SelectedItem?.ToString();
            string currentLocation = cmbLocation.SelectedItem?.ToString();
            string currentStatus = cmbStatus.SelectedItem?.ToString();

            cmbCategory.BeginUpdate();
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All categories");
            foreach (EquipmentCategory category in new EquipmentCategoryManager().GetAll())
                cmbCategory.Items.Add(category.Name);
            cmbCategory.SelectedItem = cmbCategory.Items.Contains(currentCategory) ? currentCategory : "All categories";
            cmbCategory.EndUpdate();

            cmbLocation.BeginUpdate();
            cmbLocation.Items.Clear();
            cmbLocation.Items.Add("All locations");
            foreach (Location location in new LocationManager().GetAll())
                cmbLocation.Items.Add(location.Name);
            cmbLocation.SelectedItem = cmbLocation.Items.Contains(currentLocation) ? currentLocation : "All locations";
            cmbLocation.EndUpdate();

            cmbStatus.BeginUpdate();
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("All statuses");
            foreach (string status in Enum.GetNames(typeof(EquipmentStatus)).Select(item => item == "CheckedOut" ? "Checked Out" : item == "UnderMaintenance" ? "Under Maintenance" : item))
                cmbStatus.Items.Add(status);
            cmbStatus.SelectedItem = cmbStatus.Items.Contains(currentStatus) ? currentStatus : "All statuses";
            cmbStatus.EndUpdate();
        }

        private static Color GetStatusColor(EquipmentStatus status)
        {
            switch (status)
            {
                case EquipmentStatus.Available: return Color.FromArgb(6, 95, 70);
                case EquipmentStatus.Reserved: return Color.FromArgb(91, 67, 181);
                case EquipmentStatus.CheckedOut: return Color.FromArgb(30, 64, 175);
                case EquipmentStatus.UnderMaintenance: return Color.FromArgb(146, 64, 14);
                case EquipmentStatus.Lost: return Color.FromArgb(153, 27, 27);
                default: return Color.FromArgb(32, 37, 54);
            }
        }

        private void EquipmentSelected(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvEquipment.Rows.Count)
                return;

            object idValue = dgvEquipment.Rows[e.RowIndex].Tag;
            if (!(idValue is int))
                return;
            selectedEquipmentId = (int)idValue;
            ShowEquipmentDetails(equipmentManager.GetById(selectedEquipmentId.Value));
        }

        private Equipment GetSelectedEquipment()
        {
            if (!selectedEquipmentId.HasValue)
            {
                MessageBox.Show("Select an equipment row first.", "No equipment selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return equipmentManager.GetById(selectedEquipmentId.Value);
        }

        private void EditSelectedEquipment(object sender, EventArgs e)
        {
            Equipment item = GetSelectedEquipment();
            if (item != null)
                OpenEquipmentEditor(item);
        }

        private void ShowEquipmentDetails(Equipment item)
        {
            if (item == null)
                return;
            lblItemName.Text = item.Name;
            txtDAssettag.Text = item.AssetTag;
            txtDSerialnumber.Text = item.SerialNumber ?? "Not assigned";
            txtDBrandandmodel.Text = string.Format("{0} {1}", item.Brand, item.Model).Trim();
            txtDPurchasedate.Text = item.PurchaseDate.HasValue ? item.PurchaseDate.Value.ToShortDateString() : "Not recorded";
            txtDWarrantyexpiry.Text = item.WarrantyExpiry.HasValue ? item.WarrantyExpiry.Value.ToShortDateString() : "Not recorded";
            txtDStoragelocation.Text = item.StorageLocation;
            txtDCondition.Text = item.Condition.ToString();
        }

        private void OpenEquipmentEditor(Equipment selected)
        {
            bool isNew = selected == null;
            var edited = selected == null ? new Equipment() : CopyEquipment(selected);
            using (var dialog = new Form
            {
                Text = isNew ? "Add equipment" : "Edit equipment",
                ClientSize = new Size(620, 640),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                Font = new Font("Segoe UI", 9F),
                BackColor = ColorTranslator.FromHtml("#F5F6FA")
            })
            {
                var assetTag = AddTextField(dialog, "Asset tag *", 20, 18, 270, edited.AssetTag);
                var name = AddTextField(dialog, "Name *", 320, 18, 280, edited.Name);
                var category = AddChoiceField(dialog, "Category *", 20, 94, 270, new EquipmentCategoryManager().GetSelectable(edited.CategoryId), "EquipmentCategoryId", edited.CategoryId);
                var location = AddChoiceField(dialog, isNew ? "Storage location *" : "Storage location (use Transfer)", 320, 94, 280, new LocationManager().GetSelectable(edited.LocationId), "LocationId", edited.LocationId);
                location.Enabled = isNew;
                var brand = AddTextField(dialog, "Brand", 20, 170, 270, edited.Brand);
                var model = AddTextField(dialog, "Model", 320, 170, 280, edited.Model);
                var serial = AddTextField(dialog, "Serial number", 20, 246, 270, edited.SerialNumber);
                var quantityLabel = new Label { Text = isNew ? "Quantity *" : "Quantity (use Stock adjustment)", Location = new Point(320, 246), AutoSize = true };
                var quantity = new NumericUpDown { Location = new Point(320, 268), Size = new Size(280, 28), Minimum = 1, Maximum = 10000, Value = Math.Max(1, edited.Quantity), Enabled = isNew };
                var purchaseLabel = new Label { Text = "Purchase date", Location = new Point(20, 310), AutoSize = true };
                var purchaseDate = new DateTimePicker { Location = new Point(20, 332), Size = new Size(270, 28), ShowCheckBox = true, Value = edited.PurchaseDate ?? DateTime.Today, Checked = edited.PurchaseDate.HasValue };
                var warrantyLabel = new Label { Text = "Warranty expiry", Location = new Point(320, 310), AutoSize = true };
                var warrantyDate = new DateTimePicker { Location = new Point(320, 332), Size = new Size(280, 28), ShowCheckBox = true, Value = edited.WarrantyExpiry ?? DateTime.Today, Checked = edited.WarrantyExpiry.HasValue };
                var descriptionLabel = new Label { Text = "Description", Location = new Point(20, 372), AutoSize = true };
                var description = new TextBox { Location = new Point(20, 394), Size = new Size(580, 48), Multiline = true, MaxLength = 500, Text = edited.Description ?? string.Empty };
                var conditionLabel = new Label { Text = "Condition", Location = new Point(20, 452), AutoSize = true };
                var condition = new ComboBox { Location = new Point(20, 474), Size = new Size(270, 28), DropDownStyle = ComboBoxStyle.DropDownList };
                foreach (EquipmentCondition value in Enum.GetValues(typeof(EquipmentCondition)))
                    condition.Items.Add(value);
                condition.SelectedItem = edited.Condition;
                var costLabel = new Label { Text = "Cost", Location = new Point(320, 452), AutoSize = true };
                var cost = new NumericUpDown { Location = new Point(320, 474), Size = new Size(280, 28), Maximum = 100000000, DecimalPlaces = 2, Value = Math.Max(0, edited.Cost) };
                var reasonLabel = new Label { Text = isNew ? "Acquisition reason or reference *" : "Reason (required if the condition changes)", Location = new Point(20, 514), AutoSize = true };
                var reason = new TextBox { Location = new Point(20, 536), Size = new Size(580, 28), MaxLength = 300 };
                var cancel = new Button { Text = "Cancel", Location = new Point(390, 588), Size = new Size(85, 34), DialogResult = DialogResult.Cancel };
                var save = new Button { Text = "Save equipment", Location = new Point(490, 588), Size = new Size(110, 34), FlatStyle = FlatStyle.Flat, BackColor = ColorTranslator.FromHtml("#5B43B5"), ForeColor = Color.White, UseVisualStyleBackColor = false };

                save.Click += (sender, args) =>
                {
                    edited.AssetTag = assetTag.Text;
                    edited.Name = name.Text;
                    edited.CategoryId = category.SelectedValue is int ? (int)category.SelectedValue : 0;
                    edited.LocationId = location.SelectedValue is int ? (int)location.SelectedValue : 0;
                    edited.Condition = (EquipmentCondition)condition.SelectedItem;
                    edited.Cost = cost.Value;
                    edited.Brand = brand.Text;
                    edited.Model = model.Text;
                    edited.SerialNumber = serial.Text;
                    edited.Quantity = (int)quantity.Value;
                    edited.PurchaseDate = purchaseDate.Checked ? purchaseDate.Value.Date : (DateTime?)null;
                    edited.WarrantyExpiry = warrantyDate.Checked ? warrantyDate.Value.Date : (DateTime?)null;
                    edited.Description = description.Text.Trim();
                    string error;
                    if (!equipmentManager.SaveEquipment(edited, isNew, reason.Text, out error))
                    {
                        MessageBox.Show(error, "Equipment not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    selectedEquipmentId = edited.EquipmentId;
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };

                dialog.Controls.AddRange(new Control[] { quantityLabel, quantity, purchaseLabel, purchaseDate, warrantyLabel, warrantyDate, descriptionLabel, description, conditionLabel, condition, costLabel, cost, reasonLabel, reason, cancel, save });
                dialog.CancelButton = cancel;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshFilterOptions();
                    LoadEquipment();
                    ShowEquipmentDetails(edited);
                }
            }
        }

        private static TextBox AddTextField(Form form, string labelText, int x, int y, int width, string value)
        {
            var label = new Label { Text = labelText, Location = new Point(x, y), AutoSize = true };
            var input = new TextBox { Location = new Point(x, y + 22), Size = new Size(width, 28), MaxLength = 120, Text = value ?? string.Empty };
            form.Controls.Add(label);
            form.Controls.Add(input);
            return input;
        }

        private static ComboBox AddChoiceField(Form form, string labelText, int x, int y, int width, object items, string valueMember, int selected)
        {
            var label = new Label { Text = labelText, Location = new Point(x, y), AutoSize = true };
            var input = new ComboBox { Location = new Point(x, y + 22), Size = new Size(width, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            form.Controls.Add(label);
            form.Controls.Add(input);
            input.BindingContext = new BindingContext();
            input.DisplayMember = "Name";
            input.ValueMember = valueMember;
            input.DataSource = items;
            if (selected > 0)
                input.SelectedValue = selected;
            return input;
        }

        private static Equipment CopyEquipment(Equipment source)
        {
            return new Equipment
            {
                EquipmentId = source.EquipmentId, AssetTag = source.AssetTag, Name = source.Name,
                Description = source.Description, Category = source.Category, Brand = source.Brand,
                Model = source.Model, SerialNumber = source.SerialNumber, PurchaseDate = source.PurchaseDate,
                Cost = source.Cost, WarrantyExpiry = source.WarrantyExpiry, StorageLocation = source.StorageLocation,
                Condition = source.Condition, Status = source.Status, CategoryId = source.CategoryId, LocationId = source.LocationId, Quantity = source.Quantity, PhotoPath = source.PhotoPath
            };
        }

        private void AdjustStock(object sender, EventArgs e)
        {
            Equipment item = GetSelectedEquipment();
            if (item == null)
                return;
            var amount = new NumericUpDown { Minimum = -1000, Maximum = 1000, Value = 1 };
            var reason = Dialogs.MultilineInput();
            if (Dialogs.Show(this, "Stock adjustment - " + item.AssetTag, "Apply", () =>
                {
                    string error;
                    return equipmentManager.AdjustQuantity(item.EquipmentId, (int)amount.Value, reason.Text, out error) ? null : error;
                },
                new Dialogs.Field("Units to add (negative to subtract). Current: " + item.Quantity, amount),
                new Dialogs.Field("Reason (required)", reason)))
                Reload(item.EquipmentId);
        }

        private void TransferEquipment(object sender, EventArgs e)
        {
            Equipment item = GetSelectedEquipment();
            if (item == null)
                return;
            var destination = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Name" };
            foreach (Location location in new LocationManager().GetSelectable())
                if (location.LocationId != item.LocationId)
                    destination.Items.Add(location);
            var reason = Dialogs.MultilineInput();
            if (Dialogs.Show(this, "Transfer - " + item.AssetTag, "Transfer", () =>
                {
                    Location target = destination.SelectedItem as Location;
                    if (target == null)
                        return "Choose the new location.";
                    string error;
                    return equipmentManager.Transfer(item.EquipmentId, target.LocationId, reason.Text, out error) ? null : error;
                },
                new Dialogs.Field("Move from " + item.StorageLocation + " to", destination),
                new Dialogs.Field("Reason (required)", reason)))
                Reload(item.EquipmentId);
        }

        private void WriteOffEquipment(object sender, EventArgs e)
        {
            Equipment item = GetSelectedEquipment();
            if (item == null)
                return;
            var units = new NumericUpDown { Minimum = 1, Maximum = Math.Max(1, item.Quantity), Value = 1 };
            var reason = Dialogs.MultilineInput();
            if (Dialogs.Show(this, "Write off - " + item.AssetTag, "Write off", () =>
                {
                    string error;
                    return equipmentManager.WriteOff(item.EquipmentId, (int)units.Value, reason.Text, out error) ? null : error;
                },
                new Dialogs.Field("Units to write off (of " + item.Quantity + "). Writing off all of them retires the item.", units),
                new Dialogs.Field("Reason (required)", reason)))
                Reload(item.EquipmentId);
        }

        private void RetireEquipment(object sender, EventArgs e)
        {
            Equipment item = GetSelectedEquipment();
            if (item == null)
                return;
            var reason = Dialogs.MultilineInput();
            if (Dialogs.Show(this, "Retire " + item.AssetTag + " - " + item.Name, "Retire item", () =>
                {
                    string error;
                    return equipmentManager.Retire(item.EquipmentId, reason.Text, out error) ? null : error;
                },
                new Dialogs.Field("Reason for retirement (required)", reason)))
                Reload(item.EquipmentId);
        }

        private void Reload(int equipmentId)
        {
            LoadEquipment();
            ShowEquipmentDetails(equipmentManager.GetById(equipmentId));
        }

        private void ShowItemHistory(object sender, EventArgs e)
        {
            Equipment item = GetSelectedEquipment();
            if (item == null)
                return;
            using (var viewer = new EquipmentHistoryForm(item.EquipmentId))
                viewer.ShowDialog(this);
        }
    }
}
