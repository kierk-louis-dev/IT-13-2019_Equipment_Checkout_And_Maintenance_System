using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public sealed class ReservationForm : Form
    {
        private readonly ReservationManager manager = new ReservationManager();
        private readonly ComboBox cmbBorrower = new ComboBox();
        private readonly ComboBox cmbEquipment = new ComboBox();
        private readonly DateTimePicker dtpPickup = new DateTimePicker();
        private readonly DateTimePicker dtpReturn = new DateTimePicker();
        private readonly TextBox txtNotes = new TextBox();
        private readonly DataGridView grid = new DataGridView();

        public ReservationForm()
        {
            Text = "Reservations - EquipTrack";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1000, 650);
            MinimumSize = new Size(900, 600);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            BuildControls();
            LoadOptions();
            LoadReservations();
            FormNavigation.Wire(this);
        }

        private void BuildControls()
        {
            Label title = new Label { Text = "Reservation Requests", ForeColor = Color.FromArgb(27, 36, 51), Font = new Font("Segoe UI", 18F, FontStyle.Bold), Location = new Point(24, 20), AutoSize = true };
            Controls.Add(title);
            Controls.Add(new Label { Text = "Borrower", Location = new Point(24, 75), AutoSize = true });
            cmbBorrower.Location = new Point(24, 95); cmbBorrower.Width = 210; cmbBorrower.DropDownStyle = ComboBoxStyle.DropDownList; Controls.Add(cmbBorrower);
            Controls.Add(new Label { Text = "Available equipment", Location = new Point(255, 75), AutoSize = true });
            cmbEquipment.Location = new Point(255, 95); cmbEquipment.Width = 240; cmbEquipment.DropDownStyle = ComboBoxStyle.DropDownList; Controls.Add(cmbEquipment);
            Controls.Add(new Label { Text = "Pickup date", Location = new Point(515, 75), AutoSize = true });
            dtpPickup.Location = new Point(515, 95); dtpPickup.Width = 130; dtpPickup.Format = DateTimePickerFormat.Custom; dtpPickup.CustomFormat = "MMM d, yyyy"; Controls.Add(dtpPickup);
            Controls.Add(new Label { Text = "Return date", Location = new Point(675, 75), AutoSize = true });
            dtpReturn.Location = new Point(675, 95); dtpReturn.Width = 130; dtpReturn.Format = DateTimePickerFormat.Custom; dtpReturn.CustomFormat = "MMM d, yyyy"; Controls.Add(dtpReturn);
            Controls.Add(new Label { Text = "Notes", Location = new Point(24, 140), AutoSize = true });
            txtNotes.Location = new Point(24, 160); txtNotes.Width = 470; Controls.Add(txtNotes);
            Button btnSubmit = new Button { Text = "Submit request", Location = new Point(515, 158), Width = 130 };
            btnSubmit.Click += SubmitReservation; Controls.Add(btnSubmit);
            grid.Location = new Point(24, 220); grid.Size = new Size(920, 330); grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AutoGenerateColumns = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 33, 61);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(27, 36, 51);
            Controls.Add(grid);
        }

        private void LoadOptions()
        {
            cmbBorrower.DataSource = InMemoryStore.Borrowers.ToList();
            cmbBorrower.DisplayMember = "FullName";
            cmbBorrower.ValueMember = "UserId";
            cmbEquipment.DataSource = InMemoryStore.Equipment.Where(item => item.CanBeReserved()).ToList();
            cmbEquipment.DisplayMember = "Name";
            cmbEquipment.ValueMember = "EquipmentId";
            dtpPickup.Value = DateTime.Today.AddDays(1);
            dtpReturn.Value = DateTime.Today.AddDays(2);
        }

        private void LoadReservations()
        {
            grid.DataSource = null;
            grid.DataSource = manager.GetAll().Select(item => new
            {
                item.ReservationId,
                Borrower = InMemoryStore.Borrowers.FirstOrDefault(borrower => borrower.UserId == item.BorrowerId)?.FullName,
                Equipment = InMemoryStore.Equipment.FirstOrDefault(equipment => equipment.EquipmentId == item.EquipmentId)?.Name,
                Pickup = item.PickupDate.ToShortDateString(),
                Return = item.ReturnDate.ToShortDateString(),
                Status = item.Status.ToString()
            }).ToList();
        }

        private void SubmitReservation(object sender, EventArgs e)
        {
            Borrower borrower = cmbBorrower.SelectedItem as Borrower;
            Equipment equipment = cmbEquipment.SelectedItem as Equipment;
            if (borrower == null || equipment == null)
            {
                MessageBox.Show("Select a borrower and available equipment.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Reservation reservation = new Reservation
            {
                BorrowerId = borrower.UserId,
                EquipmentId = equipment.EquipmentId,
                PickupDate = dtpPickup.Value.Date,
                ReturnDate = dtpReturn.Value.Date,
                Notes = txtNotes.Text.Trim()
            };
            string error;
            if (!manager.Submit(reservation, out error))
            {
                MessageBox.Show(error, "Reservation not submitted", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Reservation request submitted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadReservations();
        }
    }
}
