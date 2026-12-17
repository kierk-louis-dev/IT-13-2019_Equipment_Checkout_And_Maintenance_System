using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class MaintenanceForm : Form
    {
        private readonly MaintenanceManager manager = new MaintenanceManager();
        private DataGridView grid;
        private readonly TextBox search = new TextBox { Name = "txtSearch", PlaceholderText = "Find order, asset tag, equipment, issue or technician" };
        private readonly ComboBox statusFilter = new ComboBox { Name = "cmbOrderStatus", DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Work order status" };
        private readonly Label count = new Label { TextAlign = ContentAlignment.MiddleRight };
        private MaintenanceRequest[] orders;
        private System.Collections.Generic.Dictionary<int, Equipment> assets;
        private Button btnUpdateStatus;
        private Button btnServiceHistory;

        public MaintenanceForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            ReplaceSampleBoardWithWorkOrders();
            btnNewWorkOrder.Click += CreateWorkOrder;
            btnUpdateStatus.Click += UpdateSelectedWorkOrder;
            btnServiceHistory.Click += ShowServiceHistory;
            VisibleChanged += (sender, args) => { if (Visible) LoadWorkOrders(); };
            LoadWorkOrders();
            FormNavigation.Wire(this);
        }

        private void ReplaceSampleBoardWithWorkOrders()
        {
            pnlCol0.Visible = false;
            pnlCol1.Visible = false;
            pnlCol2.Visible = false;
            pnlCol3.Visible = false;

            btnNewWorkOrder.Location = new Point(1114, 18);
            btnNewWorkOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdateStatus = new Button
            {
                Name = "btnUpdateStatus",
                Text = "Update status",
                Location = new Point(962, 18),
                Size = new Size(140, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#5B43B5"),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            btnUpdateStatus.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#5B43B5");
            Controls.Add(btnUpdateStatus);

            btnServiceHistory = new Button
            {
                Name = "btnServiceHistory",
                Text = "Service history",
                Location = new Point(810, 18),
                Size = new Size(140, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#5B43B5"),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            btnServiceHistory.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#5B43B5");
            Controls.Add(btnServiceHistory);

            search.SetBounds(236, 76, 425, 26);
            statusFilter.SetBounds(678, 76, 176, 26);
            statusFilter.Items.AddRange(new object[] { "Active orders", "All statuses" });
            foreach (MaintenanceStatus status in Enum.GetValues(typeof(MaintenanceStatus)))
                statusFilter.Items.Add(ReportManager.SpaceOut(status.ToString()));
            statusFilter.SelectedIndex = 0;
            count.SetBounds(990, 74, 264, 27);
            var reset = new Button { Text = "Clear filters", FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = btnUpdateStatus.ForeColor };
            reset.SetBounds(870, 72, 110, 31);
            reset.Click += (s, e) => { search.Clear(); statusFilter.SelectedIndex = 0; };
            Controls.AddRange(new Control[] { search, statusFilter, reset, count });
            search.TextChanged += (s, e) => FilterOrders();
            statusFilter.SelectedIndexChanged += (s, e) => FilterOrders();

            grid = new DataGridView
            {
                Name = "dgvWorkOrders",
                Location = new Point(236, 118),
                Size = new Size(1018, 628),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                GridColor = ColorTranslator.FromHtml("#DDE1EB"),
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9F)
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#EFEBFA");
            grid.ColumnHeadersDefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#202536");
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#EFEBFA");
            grid.DefaultCellStyle.SelectionForeColor = ColorTranslator.FromHtml("#202536");
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.Columns.Add("Order", "Order #");
            grid.Columns.Add("AssetTag", "Asset tag");
            grid.Columns.Add("Equipment", "Equipment");
            grid.Columns.Add("Units", "Units");
            grid.Columns.Add("Issue", "Issue");
            grid.Columns.Add("Status", "Status");
            grid.Columns.Add("Technician", "Assigned technician");
            grid.Columns.Add("Scheduled", "Scheduled date");
            grid.Columns.Add("Completed", "Completed date");
            grid.Columns.Add("Vendor", "Vendor");
            grid.Columns.Add("Cost", "Cost");
            grid.Columns.Add("Work", "Work performed");
            grid.Columns["Order"].FillWeight = 65;
            grid.Columns["Units"].FillWeight = 125;
            grid.Columns["Equipment"].FillWeight = 155;
            grid.Columns["Issue"].FillWeight = 215;
            grid.Columns["Technician"].HeaderText = "Assigned to";
            grid.SelectionChanged += (s, e) => btnUpdateStatus.Enabled =
                grid.SelectedRows.Count > 0 && grid.SelectedRows[0].Tag is MaintenanceRequest selected &&
                MaintenanceManager.IsOpen(selected.Status);
            grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && btnUpdateStatus.Enabled) btnUpdateStatus.PerformClick();
            };
            Controls.Add(grid);
            grid.BringToFront();
            btnUpdateStatus.BringToFront();
            btnServiceHistory.BringToFront();
            btnNewWorkOrder.BringToFront();
            // The title label is 600px wide and used to sit on top of the left edge of the
            // Service history button, hiding its border. Keep it clear of the button row.
            lblTitle.Width = 540;
            lblTitle.SendToBack();
        }

        private void LoadWorkOrders()
        {
            assets = new EquipmentManager().GetAll().ToDictionary(item => item.EquipmentId);
            orders = manager.GetAll().OrderByDescending(o => o.ReportedAt).ToArray();
            FilterOrders();
        }

        private void FilterOrders()
        {
            int? previous = (grid.CurrentRow?.Tag as MaintenanceRequest)?.MaintenanceRequestId;
            grid.Rows.Clear();
            bool history = statusFilter.SelectedIndex == 1 || statusFilter.Text == "Completed" || statusFilter.Text == "Cancelled";
            foreach (string column in new[] { "Completed", "Cost", "Vendor", "Work" })
                grid.Columns[column].Visible = history;
            var words = search.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var request in orders)
            {
                string status = ReportManager.SpaceOut(request.Status.ToString());
                if (statusFilter.SelectedIndex == 0 && !MaintenanceManager.IsOpen(request.Status)) continue;
                if (statusFilter.SelectedIndex > 1 && status != statusFilter.Text) continue;
                assets.TryGetValue(request.EquipmentId, out var equipment);
                string ids = UnitTracking.Labels(equipment?.AssetTag, request.UnitNumbers);
                string text = $"{ids} #{request.MaintenanceRequestId} {equipment?.AssetTag} {equipment?.Name} {request.IssueDescription} {request.AssignedTechnician} {request.Vendor}";
                if (!words.All(w => text.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0)) continue;
                int index = grid.Rows.Add(request.MaintenanceRequestId, equipment?.AssetTag, equipment?.Name ?? "Equipment removed",
                    ids, request.IssueDescription, status,
                    string.IsNullOrWhiteSpace(request.AssignedTechnician) ? "Unassigned" : request.AssignedTechnician,
                    request.ScheduledDate?.ToShortDateString() ?? "Not scheduled", request.CompletedDate?.ToShortDateString() ?? "-",
                    request.Vendor, request.Cost.ToString("N2"), request.WorkPerformed);
                var row = grid.Rows[index];
                row.Tag = request;
                row.Cells["Status"].Style.ForeColor = request.Status == MaintenanceStatus.Reported ? Color.Firebrick :
                    request.Status == MaintenanceStatus.Completed ? Color.DarkGreen : Color.DarkSlateBlue;
                if (request.MaintenanceRequestId == previous) grid.CurrentCell = row.Cells[0];
            }
            count.Text = grid.Rows.Count == 0 ? "No matching orders" : $"{grid.Rows.Count} of {orders.Length} work orders";
            btnUpdateStatus.Enabled = grid.CurrentRow?.Tag is MaintenanceRequest current && MaintenanceManager.IsOpen(current.Status);
        }

        private void CreateWorkOrder(object sender, EventArgs e)
        {
            var equipmentBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (Equipment item in manager.ServiceableEquipment())
                equipmentBox.Items.Add(new Choice { Id = item.EquipmentId, Text = item.AssetTag + " - " + item.Name });
            // The source must be set before the mode: a DropDownList only accepts a mode once its source is ListItems.
            equipmentBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            equipmentBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            var units = new CheckedListBox { Height = 118, CheckOnClick = true, HorizontalScrollbar = true };
            int[] numbers = Array.Empty<int>();
            equipmentBox.SelectedIndexChanged += (s, args) =>
            {
                units.Items.Clear();
                if (!(equipmentBox.SelectedItem is Choice choice)) return;
                var asset = WorkflowData.Equipment.GetById(choice.Id);
                var free = UnitTracking.Available(choice.Id, DateTime.MaxValue);
                numbers = free.Select(u => u.Number).ToArray();
                foreach (var unit in free) units.Items.Add($"{asset.AssetTag}-{unit.Number:D3}    {unit.Serial}", free.Length == 1);
            };
            var issue = Dialogs.MultilineInput();
            var technician = Dialogs.TextInput();
            var vendor = Dialogs.TextInput();
            var schedule = new DateTimePicker { ShowCheckBox = true, Value = DateTime.Today.AddDays(1), Checked = false };

            if (Dialogs.Show(this, "New maintenance work order", "Create", () =>
                {
                    if (units.CheckedIndices.Count == 0) return "Select at least one free unit.";
                    var request = new MaintenanceRequest
                    {
                        UnitNumbers = units.CheckedIndices.Cast<int>().Select(i => numbers[i]).ToArray(),
                        EquipmentId = (equipmentBox.SelectedItem as Choice)?.Id ?? 0,
                        IssueDescription = issue.Text.Trim(),
                        AssignedTechnician = technician.Text.Trim(),
                        Vendor = vendor.Text.Trim(),
                        ScheduledDate = schedule.Checked ? schedule.Value.Date : (DateTime?)null
                    };
                    string error;
                    return manager.Create(request, out error) ? null : error;
                },
                new Dialogs.Field("Equipment", equipmentBox),
                new Dialogs.Field("Available units (select all that need service)", units),
                new Dialogs.Field("Describe the issue (required)", issue),
                new Dialogs.Field("Assigned technician (optional)", technician),
                new Dialogs.Field("Vendor (optional)", vendor),
                new Dialogs.Field("Scheduled date (tick to schedule)", schedule)))
            {
                search.Clear();
                statusFilter.SelectedIndex = 0;
                LoadWorkOrders();
            }
        }

        private MaintenanceRequest SelectedRequest()
        {
            if (grid.SelectedRows.Count == 0 || !(grid.SelectedRows[0].Tag is MaintenanceRequest selected))
                return null;
            return manager.GetById(selected.MaintenanceRequestId);
        }

        private void UpdateSelectedWorkOrder(object sender, EventArgs e)
        {
            MaintenanceRequest request = SelectedRequest();
            if (request == null)
            {
                MessageBox.Show("Select a work order first.", "No work order selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var next = MaintenanceManager.NextStatuses(request.Status);
            if (next.Count == 0)
            {
                MessageBox.Show("This work order is closed and kept as history.", "Work order closed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var statusBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (MaintenanceStatus status in next)
                statusBox.Items.Add(status);
            var technician = Dialogs.TextInput(request.AssignedTechnician);
            var vendor = Dialogs.TextInput(request.Vendor);
            var cost = new NumericUpDown { Maximum = 100000000, DecimalPlaces = 2, Value = Math.Max(0, request.Cost) };
            var work = Dialogs.MultilineInput(request.WorkPerformed);
            var scheduled = new DateTimePicker { Value = request.ScheduledDate ?? DateTime.Today };
            var completed = new DateTimePicker { Value = DateTime.Today };
            statusBox.SelectedIndexChanged += (s, args) =>
            {
                var chosen = (MaintenanceStatus)statusBox.SelectedItem;
                scheduled.Enabled = chosen == MaintenanceStatus.Scheduled;
                completed.Enabled = chosen == MaintenanceStatus.Completed;
            };
            statusBox.SelectedIndex = 0;
            scheduled.Enabled = next[0] == MaintenanceStatus.Scheduled;
            completed.Enabled = next[0] == MaintenanceStatus.Completed;

            if (Dialogs.Show(this, "Update work order #" + request.MaintenanceRequestId, "Save", () =>
                {
                    var details = new MaintenanceRequest
                    {
                        AssignedTechnician = technician.Text,
                        Vendor = vendor.Text,
                        Cost = cost.Value,
                        WorkPerformed = work.Text,
                        ScheduledDate = scheduled.Value.Date,
                        CompletedDate = completed.Value.Date
                    };
                    string error;
                    return manager.UpdateStatus(request.MaintenanceRequestId, (MaintenanceStatus)statusBox.SelectedItem, details, out error) ? null : error;
                },
                new Dialogs.Field("New status (current: " + ReportManager.SpaceOut(request.Status.ToString()) + ")", statusBox),
                new Dialogs.Field("Technician (required to complete)", technician),
                new Dialogs.Field("Vendor", vendor),
                new Dialogs.Field("Cost", cost),
                new Dialogs.Field("Work performed (required to complete)", work),
                new Dialogs.Field("Scheduled date", scheduled),
                new Dialogs.Field("Completed date", completed)))
                LoadWorkOrders();
        }

        private void ShowServiceHistory(object sender, EventArgs e)
        {
            using (var viewer = new ServiceHistoryForm(SelectedRequest()?.EquipmentId))
                viewer.ShowDialog(this);
        }

        private sealed class Choice
        {
            public int Id;
            public string Text;

            public override string ToString()
            {
                return Text;
            }
        }
    }
}
