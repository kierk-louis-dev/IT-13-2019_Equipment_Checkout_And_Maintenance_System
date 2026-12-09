using System;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public sealed partial class ReservationForm : Form
    {
        private readonly ReservationManager manager = new ReservationManager();

        public ReservationForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            btnSubmit.Click += SubmitReservation;
            LoadOptions();
            LoadReservations();
            FormNavigation.Wire(this);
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
