using System;
using System.Drawing;
using System.Linq;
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

            var items = equipmentManager.GetAll().Where(item =>
                string.IsNullOrWhiteSpace(search) ||
                (item.AssetTag ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (item.Name ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);

            if (!category.StartsWith("All", StringComparison.OrdinalIgnoreCase))
                items = items.Where(item => string.Equals(item.Category, category, StringComparison.OrdinalIgnoreCase));
            if (!location.StartsWith("All", StringComparison.OrdinalIgnoreCase))
                items = items.Where(item => string.Equals(item.StorageLocation, location, StringComparison.OrdinalIgnoreCase));
            if (!statusText.StartsWith("All", StringComparison.OrdinalIgnoreCase))
                items = items.Where(item => string.Equals(item.Status.ToString().Replace(" ", string.Empty), statusText.Replace(" ", string.Empty), StringComparison.OrdinalIgnoreCase));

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
            foreach (string category in equipmentManager.GetAll().Select(item => item.Category).Where(item => !string.IsNullOrWhiteSpace(item)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(item => item))
                cmbCategory.Items.Add(category);
            cmbCategory.SelectedItem = cmbCategory.Items.Contains(currentCategory) ? currentCategory : "All categories";
            cmbCategory.EndUpdate();

            cmbLocation.BeginUpdate();
            cmbLocation.Items.Clear();
            cmbLocation.Items.Add("All locations");
            foreach (string location in equipmentManager.GetAll().Select(item => item.StorageLocation).Where(item => !string.IsNullOrWhiteSpace(item)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(item => item))
                cmbLocation.Items.Add(location);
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
            ShowEquipmentDetails(equipmentManager.GetAll().FirstOrDefault(item => item.EquipmentId == selectedEquipmentId.Value));
        }

        private Equipment GetSelectedEquipment()
        {
            if (!selectedEquipmentId.HasValue)
            {
                MessageBox.Show("Select an equipment row first.", "No equipment selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return equipmentManager.GetAll().FirstOrDefault(item => item.EquipmentId == selectedEquipmentId.Value);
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
                ClientSize = new Size(620, 510),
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
                var category = AddTextField(dialog, "Category *", 20, 94, 270, edited.Category);
                var location = AddTextField(dialog, "Storage location *", 320, 94, 280, edited.StorageLocation);
                var brand = AddTextField(dialog, "Brand", 20, 170, 270, edited.Brand);
                var model = AddTextField(dialog, "Model", 320, 170, 280, edited.Model);
                var serial = AddTextField(dialog, "Serial number", 20, 246, 270, edited.SerialNumber);
                var quantityLabel = new Label { Text = "Quantity *", Location = new Point(320, 246), AutoSize = true };
                var quantity = new NumericUpDown { Location = new Point(320, 268), Size = new Size(280, 28), Minimum = 1, Maximum = 10000, Value = Math.Max(1, edited.Quantity) };
                var purchaseLabel = new Label { Text = "Purchase date", Location = new Point(20, 310), AutoSize = true };
                var purchaseDate = new DateTimePicker { Location = new Point(20, 332), Size = new Size(270, 28), ShowCheckBox = true, Value = edited.PurchaseDate ?? DateTime.Today, Checked = edited.PurchaseDate.HasValue };
                var warrantyLabel = new Label { Text = "Warranty expiry", Location = new Point(320, 310), AutoSize = true };
                var warrantyDate = new DateTimePicker { Location = new Point(320, 332), Size = new Size(280, 28), ShowCheckBox = true, Value = edited.WarrantyExpiry ?? DateTime.Today, Checked = edited.WarrantyExpiry.HasValue };
                var descriptionLabel = new Label { Text = "Description", Location = new Point(20, 372), AutoSize = true };
                var description = new TextBox { Location = new Point(20, 394), Size = new Size(580, 48), Multiline = true, MaxLength = 500, Text = edited.Description ?? string.Empty };
                var cancel = new Button { Text = "Cancel", Location = new Point(390, 458), Size = new Size(85, 34), DialogResult = DialogResult.Cancel };
                var save = new Button { Text = "Save equipment", Location = new Point(505, 458), Size = new Size(95, 34), FlatStyle = FlatStyle.Flat, BackColor = ColorTranslator.FromHtml("#5B43B5"), ForeColor = Color.White, UseVisualStyleBackColor = false };
                save.Size = new Size(110, 34);
                save.Location = new Point(490, 458);

                save.Click += (sender, args) =>
                {
                    edited.AssetTag = assetTag.Text;
                    edited.Name = name.Text;
                    edited.Category = category.Text;
                    edited.StorageLocation = location.Text;
                    edited.Brand = brand.Text;
                    edited.Model = model.Text;
                    edited.SerialNumber = serial.Text;
                    edited.Quantity = (int)quantity.Value;
                    edited.PurchaseDate = purchaseDate.Checked ? purchaseDate.Value.Date : (DateTime?)null;
                    edited.WarrantyExpiry = warrantyDate.Checked ? warrantyDate.Value.Date : (DateTime?)null;
                    edited.Description = description.Text.Trim();
                    string error;
                    if (!equipmentManager.SaveEquipment(edited, isNew, out error))
                    {
                        MessageBox.Show(error, "Equipment not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    selectedEquipmentId = edited.EquipmentId;
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };

                dialog.Controls.AddRange(new Control[] { quantityLabel, quantity, purchaseLabel, purchaseDate, warrantyLabel, warrantyDate, descriptionLabel, description, cancel, save });
                dialog.CancelButton = cancel;
                dialog.Controls[dialog.Controls.Count - 1].TabIndex = 0;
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

        private static Equipment CopyEquipment(Equipment source)
        {
            return new Equipment
            {
                EquipmentId = source.EquipmentId, AssetTag = source.AssetTag, Name = source.Name,
                Description = source.Description, Category = source.Category, Brand = source.Brand,
                Model = source.Model, SerialNumber = source.SerialNumber, PurchaseDate = source.PurchaseDate,
                Cost = source.Cost, WarrantyExpiry = source.WarrantyExpiry, StorageLocation = source.StorageLocation,
                Condition = source.Condition, Status = source.Status, Quantity = source.Quantity, PhotoPath = source.PhotoPath
            };
        }

        private void AdjustStock(object sender, EventArgs e)
        {
            Equipment item = GetSelectedEquipment();
            if (item == null)
                return;
            using (var dialog = new Form { Text = "Adjust quantity", ClientSize = new Size(340, 150), FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false })
            {
                var label = new Label { Text = "Enter a positive number to add or negative to subtract", Location = new Point(16, 16), Size = new Size(308, 36) };
                var amount = new NumericUpDown { Location = new Point(16, 58), Size = new Size(308, 28), Minimum = -1000, Maximum = 1000, Value = 1 };
                var cancel = new Button { Text = "Cancel", Location = new Point(154, 104), Size = new Size(75, 30), DialogResult = DialogResult.Cancel };
                var save = new Button { Text = "Apply", Location = new Point(244, 104), Size = new Size(80, 30), DialogResult = DialogResult.OK };
                dialog.Controls.AddRange(new Control[] { label, amount, cancel, save });
                dialog.CancelButton = cancel;
                dialog.AcceptButton = save;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                string error;
                if (!equipmentManager.AdjustQuantity(item.EquipmentId, (int)amount.Value, out error))
                {
                    MessageBox.Show(error, "Quantity not changed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                LoadEquipment();
                MessageBox.Show("Quantity updated to " + item.Quantity + ".", "Stock updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void RetireEquipment(object sender, EventArgs e)
        {
            Equipment item = GetSelectedEquipment();
            if (item == null)
                return;
            if (MessageBox.Show("Retire " + item.AssetTag + " - " + item.Name + "?", "Confirm retirement",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                if (!equipmentManager.Retire(item.EquipmentId))
                    throw new InvalidOperationException("The item is unavailable or is still checked out.");
                LoadEquipment();
                ShowEquipmentDetails(item);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Item not retired", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowItemHistory(object sender, EventArgs e)
        {
            Equipment item = GetSelectedEquipment();
            if (item == null)
                return;
            var checkouts = InMemoryStore.Checkouts.Where(checkout => checkout.Items.Any(entry => entry.EquipmentId == item.EquipmentId)).ToList();
            int returns = InMemoryStore.ReturnRecords.Count(record => record.Items.Any(entry => entry.EquipmentId == item.EquipmentId));
            var maintenance = InMemoryStore.MaintenanceRequests.Where(request => request.EquipmentId == item.EquipmentId).OrderByDescending(request => request.ReportedAt).ToList();
            string latestMaintenance = maintenance.Count == 0 ? "None" : maintenance[0].Status + " - " + maintenance[0].IssueDescription;
            MessageBox.Show(string.Format("Checkout records: {0}\nReturn records: {1}\nLatest work order: {2}", checkouts.Count, returns, latestMaintenance),
                "History for " + item.AssetTag, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
