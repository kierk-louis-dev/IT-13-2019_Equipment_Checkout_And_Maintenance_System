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

        private int editingId;
        private Dictionary<int, Reservation> records = new Dictionary<int, Reservation>();

        public ReservationForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            cmbStatus.Items.AddRange(new object[] { "All statuses", ReservationStatus.Confirmed,
                ReservationStatus.Waitlisted, ReservationStatus.Cancelled, ReservationStatus.Fulfilled,
                ReservationStatus.Pending, ReservationStatus.Declined });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.SelectedIndexChanged += (sender, args) => LoadReservations();
            grid.SelectionChanged += (sender, args) => UpdateActions();
            Activated += (sender, args) => UpdateActions();
            LoadOptions();
            RefreshEquipment();
            LoadReservations();

            cmbCategory.SelectedIndexChanged += (sender, args) => RefreshEquipment();
            cmbLocation.SelectedIndexChanged += (sender, args) => RefreshEquipment();
            dtpPickup.ValueChanged += (sender, args) => RefreshEquipment();
            dtpReturn.ValueChanged += (sender, args) => RefreshEquipment();
            numQuantity.ValueChanged += (sender, args) => RefreshEquipment();
            var review = new Button { Name = "btnRequestReview", Text = "Submit for review", Left = 465,
                Top = 148, Width = 180, Height = 30 };
            pnlRequest.Controls.Add(review);
            review.Click += SubmitReservation;
            btnSubmit.Click += SubmitReservation;
            btnClear.Click += (sender, args) => ResetEditor();
            btnEdit.Click += (sender, args) =>
            {
                if (NeedsReview()) ChangeSelected(manager.Confirm, "confirmed");
                else EditSelected();
            };
            btnCheckout.Click += (sender, args) =>
            {
                if (NeedsReview()) ChangeSelected(manager.Decline, "declined");
                else
                {
                    Reservation record = SelectedRecord();
                    if (record == null) return;
                    if (record.PickupDate.Date > DateTime.Today)
                    {
                        MessageBox.Show($"Reservation #{record.ReservationId} is confirmed for pickup from " +
                            $"{record.PickupDate:MMM d, yyyy} through {record.ReturnDate:MMM d, yyyy}.\n\n" +
                            "For pickup today, select Edit Reservation, change the pickup date to today and save. " +
                            "EquipTrack will check availability again.",
                            "Pickup starts later", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    FormNavigation.Navigate(this, "Checkout", record.ReservationId);
                }
            };
            btnCancelReservation.Click += (sender, args) =>
            {
                if (MessageBox.Show("Cancel reservation #" + SelectedReservationId() + "?", "Cancel Reservation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    ChangeSelected(manager.Cancel, "cancelled");
            };
            FormNavigation.Wire(this);
            foreach (Button button in new[] { btnEdit, btnCheckout, btnCancelReservation })
                button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(button.BackColor, 0.2F);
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

            ResetDates();
        }

        private void ResetDates()
        {
            dtpPickup.Value = DateTime.Today;
            dtpReturn.Value = dtpPickup.Value.AddDays(1);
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
                    dtpPickup.Value.Date, dtpReturn.Value.Date, (int)numQuantity.Value, true, editingId)
                // Free items first, so the default choice can be booked right away.
                .OrderBy(item => item.FreeUnits < (int)numQuantity.Value)
                .Select(item => new Option(item.Equipment.EquipmentId, item.Equipment.AssetTag + " - " + item.Equipment.Name +
                    " (" + item.FreeUnits + " of " + item.Equipment.Quantity + " free)" +
                    (item.FreeUnits < (int)numQuantity.Value ? " - not available" : "")))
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
            return "No equipment matches these filters. Try All categories / All locations or a smaller quantity.";
        }

        private void LoadReservations()
        {
            int? selected = SelectedReservationId();
            Dictionary<int, string> borrowers = WorkflowData.Borrowers.GetAll().ToDictionary(item => item.BorrowerId, item => item.FullName);
            Dictionary<int, string> equipment = WorkflowData.Equipment.GetAll().ToDictionary(item => item.EquipmentId, item => item.Name);
            var ready = new HashSet<int>(manager.PromotableWaitlist().Select(item => item.ReservationId));

            records = manager.GetAll().ToDictionary(item => item.ReservationId);
            grid.DataSource = records.Values.Where(item => cmbStatus.SelectedIndex == 0 ||
                item.Status == (ReservationStatus)cmbStatus.SelectedItem).OrderByDescending(item => item.ReservationId).Select(item => new
            {
                item.ReservationId,
                Borrower = borrowers.ContainsKey(item.BorrowerId) ? borrowers[item.BorrowerId] : "Unknown",
                Equipment = equipment.ContainsKey(item.EquipmentId) ? equipment[item.EquipmentId] : "Unknown",
                item.Quantity,
                Pickup = item.PickupDate.ToShortDateString(),
                Return = item.ReturnDate.ToShortDateString(),
                Status = item.Status + (ready.Contains(item.ReservationId) ? " (ready)" : string.Empty),
                item.Notes
            }).ToList();

            if (grid.Columns["ReservationId"] != null)
                grid.Columns["ReservationId"].HeaderText = "ID";
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (selected.HasValue && (int)row.Cells["ReservationId"].Value == selected.Value)
                    grid.CurrentCell = row.Cells[0];
            }
            UpdateActions();
        }

        private Reservation SelectedRecord()
        {
            records.TryGetValue(SelectedReservationId() ?? 0, out Reservation record);
            return record;
        }

        private bool NeedsReview()
        {
            var status = SelectedRecord()?.Status;
            return status == ReservationStatus.Pending || status == ReservationStatus.Waitlisted;
        }

        private void UpdateActions()
        {
            Reservation record = SelectedRecord();
            bool review = NeedsReview();
            bool confirmed = record?.Status == ReservationStatus.Confirmed;
            bool active = confirmed && record.ReturnDate.Date >= DateTime.Today;
            btnEdit.Text = review ? "Confirm" : "Edit Reservation";
            btnCheckout.Text = review ? "Decline"
                : confirmed && !active ? "Pickup expired"
                : active && record.PickupDate.Date > DateTime.Today ? $"Checkout opens {record.PickupDate:MMM d}"
                : "Proceed to Checkout";
            btnEdit.Enabled = editingId == 0 && (active || review);
            btnCheckout.Enabled = editingId == 0 && (review || active);
            btnCancelReservation.Enabled = editingId == 0 && (confirmed || review);
        }

        private void ResetEditor()
        {
            editingId = 0;
            lblTitle.Text = "Reservation Management";
            pnlRequest.Controls["btnRequestReview"].Enabled = true;
            btnSubmit.Text = "Confirm Reservation";
            btnClear.Text = "Clear";
            cmbBorrower.SelectedIndex = -1;
            cmbCategory.SelectedIndex = cmbLocation.SelectedIndex = 0;
            numQuantity.Value = 1;
            ResetDates();
            txtNotes.Clear();
            RefreshEquipment();
            cmbEquipment.SelectedIndex = -1;
            UpdateActions();
        }

        private void EditSelected()
        {
            Reservation record = SelectedRecord();
            if (record == null || record.Status != ReservationStatus.Confirmed) return;
            editingId = record.ReservationId;
            lblTitle.Text = "Edit Reservation #" + editingId;
            pnlRequest.Controls["btnRequestReview"].Enabled = false;
            btnSubmit.Text = "Save Changes";
            btnClear.Text = "Discard";
            cmbCategory.SelectedIndex = cmbLocation.SelectedIndex = 0;
            dtpPickup.Value = record.PickupDate;
            dtpReturn.Value = record.ReturnDate;
            numQuantity.Value = record.Quantity;
            txtNotes.Text = record.Notes;
            RefreshEquipment();
            cmbBorrower.SelectedItem = cmbBorrower.Items.Cast<Option>().FirstOrDefault(item => item.Id == record.BorrowerId);
            cmbEquipment.SelectedItem = cmbEquipment.Items.Cast<Option>().FirstOrDefault(item => item.Id == record.EquipmentId);
            UpdateActions();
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
                Warn("Select a borrower and equipment.", "Validation");
                return;
            }

            var reservation = new Reservation
            {
                ReservationId = editingId,
                BorrowerId = borrower.Id,
                EquipmentId = equipment.Id,
                Quantity = (int)numQuantity.Value,
                PickupDate = dtpPickup.Value.Date,
                ReturnDate = dtpReturn.Value.Date,
                Notes = txtNotes.Text.Trim()
            };

            bool canWaitlist;
            string error;
            bool pending = editingId == 0 && sender != btnSubmit;
            bool saved = manager.Save(reservation, false, out canWaitlist, out error, pending);
            string success = pending ? "Request pending staff approval." : editingId == 0 ? "Reservation confirmed." : "Reservation updated.";
            if (!saved && canWaitlist)
            {
                if (MessageBox.Show(error + Environment.NewLine + Environment.NewLine + "Add this request to the waitlist instead?",
                    "Item is booked", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                saved = manager.Save(reservation, true, out canWaitlist, out error);
                success = "Request added to the waitlist.";
            }
            if (!saved)
            {
                Warn(error, "Reservation not saved");
                return;
            }

            MessageBox.Show(success, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetEditor();
            if (cmbStatus.SelectedIndex != 0) cmbStatus.SelectedIndex = 0;
            else LoadReservations();
            foreach (DataGridViewRow row in grid.Rows)
                if ((int)row.Cells["ReservationId"].Value == reservation.ReservationId)
                    grid.CurrentCell = row.Cells[0];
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
