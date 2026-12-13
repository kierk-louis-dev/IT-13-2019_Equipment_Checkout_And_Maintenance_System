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

            grid = new DataGridView
            {
                Name = "dgvWorkOrders",
                Location = new Point(236, 86),
                Size = new Size(1018, 660),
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
            grid.Columns.Add("AssetTag", "Asset tag");
            grid.Columns.Add("Equipment", "Equipment");
            grid.Columns.Add("Issue", "Issue");
            grid.Columns.Add("Status", "Status");
            grid.Columns.Add("Technician", "Assigned technician");
            grid.Columns.Add("Scheduled", "Scheduled date");
            grid.Columns.Add("Completed", "Completed date");
            grid.Columns.Add("Vendor", "Vendor");
            grid.Columns.Add("Cost", "Cost");
            grid.Columns.Add("Work", "Work performed");
            grid.Columns[0].FillWeight = 70;
            grid.Columns[1].FillWeight = 110;
            grid.Columns[2].FillWeight = 180;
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
            var equipmentById = new EquipmentManager().GetAll().ToDictionary(item => item.EquipmentId);
            grid.Rows.Clear();
            foreach (MaintenanceRequest request in manager.GetAll())
            {
                Equipment equipment;
                equipmentById.TryGetValue(request.EquipmentId, out equipment);
                int rowIndex = grid.Rows.Add(equipment?.AssetTag ?? "Unknown", equipment?.Name ?? "Equipment removed",
                    request.IssueDescription, ReportManager.SpaceOut(request.Status.ToString()),
                    string.IsNullOrWhiteSpace(request.AssignedTechnician) ? "Unassigned" : request.AssignedTechnician,
                    request.ScheduledDate?.ToShortDateString() ?? "Not scheduled",
                    request.CompletedDate?.ToShortDateString() ?? "-",
                    request.Vendor, request.Cost.ToString("N2"), request.WorkPerformed);
                grid.Rows[rowIndex].Tag = request.MaintenanceRequestId;
            }
            if (grid.Rows.Count == 0)
                grid.Rows.Add("", "No work orders", "Create a work order to get started.");
        }

        private void CreateWorkOrder(object sender, EventArgs e)
        {
            var equipmentBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (Equipment item in manager.ServiceableEquipment())
                equipmentBox.Items.Add(new Choice { Id = item.EquipmentId, Text = item.AssetTag + " - " + item.Name });
            var issue = Dialogs.MultilineInput();
            var technician = Dialogs.TextInput();
            var vendor = Dialogs.TextInput();
            var schedule = new DateTimePicker { ShowCheckBox = true, Value = DateTime.Today.AddDays(1), Checked = false };

            if (Dialogs.Show(this, "New maintenance work order", "Create", () =>
                {
                    var request = new MaintenanceRequest
                    {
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
                new Dialogs.Field("Describe the issue (required)", issue),
                new Dialogs.Field("Assigned technician (optional)", technician),
                new Dialogs.Field("Vendor (optional)", vendor),
                new Dialogs.Field("Scheduled date (tick to schedule)", schedule)))
                LoadWorkOrders();
        }

        private MaintenanceRequest SelectedRequest()
        {
            if (grid.SelectedRows.Count == 0 || !(grid.SelectedRows[0].Tag is int))
                return null;
            return manager.GetById((int)grid.SelectedRows[0].Tag);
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
