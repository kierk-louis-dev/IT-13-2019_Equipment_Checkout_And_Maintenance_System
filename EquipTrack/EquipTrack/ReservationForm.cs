using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public sealed partial class ReservationForm : Form
    {
        private readonly ReservationManager manager = new ReservationManager();
        private Button btnApprove;
        private Button btnDecline;
        private Button btnCancelReservation;

        public ReservationForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            AddReservationActions();
            btnSubmit.Click += SubmitReservation;
            btnBack.Click += (sender, e) => Close();
            LoadOptions();
            LoadReservations();
            FormNavigation.Wire(this);
        }

        private void LoadOptions()
        {
            var borrowers = InMemoryStore.Borrowers.AsEnumerable();
            if (string.Equals(FormNavigation.CurrentRole, "Borrower", StringComparison.OrdinalIgnoreCase))
                borrowers = borrowers.Where(item => FormNavigation.CurrentBorrowerId.HasValue && item.UserId == FormNavigation.CurrentBorrowerId.Value);
            cmbBorrower.DataSource = borrowers.ToList();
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
            var reservations = manager.GetAll().AsEnumerable();
            if (string.Equals(FormNavigation.CurrentRole, "Borrower", StringComparison.OrdinalIgnoreCase))
                reservations = reservations.Where(item => FormNavigation.CurrentBorrowerId.HasValue && item.BorrowerId == FormNavigation.CurrentBorrowerId.Value);
            grid.DataSource = reservations.Select(item => new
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

        private void AddReservationActions()
        {
            bool borrower = string.Equals(FormNavigation.CurrentRole, "Borrower", StringComparison.OrdinalIgnoreCase);
            btnApprove = CreateActionButton("btnApproveReservation", "Approve", 20, ColorTranslator.FromHtml("#065F46"));
            btnDecline = CreateActionButton("btnDeclineReservation", "Decline", 140, ColorTranslator.FromHtml("#991B1B"));
            btnCancelReservation = CreateActionButton("btnCancelReservation", "Cancel selected", 260, ColorTranslator.FromHtml("#475569"));
            btnApprove.Visible = !borrower;
            btnDecline.Visible = !borrower;
            btnCancelReservation.Visible = true;
            pnlRequest.Controls.AddRange(new Control[] { btnApprove, btnDecline, btnCancelReservation });
            btnApprove.Click += (sender, args) => ChangeSelectedStatus(ReservationStatus.Approved);
            btnDecline.Click += (sender, args) => ChangeSelectedStatus(ReservationStatus.Declined);
            btnCancelReservation.Click += (sender, args) => ChangeSelectedStatus(ReservationStatus.Cancelled);
        }

        private static Button CreateActionButton(string name, string text, int x, System.Drawing.Color backColor)
        {
            var button = new Button
            {
                Name = name,
                Text = text,
                Location = new System.Drawing.Point(x, 148),
                Size = new System.Drawing.Size(110, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold)
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private void ChangeSelectedStatus(ReservationStatus newStatus)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a reservation row first.", "No reservation selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(Convert.ToString(grid.SelectedRows[0].Cells["ReservationId"].Value), out int reservationId))
            {
                MessageBox.Show("The selected reservation could not be identified.", "Reservation not selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string error;
            if (!manager.UpdateStatus(reservationId, newStatus, out error))
            {
                MessageBox.Show(error, "Reservation not updated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadReservations();
            MessageBox.Show("Reservation status updated to " + newStatus + ".", "Reservation updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
