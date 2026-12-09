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

        public MaintenanceForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            ReplaceSampleBoardWithWorkOrders();
            btnNewWorkOrder.Click += CreateWorkOrder;
            btnUpdateStatus.Click += UpdateSelectedWorkOrder;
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
            grid.Columns[0].FillWeight = 70;
            grid.Columns[1].FillWeight = 110;
            grid.Columns[2].FillWeight = 180;
            Controls.Add(grid);
            grid.BringToFront();
            btnUpdateStatus.BringToFront();
            btnNewWorkOrder.BringToFront();
            lblTitle.BringToFront();
        }

        private void LoadWorkOrders()
        {
            grid.Rows.Clear();
            foreach (MaintenanceRequest request in InMemoryStore.MaintenanceRequests.OrderByDescending(item => item.ReportedAt))
            {
                Equipment equipment = InMemoryStore.Equipment.FirstOrDefault(item => item.EquipmentId == request.EquipmentId);
                int rowIndex = grid.Rows.Add(equipment?.AssetTag ?? "Unknown", equipment?.Name ?? "Equipment removed",
                    request.IssueDescription, request.Status.ToString(), request.AssignedTechnician ?? "Unassigned",
                    request.ScheduledDate?.ToShortDateString() ?? "Not scheduled",
                    request.CompletedDate?.ToShortDateString() ?? "-");
                grid.Rows[rowIndex].Tag = request.MaintenanceRequestId;
            }
            if (grid.Rows.Count == 0)
                grid.Rows.Add("", "No work orders", "Create a work order to get started.", "", "", "", "");
        }

        private void CreateWorkOrder(object sender, EventArgs e)
        {
            using (var dialog = new Form
            {
                Text = "New maintenance work order",
                ClientSize = new Size(480, 360),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                Font = new Font("Segoe UI", 9F),
                BackColor = ColorTranslator.FromHtml("#F5F6FA")
            })
            {
                var equipmentLabel = new Label { Text = "Equipment", Location = new Point(20, 18), AutoSize = true };
                var equipmentBox = new ComboBox
                {
                    Name = "cmbEquipment",
                    Location = new Point(20, 40),
                    Size = new Size(440, 28),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    DataSource = InMemoryStore.Equipment.Where(item => item.Status == EquipmentStatus.Available).ToList(),
                    DisplayMember = "Name",
                    ValueMember = "EquipmentId"
                };
                var issueLabel = new Label { Text = "Describe the issue (required)", Location = new Point(20, 82), AutoSize = true };
                var issueBox = new TextBox { Location = new Point(20, 104), Size = new Size(440, 72), Multiline = true, MaxLength = 500 };
                var technicianLabel = new Label { Text = "Assigned technician (optional)", Location = new Point(20, 188), AutoSize = true };
                var technicianBox = new TextBox { Location = new Point(20, 210), Size = new Size(440, 28), MaxLength = 100 };
                var dateCheck = new CheckBox { Text = "Schedule work", Location = new Point(20, 250), AutoSize = true };
                var datePicker = new DateTimePicker { Location = new Point(150, 246), Size = new Size(180, 28), MinDate = DateTime.Today, Value = DateTime.Today.AddDays(1), Enabled = false };
                dateCheck.CheckedChanged += (s, args) => datePicker.Enabled = dateCheck.Checked;
                var cancelButton = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(240, 306), Size = new Size(80, 34) };
                var saveButton = new Button
                {
                    Text = "Create work order", Location = new Point(370, 306), Size = new Size(90, 34),
                    BackColor = ColorTranslator.FromHtml("#5B43B5"),
                    ForeColor = Color.White, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false
                };
                saveButton.Size = new Size(120, 34);
                saveButton.Location = new Point(340, 306);
                saveButton.Click += (s, args) =>
                {
                    Equipment equipment = equipmentBox.SelectedItem as Equipment;
                    var request = new MaintenanceRequest
                    {
                        EquipmentId = equipment?.EquipmentId ?? 0,
                        IssueDescription = issueBox.Text.Trim(),
                        AssignedTechnician = technicianBox.Text.Trim(),
                        ScheduledDate = dateCheck.Checked ? datePicker.Value.Date : (DateTime?)null
                    };
                    string error;
                    if (!manager.Create(request, out error))
                    {
                        MessageBox.Show(error, "Work order not created", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };
                dialog.Controls.AddRange(new Control[] { equipmentLabel, equipmentBox, issueLabel, issueBox, technicianLabel, technicianBox, dateCheck, datePicker, cancelButton, saveButton });
                dialog.CancelButton = cancelButton;
                dialog.AcceptButton = saveButton;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                LoadWorkOrders();
                MessageBox.Show("Work order created and saved.", "Maintenance", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateSelectedWorkOrder(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0 || !(grid.SelectedRows[0].Tag is int))
            {
                MessageBox.Show("Select a work order first.", "No work order selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = (int)grid.SelectedRows[0].Tag;
            MaintenanceRequest request = InMemoryStore.MaintenanceRequests.FirstOrDefault(item => item.MaintenanceRequestId == requestId);
            if (request == null)
                return;

            MaintenanceStatus[] allowedStatuses = { MaintenanceStatus.Reported, MaintenanceStatus.Scheduled, MaintenanceStatus.InProgress, MaintenanceStatus.Completed, MaintenanceStatus.Cancelled };
            using (var dialog = new Form
            {
                Text = "Update work order status",
                ClientSize = new Size(360, 150),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                Font = new Font("Segoe UI", 9F)
            })
            {
                var label = new Label { Text = "Choose the new status", Location = new Point(18, 18), AutoSize = true };
                var statusBox = new ComboBox { Location = new Point(18, 44), Size = new Size(324, 28), DropDownStyle = ComboBoxStyle.DropDownList, DataSource = allowedStatuses };
                statusBox.SelectedItem = request.Status;
                var cancelButton = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(160, 98), Size = new Size(80, 32) };
                var saveButton = new Button { Text = "Save", DialogResult = DialogResult.OK, Location = new Point(252, 98), Size = new Size(90, 32) };
                dialog.Controls.AddRange(new Control[] { label, statusBox, cancelButton, saveButton });
                dialog.CancelButton = cancelButton;
                dialog.AcceptButton = saveButton;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                string error;
                if (!manager.UpdateStatus(requestId, (MaintenanceStatus)statusBox.SelectedItem, out error))
                {
                    MessageBox.Show(error, "Status not updated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                LoadWorkOrders();
            }
        }
    }
}
