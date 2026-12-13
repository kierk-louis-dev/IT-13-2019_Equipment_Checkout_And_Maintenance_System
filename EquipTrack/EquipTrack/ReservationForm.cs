using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class ReservationForm : Form
    {
        private readonly ReservationManager manager = new ReservationManager();

        public ReservationForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            LoadOptions();
            RefreshEquipment();
            LoadReservations();

            cmbCategory.SelectedIndexChanged += (sender, args) => RefreshEquipment();
            cmbLocation.SelectedIndexChanged += (sender, args) => RefreshEquipment();
            dtpPickup.ValueChanged += (sender, args) => RefreshEquipment();
            dtpReturn.ValueChanged += (sender, args) => RefreshEquipment();
            numQuantity.ValueChanged += (sender, args) => RefreshEquipment();
            chkShowBooked.CheckedChanged += (sender, args) => RefreshEquipment();
            btnSubmit.Click += SubmitReservation;
            btnApprove.Click += (sender, args) => ChangeSelected(manager.Approve, "approved");
            btnDecline.Click += (sender, args) => ChangeSelected(manager.Decline, "declined");
            btnCancelReservation.Click += (sender, args) => ChangeSelected(manager.Cancel, "cancelled");
            btnWaitlist.Click += (sender, args) => ChangeSelected(manager.Waitlist, "waitlisted");
            btnPromote.Click += (sender, args) => ChangeSelected(manager.Promote, "promoted to pending");
            // Keep white button text readable on hover.
            Load += (sender, args) =>
            {
                foreach (Button button in new[] { btnApprove, btnDecline, btnCancelReservation })
                    button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(button.BackColor, 0.2F);
            };
            FormNavigation.Wire(this);
        }

        private void LoadOptions()
        {
            cmbBorrower.DisplayMember = "Text";
            cmbBorrower.DataSource = WorkflowData.Borrowers.GetAll()
                .Where(item => item.IsActive)
                .OrderBy(item => item.FullName)
                .Select(item => new Option(item.BorrowerId, item.BorrowerCode + " - " + item.FullName))
                .ToList();

            var categories = new List<Option> { new Option(0, "All categories") };
            categories.AddRange(WorkflowData.Categories.GetAll().Where(item => item.IsActive)
                .Select(item => new Option(item.EquipmentCategoryId, item.Name)));
            cmbCategory.DisplayMember = "Text";
            cmbCategory.DataSource = categories;

            var locations = new List<Option> { new Option(0, "All locations") };
            locations.AddRange(WorkflowData.Locations.GetAll().Where(item => item.IsActive)
                .Select(item => new Option(item.LocationId, item.Name)));
            cmbLocation.DisplayMember = "Text";
            cmbLocation.DataSource = locations;

            dtpPickup.Value = DateTime.Today.AddDays(1);
            dtpReturn.Value = DateTime.Today.AddDays(2);
        }

        private static int? SelectedFilter(ComboBox combo)
        {
            var option = combo.SelectedItem as Option;
            return option == null || option.Id == 0 ? (int?)null : option.Id;
        }

        private void RefreshEquipment()
        {
            var previous = cmbEquipment.SelectedItem as Option;
            List<Option> options = manager.Search(SelectedFilter(cmbCategory), SelectedFilter(cmbLocation),
                    dtpPickup.Value.Date, dtpReturn.Value.Date, (int)numQuantity.Value, chkShowBooked.Checked)
                .Select(item => new Option(item.Equipment.EquipmentId, item.Equipment.AssetTag + " - " + item.Equipment.Name +
                    " (" + item.FreeUnits + " of " + item.Equipment.Quantity + " free)"))
                .ToList();
            // An empty list looks like a bug, so say why nothing is shown. Id 0 is never submitted.
            if (options.Count == 0)
                options.Add(new Option(0, NoEquipmentMessage()));
            cmbEquipment.DisplayMember = "Text";
            cmbEquipment.DataSource = options;
            Option match = previous == null ? null : options.FirstOrDefault(item => item.Id == previous.Id);
            if (match != null)
                cmbEquipment.SelectedItem = match;
        }

        private string NoEquipmentMessage()
        {
            if (dtpReturn.Value.Date < dtpPickup.Value.Date)
                return "Return date must be on or after the pickup date.";
            if (!chkShowBooked.Checked)
                return "No equipment available for these dates. Try other dates, or tick \"Include booked\".";
            return "No equipment matches these filters. Try All categories / All locations or a smaller quantity.";
        }

        private void LoadReservations()
        {
            int? selected = SelectedReservationId();
            Dictionary<int, string> borrowers = WorkflowData.Borrowers.GetAll().ToDictionary(item => item.BorrowerId, item => item.FullName);
            Dictionary<int, string> equipment = WorkflowData.Equipment.GetAll().ToDictionary(item => item.EquipmentId, item => item.Name);
            var ready = new HashSet<int>(manager.PromotableWaitlist().Select(item => item.ReservationId));

            grid.DataSource = manager.GetAll().OrderByDescending(item => item.ReservationId).Select(item => new
            {
                item.ReservationId,
                Borrower = borrowers.ContainsKey(item.BorrowerId) ? borrowers[item.BorrowerId] : "Unknown",
                Equipment = equipment.ContainsKey(item.EquipmentId) ? equipment[item.EquipmentId] : "Unknown",
                item.Quantity,
                Pickup = item.PickupDate.ToShortDateString(),
                Return = item.ReturnDate.ToShortDateString(),
                Status = item.Status.ToString(),
                Waitlist = ready.Contains(item.ReservationId) ? "Ready to promote" : string.Empty,
                item.Notes
            }).ToList();

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (selected.HasValue && (int)row.Cells["ReservationId"].Value == selected.Value)
                    grid.CurrentCell = row.Cells[0];
            }
        }

        private int? SelectedReservationId()
        {
            if (grid.SelectedRows.Count == 0 || grid.Columns["ReservationId"] == null)
                return null;
            return (int)grid.SelectedRows[0].Cells["ReservationId"].Value;
        }

        private void SubmitReservation(object sender, EventArgs e)
        {
            var borrower = cmbBorrower.SelectedItem as Option;
            var equipment = cmbEquipment.SelectedItem as Option;
            if (borrower == null || equipment == null || equipment.Id == 0)
            {
                Warn("Select a borrower and equipment. Tick \"Include booked\" to waitlist a booked item.", "Validation");
                return;
            }

            var reservation = new Reservation
            {
                BorrowerId = borrower.Id,
                EquipmentId = equipment.Id,
                Quantity = (int)numQuantity.Value,
                PickupDate = dtpPickup.Value.Date,
                ReturnDate = dtpReturn.Value.Date,
                Notes = txtNotes.Text.Trim()
            };

            bool canWaitlist;
            string error;
            bool saved = manager.Submit(reservation, out canWaitlist, out error);
            string success = "Reservation request submitted.";
            if (!saved && canWaitlist)
            {
                if (MessageBox.Show(error + Environment.NewLine + Environment.NewLine + "Add this request to the waitlist instead?",
                    "Item is booked", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                saved = manager.SubmitToWaitlist(reservation, out error);
                success = "Request added to the waitlist.";
            }
            if (!saved)
            {
                Warn(error, "Reservation not submitted");
                return;
            }

            MessageBox.Show(success, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtNotes.Clear();
            RefreshEquipment();
            LoadReservations();
        }

        private delegate bool StatusChange(int reservationId, out string error);

        private void ChangeSelected(StatusChange change, string result)
        {
            int? reservationId = SelectedReservationId();
            if (!reservationId.HasValue)
            {
                MessageBox.Show("Select a reservation row first.", "No reservation selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string error;
            if (!change(reservationId.Value, out error))
            {
                Warn(error, "Reservation not updated");
                return;
            }
            RefreshEquipment();
            LoadReservations();
            MessageBox.Show("Reservation #" + reservationId.Value + " " + result + ".", "Reservation updated",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void Warn(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private sealed class Option
        {
            public int Id { get; }
            public string Text { get; }

            public Option(int id, string text)
            {
                Id = id;
                Text = text;
            }
        }
    }
}
