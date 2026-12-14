using System;
using System.Linq;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class EquipmentForm : Form
    {
        private readonly EquipmentManager equipmentManager = new EquipmentManager();
        private int? selectedEquipmentId;
        private readonly Button staffTransfer = new Button { Name = "btnStaffTransfer", Text = "Transfer" };
        private readonly Button reportDamage = new Button { Name = "btnReportDamage", Text = "Report damage" };
        private readonly Label stockSummary = new Label
        {
            Bounds = new Rectangle(506, 18, 598, 34), TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true, ForeColor = Color.FromArgb(71, 85, 105)
        };

        public EquipmentForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            RefreshFilterOptions();
            dgvEquipment.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Qty", ReadOnly = true, FillWeight = 45 });
            txtSearch.PlaceholderText = "Search asset tag or equipment name";
            txtSearch.TextChanged += FilterChanged;
            cmbCategory.SelectedIndexChanged += FilterChanged;
            cmbLocation.SelectedIndexChanged += FilterChanged;
            cmbStatus.SelectedIndexChanged += FilterChanged;
            dgvEquipment.CurrentCellChanged += (sender, args) =>
            {
                if (dgvEquipment.CurrentRow?.Tag is int id && id != selectedEquipmentId)
                {
                    selectedEquipmentId = id;
                    ShowEquipmentDetails(equipmentManager.GetById(id));
                }
            };
            btnAddEquipment.Click += (sender, args) =>
            {
                using (var purchase = new PurchaseForm())
                {
                    if (purchase.ShowDialog(this) != DialogResult.OK) return;
                    txtSearch.Clear();
                    cmbCategory.SelectedIndex = cmbLocation.SelectedIndex = cmbStatus.SelectedIndex = 0;
                    selectedEquipmentId = purchase.SavedId;
                    LoadEquipment();
                }
            };
            btnEditItem.Click += EditSelectedEquipment;
            Controls.Add(stockSummary);
            if (Session.IsAdmin)
            {
                var menu = new ContextMenuStrip();
                menu.Items.Add("Transfer equipment…", null, TransferEquipment);
                menu.Items.Add("Report damage…", null, ReportDamage);
                menu.Items.Add("Correct inventory…", null, (sender, args) => ChangeUnits(false));
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add("Write off units…", null, (sender, args) => ChangeUnits(true));
                menu.Items.Add("Retire equipment…", null, RetireEquipment);
                btnMoreActions.Click += (sender, args) => menu.Show(btnMoreActions, 0, btnMoreActions.Height);
                Disposed += (sender, args) => menu.Dispose();
            }
            else
            {
                btnEditItem.Text = "Edit details";
                foreach (var action in new[] { staffTransfer, reportDamage })
                {
                    action.SetBounds(action == staffTransfer ? btnEditItem.Left : btnItemHistory.Left,
                        btnMoreActions.Top, btnEditItem.Width, btnEditItem.Height);
                    action.FlatStyle = FlatStyle.Flat;
                    action.FlatAppearance.BorderColor = btnEditItem.FlatAppearance.BorderColor;
                    action.BackColor = Color.White;
                    action.ForeColor = btnEditItem.ForeColor;
                    action.Font = btnEditItem.Font;
                    pnlDetail.Controls.Add(action);
                }
                staffTransfer.Click += TransferEquipment;
                reportDamage.Click += ReportDamage;
            }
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

            var match = dgvEquipment.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (int?)r.Tag == selectedEquipmentId);
            if (match == null && dgvEquipment.Rows.Count > 0) match = dgvEquipment.Rows[0];
            selectedEquipmentId = match?.Tag as int?;
            if (match != null) dgvEquipment.CurrentCell = match.Cells[0];
            ShowEquipmentDetails(selectedEquipmentId.HasValue ? equipmentManager.GetById(selectedEquipmentId.Value) : null);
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
            btnItemHistory.Enabled = item != null;
            bool editable = Session.IsSignedIn && item != null && item.Status != EquipmentStatus.Retired && item.Status != EquipmentStatus.Lost;
            btnEditItem.Enabled = editable;
            btnMoreActions.Enabled = editable && Session.IsAdmin;
            staffTransfer.Enabled = reportDamage.Enabled = editable;
            if (item == null)
            {
                lblItemName.Text = "No matching equipment";
                stockSummary.Text = "";
                foreach (var box in pnlDetail.Controls.OfType<TextBox>()) box.Clear();
                return;
            }
            var parts = ReservationManager.InventoryToday(new[] { item }).ToList();
            int Units(EquipmentStatus status) => parts.Where(part => part.Status == status).Sum(part => part.Quantity);
            stockSummary.Text = item.Status == EquipmentStatus.Retired || item.Status == EquipmentStatus.Lost
                ? $"{item.AssetTag}   •   {item.Status}   •   {item.Quantity} units"
                : $"Total {item.Quantity}     Available {Units(EquipmentStatus.Available)}     Borrowed {Units(EquipmentStatus.CheckedOut)}" +
                  $"     Reserved {Units(EquipmentStatus.Reserved)}     Maintenance {Units(EquipmentStatus.UnderMaintenance)}";
            lblItemName.Text = item.Name;
            txtDAssettag.Text = item.AssetTag;
            txtDSerialnumber.Text = item.SerialNumber ?? "See View history → Units";
            txtDBrandandmodel.Text = string.Format("{0} {1}", item.Brand, item.Model).Trim();
            txtDPurchasedate.Text = item.PurchaseDate.HasValue ? item.PurchaseDate.Value.ToShortDateString() : "Not recorded";
            txtDWarrantyexpiry.Text = item.WarrantyExpiry.HasValue ? item.WarrantyExpiry.Value.ToShortDateString() : "Not recorded";
            txtDStoragelocation.Text = item.StorageLocation;
            txtDCondition.Text = item.Condition.ToString();
        }

        private void OpenEquipmentEditor(Equipment selected)
        {
            var edited = selected;
            using (var dialog = new Form
            {
                Text = "Edit equipment — " + selected.AssetTag,
                ClientSize = new Size(620, 640),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                Font = new Font("Segoe UI", 9F),
                BackColor = ColorTranslator.FromHtml("#F5F6FA")
            })
            {
                var tabs = new TabControl { Bounds = new Rectangle(10, 10, 600, 480) };
                var general = new TabPage("General information") { BackColor = Color.White };
                tabs.TabPages.Add(general);
                dialog.Controls.Add(tabs);
                {
                    var history = new TabPage("History");
                    var log = new DataGridView { Dock = DockStyle.Fill, AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells };
                    log.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    history.Controls.Add(log);
                    tabs.TabPages.Add(history);
                    EquipmentHistoryForm.LoadHistory(log, selected.EquipmentId);
                }

                var photoPage = new TabPage("Photo") { BackColor = Color.White };
                tabs.TabPages.Insert(1, photoPage);
                var preview = new PictureBox { Bounds = new Rectangle(20, 18, 550, 350), SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.WhiteSmoke };
                var choose = new Button { Text = "Choose photo…", Bounds = new Rectangle(20, 388, 145, 34) };
                var remove = new Button { Text = "Remove photo", Bounds = new Rectangle(178, 388, 138, 34) };
                var caption = new Label { Bounds = new Rectangle(328, 397, 245, 26), AutoEllipsis = true };
                photoPage.Controls.AddRange(new Control[] { preview, choose, remove, caption });
                bool changed = false;
                void SetPhoto(string path)
                {
                    try
                    {
                        Image picture = null;
                        if (!string.IsNullOrEmpty(path))
                            using (var source = Image.FromFile(path)) picture = new Bitmap(source);
                        preview.Image?.Dispose();
                        preview.Image = picture;
                        caption.Text = picture == null ? "No photo" : Path.GetFileName(path);
                        remove.Enabled = picture != null;
                        changed = true;
                    }
                    catch (Exception ex) when (ex is IOException || ex is ArgumentException ||
                        ex is UnauthorizedAccessException || ex is OutOfMemoryException)
                    {
                        caption.Text = "Photo unavailable";
                        if (dialog.Visible) MessageBox.Show(dialog, "Choose a readable PNG or JPEG image.", "Photo unavailable");
                    }
                }
                SetPhoto(selected.PhotoPath);
                changed = false;
                dialog.Disposed += (s, e) => preview.Image?.Dispose();
                choose.Click += (s, e) =>
                {
                    using (var file = new OpenFileDialog { Filter = "Equipment photo|*.png;*.jpg;*.jpeg" })
                        if (file.ShowDialog(dialog) == DialogResult.OK) SetPhoto(file.FileName);
                };
                remove.Click += (s, e) => SetPhoto(null);

                var assetTag = AddTextField(general, "Asset tag *", 20, 18, 270, edited.AssetTag);
                var name = AddTextField(general, "Name *", 300, 18, 270, edited.Name);
                var category = AddChoiceField(general, "Category *", 20, 94, 270, new EquipmentCategoryManager().GetSelectable(edited.CategoryId), "EquipmentCategoryId", edited.CategoryId);

                var brand = AddTextField(general, "Brand", 20, 158, 270, edited.Brand);
                var model = AddTextField(general, "Model", 300, 94, 270, edited.Model);
                var serial = AddTextField(general, "Serial number", 300, 158, 270, edited.SerialNumber);
                var purchaseLabel = new Label { Text = "Purchase date", Location = new Point(20, 222), AutoSize = true };
                var purchaseDate = new DateTimePicker { Location = new Point(20, 244), Size = new Size(270, 28), ShowCheckBox = true, Value = edited.PurchaseDate ?? DateTime.Today, Checked = edited.PurchaseDate.HasValue };
                var warrantyLabel = new Label { Text = "Warranty expiry", Location = new Point(300, 222), AutoSize = true };
                var warrantyDate = new DateTimePicker { Location = new Point(300, 244), Size = new Size(280, 28), ShowCheckBox = true, Value = edited.WarrantyExpiry ?? DateTime.Today, Checked = edited.WarrantyExpiry.HasValue };
                var descriptionLabel = new Label { Text = "Description", Location = new Point(20, 350), AutoSize = true };
                var description = new TextBox { Location = new Point(20, 372), Size = new Size(550, 60), Multiline = true, Name = "txtEditDescription", MaxLength = 1000, Text = edited.Description ?? string.Empty };
                var conditionLabel = new Label { Text = "Condition", Location = new Point(20, 286), AutoSize = true };
                var condition = new ComboBox { Location = new Point(20, 308), Size = new Size(270, 28), DropDownStyle = ComboBoxStyle.DropDownList };
                foreach (EquipmentCondition value in Enum.GetValues(typeof(EquipmentCondition)))
                    condition.Items.Add(value);
                condition.Name = "cmbEditCondition";
                condition.Enabled = Session.IsAdmin;
                if (!Session.IsAdmin) conditionLabel.Text = "Condition (updated at return)";
                condition.SelectedItem = edited.Condition;
                var costLabel = new Label { Text = "Cost", Location = new Point(300, 286), AutoSize = true };
                var cost = new NumericUpDown { Location = new Point(300, 308), Size = new Size(280, 28), Maximum = 100000000, DecimalPlaces = 2, Value = Math.Max(0, edited.Cost) };
                assetTag.ReadOnly = name.ReadOnly = brand.ReadOnly = model.ReadOnly = serial.ReadOnly = true;
                category.Enabled = purchaseDate.Enabled = warrantyDate.Enabled = cost.Enabled = false;
                purchaseLabel.Text = "Original purchase date";
                warrantyLabel.Text = "Original warranty expiry";
                costLabel.Text = "Original unit price (₱)";
                serial.Text = edited.SerialNumber ?? "See View history → Units";
                if (!edited.PurchaseDate.HasValue) { purchaseDate.Format = DateTimePickerFormat.Custom; purchaseDate.CustomFormat = " "; }
                if (!edited.WarrantyExpiry.HasValue) { warrantyDate.Format = DateTimePickerFormat.Custom; warrantyDate.CustomFormat = " "; }
                var reasonLabel = new Label { Text = Session.IsAdmin ? "Reason (required for condition changes)" : "Reason for detail changes (optional)", Location = new Point(20, 514), AutoSize = true };
                var reason = new TextBox { Location = new Point(20, 536), Size = new Size(580, 28), MaxLength = 300 };
                var cancel = new Button { Text = "Cancel", Location = new Point(390, 588), Size = new Size(85, 34), DialogResult = DialogResult.Cancel };
                var save = new Button { Text = "Save changes", Location = new Point(490, 588), Size = new Size(110, 34), FlatStyle = FlatStyle.Flat, BackColor = ColorTranslator.FromHtml("#5B43B5"), ForeColor = Color.White, UseVisualStyleBackColor = false };

                save.Click += (sender, args) =>
                {
                    string error;
                    if (!equipmentManager.UpdateDetails(selected, description.Text, (EquipmentCondition)condition.SelectedItem,
                        changed ? preview.Image : null, changed && preview.Image == null, reason.Text, out error))
                    {
                        MessageBox.Show(error, "Equipment not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    selectedEquipmentId = edited.EquipmentId;
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };

                general.Controls.AddRange(new Control[] { purchaseLabel, purchaseDate, warrantyLabel, warrantyDate, descriptionLabel, description, conditionLabel, condition, costLabel, cost });
                dialog.Controls.AddRange(new Control[] { reasonLabel, reason, cancel, save });
                dialog.CancelButton = cancel;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    LoadEquipment();
                }
            }
        }

        private static TextBox AddTextField(Control form, string labelText, int x, int y, int width, string value)
        {
            var label = new Label { Text = labelText, Location = new Point(x, y), AutoSize = true };
            var input = new TextBox { Location = new Point(x, y + 22), Size = new Size(width, 28), MaxLength = 120, Text = value ?? string.Empty };
            form.Controls.Add(label);
            form.Controls.Add(input);
            return input;
        }

        private static ComboBox AddChoiceField(Control form, string labelText, int x, int y, int width, object items, string valueMember, int selected)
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

        private void ReportDamage(object sender, EventArgs args)
        {
            var item = GetSelectedEquipment();
            if (item == null) return;
            var available = UnitTracking.Available(item.EquipmentId, DateTime.MaxValue);
            if (available.Length == 0)
            {
                MessageBox.Show(this, "No units are free to report. Assess borrowed units in Returns and check open orders in Maintenance.",
                    "Report damage", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var units = new CheckedListBox { Height = 148, CheckOnClick = true, HorizontalScrollbar = true };
            foreach (var unit in available)
                units.Items.Add($"{item.AssetTag}-{unit.Number:D3}    {unit.Serial}", available.Length == 1);
            var details = Dialogs.MultilineInput();
            if (Dialogs.Show(this, "Report damage — " + item.Name, "Report damage", () =>
            {
                var selected = units.CheckedIndices.Cast<int>().Select(index => available[index].Number).ToArray();
                return new MaintenanceManager().ReportDamage(item.EquipmentId, selected, details.Text, out string error) ? null : error;
            }, new Dialogs.Field("Select damaged units to place under maintenance", units),
               new Dialogs.Field("Damage description (required)", details))) LoadEquipment();
        }

        private void TransferEquipment(object sender, EventArgs args)
        {
            var item = GetSelectedEquipment();
            if (item == null) return;
            var destination = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Name",
                DataSource = new LocationManager().GetSelectable().Where(l => l.LocationId != item.LocationId).ToList() };
            var reason = Dialogs.MultilineInput();
            if (Dialogs.Show(this, "Transfer " + item.AssetTag, "Transfer", () =>
            {
                if (!(destination.SelectedItem is Location room)) return "Choose another active location.";
                return equipmentManager.Transfer(item.EquipmentId, room.LocationId, reason.Text, out string error, item.Quantity) ? null : error;
            }, new Dialogs.Field($"Move all {item.Quantity} units from {item.StorageLocation} to", destination),
               new Dialogs.Field("Reason (required)", reason))) LoadEquipment();
        }

        private void ChangeUnits(bool writeOff)
        {
            var item = GetSelectedEquipment();
            if (item == null) return;
            var units = Repositories.UnitStock.Active(item.EquipmentId).ToArray();
            var list = new CheckedListBox { CheckOnClick = true, Height = 145 };
            foreach (var unit in units)
                list.Items.Add($"{item.AssetTag}-{unit.Number:D3}    {unit.Serial}");
            var found = new NumericUpDown { Maximum = 10000 };
            var reason = Dialogs.MultilineInput();
            var preview = new Label { Height = 26, ForeColor = Color.DarkSlateBlue };
            void Preview(int removed)
            {
                preview.Text = $"Current stock: {item.Quantity}      New stock: {item.Quantity + found.Value - removed}";
            }
            list.ItemCheck += (s, e) => Preview(list.CheckedIndices.Count + (e.NewValue == CheckState.Checked ? 1 : -1));
            found.ValueChanged += (s, e) => Preview(list.CheckedIndices.Count);
            Preview(0);
            string action = writeOff ? "Write off" : "Correct inventory";
            var fields = new System.Collections.Generic.List<Dialogs.Field>();
            if (!writeOff) fields.Add(new Dialogs.Field("Unrecorded units found (use Add equipment for purchases)", found));
            fields.Add(new Dialogs.Field(writeOff ? "Select units to write off. Selecting all retires the item." :
                "Or select units counted in error", list));
            fields.Add(new Dialogs.Field("Calculated stock", preview));
            fields.Add(new Dialogs.Field("Reason (required)", reason));
            bool saved = Dialogs.Show(this, action + " — " + item.AssetTag, writeOff ? "Write off" : "Apply correction", () =>
            {
                var selected = list.CheckedIndices.Cast<int>().Select(index => units[index].Number).ToArray();
                if (selected.Length > 0 && found.Value > 0) return "Add found units or remove incorrect units in separate corrections.";
                if (selected.Length == 0 && found.Value == 0) return "Choose the units to remove or enter a found count.";
                string error;
                bool ok = writeOff
                    ? equipmentManager.WriteOff(item.EquipmentId, selected.Length, reason.Text, out error, selected, item.Quantity)
                    : equipmentManager.AdjustQuantity(item.EquipmentId, (int)found.Value - selected.Length, reason.Text, out error, selected, item.Quantity);
                return ok ? null : error;
            }, fields.ToArray());
            found.Dispose();
            if (saved) LoadEquipment();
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
                    return equipmentManager.Retire(item.EquipmentId, reason.Text, out error, item.Quantity) ? null : error;
                },
                new Dialogs.Field("Reason for retirement (required)", reason)))
                LoadEquipment();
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
