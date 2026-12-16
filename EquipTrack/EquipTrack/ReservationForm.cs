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
        private Option selectedBorrower;
        private TypeaheadBox<Models.Borrower> borrowerSuggestions;
        private Option selectedEquipment;
        private TypeaheadBox<EquipmentAvailability> equipmentSuggestions;
        private List<EquipmentAvailability> equipmentResults = new List<EquipmentAvailability>();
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
            borrowerSuggestions = new TypeaheadBox<Models.Borrower>(txtBorrower,
                ActiveBorrowers,
                BorrowerText,
                item => item.BorrowerCode + " " + BorrowerManager.FormatNameForDisplay(item.FullName),
                item => SetBorrower(new Option(item.BorrowerId, BorrowerText(item))),
                () =>
                {
                    // Typed text that was not picked from the suggestions: clear it, or go back to the last pick.
                    if (txtBorrower.Text.Trim().Length == 0)
                        SetBorrower(null);
                    else
                        SetBorrower(selectedBorrower);
                });
            btnPickBorrower.Click += (sender, args) => PickBorrower();
            equipmentSuggestions = new TypeaheadBox<EquipmentAvailability>(txtEquipment,
                () => equipmentResults,
                item => EquipmentOption(item).Text,
                item => item.Equipment.AssetTag + " " + item.Equipment.Name,
                item => SetEquipment(EquipmentOption(item)),
                () =>
                {
                    // Typed text that was not picked from the suggestions: clear it, or go back to the last pick.
                    if (txtEquipment.Text.Trim().Length == 0)
                        SetEquipment(null);
                    else
                        SetEquipment(selectedEquipment);
                });
            btnPickEquipment.Click += (sender, args) => PickEquipment();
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
            btnEditStatus.Click += (sender, args) => EditStatus();
            btnCancelReservation.Click += (sender, args) =>
            {
                if (MessageBox.Show("Cancel reservation #" + SelectedReservationId() + "?", "Cancel Reservation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    ChangeSelected(manager.Cancel, "cancelled");
            };
            FormNavigation.Wire(this);
            foreach (Button button in new[] { btnEditStatus, btnEdit, btnCheckout, btnCancelReservation })
                button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(button.BackColor, 0.2F);
        }

        private void LoadOptions()
        {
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

        private void SetBorrower(Option borrower)
        {
            selectedBorrower = borrower;
            string text = borrower == null ? string.Empty : borrower.Text;
            if (borrowerSuggestions != null)
                borrowerSuggestions.SetText(text);
            else
                txtBorrower.Text = text;
        }

        /// <summary>"BRW-1022 - Juan, Kierk Louis": the name in the same style as the Borrowers table.</summary>
        private static string BorrowerText(Models.Borrower borrower)
        {
            return borrower.BorrowerCode + " - " + BorrowerManager.FormatNameForDisplay(borrower.FullName);
        }

        private static IList<Models.Borrower> ActiveBorrowers()
        {
            return WorkflowData.Borrowers.GetAll()
                .Where(item => item.IsActive)
                .OrderBy(item => BorrowerManager.FormatNameForDisplay(item.FullName))
                .ToList();
        }

        /// <summary>Pop-up table of active borrowers (replaces the old drop-down).</summary>
        private void PickBorrower()
        {
            IList<Models.Borrower> borrowers = ActiveBorrowers();

            Models.Borrower chosen = SearchPicker.Pick(this, "Select Borrower", "Search by borrower ID or name:",
                borrowers,
                item => item.BorrowerCode + " " + BorrowerManager.FormatNameForDisplay(item.FullName),
                string.Empty,
                new SearchPicker.Column<Models.Borrower>("Borrower ID", 120, item => item.BorrowerCode),
                new SearchPicker.Column<Models.Borrower>("Full name", 260, item => BorrowerManager.FormatNameForDisplay(item.FullName)));

            if (chosen != null)
                SetBorrower(new Option(chosen.BorrowerId, BorrowerText(chosen)));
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

        private static string EquipmentText(EquipmentAvailability item)
        {
            return item.Equipment.AssetTag + " - " + item.Equipment.Name +
                " (" + item.FreeUnits + " of " + item.Equipment.Quantity + " free)";
        }

        private Option EquipmentOption(EquipmentAvailability item)
        {
            return new Option(item.Equipment.EquipmentId, EquipmentText(item) +
                (item.FreeUnits < (int)numQuantity.Value ? " - not available" : ""));
        }

        private void SetEquipment(Option equipment)
        {
            selectedEquipment = equipment;
            string text = equipment == null ? string.Empty : equipment.Text;
            if (equipmentSuggestions != null)
                equipmentSuggestions.SetText(text);
            else
                txtEquipment.Text = text;
        }

        private void RefreshEquipment()
        {
            int quantity = (int)numQuantity.Value;
            equipmentResults = manager.Search(SelectedFilter(cmbCategory), SelectedFilter(cmbLocation),
                    dtpPickup.Value.Date, dtpReturn.Value.Date, quantity, true, editingId)
                // Free items first, so the ones that can be booked right away are at the top.
                .OrderBy(item => item.FreeUnits < quantity)
                .ToList();

            // Keep the current pick only while it is still in the results; refresh its free-unit count.
            if (selectedEquipment != null)
            {
                EquipmentAvailability match = equipmentResults.FirstOrDefault(item => item.Equipment.EquipmentId == selectedEquipment.Id);
                SetEquipment(match == null ? null : new Option(match.Equipment.EquipmentId, EquipmentText(match) +
                    (match.FreeUnits < quantity ? " - not available" : "")));
            }
        }

        /// <summary>Pop-up table of equipment for the chosen dates and quantity (replaces the old drop-down).</summary>
        private void PickEquipment()
        {
            if (equipmentResults.Count == 0)
            {
                MessageBox.Show(this, NoEquipmentMessage(), "Select Equipment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int quantity = (int)numQuantity.Value;
            EquipmentAvailability chosen = SearchPicker.Pick(this, "Select Equipment",
                "Search by asset tag or equipment name:",
                equipmentResults,
                item => item.Equipment.AssetTag + " " + item.Equipment.Name,
                string.Empty,
                new SearchPicker.Column<EquipmentAvailability>("Asset tag", 100, item => item.Equipment.AssetTag),
                new SearchPicker.Column<EquipmentAvailability>("Equipment", 240, item => item.Equipment.Name),
                new SearchPicker.Column<EquipmentAvailability>("Free units", 110, item => item.FreeUnits + " of " + item.Equipment.Quantity + " free"),
                new SearchPicker.Column<EquipmentAvailability>("Availability", 110, item => item.FreeUnits < quantity ? "Not available" : "Available"));

            if (chosen != null)
                SetEquipment(new Option(chosen.Equipment.EquipmentId, EquipmentText(chosen) +
                    (chosen.FreeUnits < quantity ? " - not available" : "")));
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
            Dictionary<int, string> borrowers = WorkflowData.Borrowers.GetAll().ToDictionary(item => item.BorrowerId, item => BorrowerManager.FormatNameForDisplay(item.FullName));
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
            btnEditStatus.Enabled = editingId == 0 && record != null && record.Status != ReservationStatus.Fulfilled;
        }

        private void ResetEditor()
        {
            editingId = 0;
            lblTitle.Text = "Reservation Management";
            btnSubmit.Text = "Add";
            btnClear.Text = "Clear";
            SetBorrower(null);
            cmbCategory.SelectedIndex = cmbLocation.SelectedIndex = 0;
            numQuantity.Value = 1;
            ResetDates();
            txtNotes.Clear();
            SetEquipment(null);
            RefreshEquipment();
            UpdateActions();
        }

        private void EditSelected()
        {
            Reservation record = SelectedRecord();
            if (record == null || record.Status != ReservationStatus.Confirmed) return;
            editingId = record.ReservationId;
            lblTitle.Text = "Edit Reservation #" + editingId;
            btnSubmit.Text = "Save Changes";
            btnClear.Text = "Discard";
            cmbCategory.SelectedIndex = cmbLocation.SelectedIndex = 0;
            dtpPickup.Value = record.PickupDate;
            dtpReturn.Value = record.ReturnDate;
            numQuantity.Value = record.Quantity;
            txtNotes.Text = record.Notes;
            RefreshEquipment();
            Models.Borrower editBorrower = WorkflowData.Borrowers.GetAll().FirstOrDefault(item => item.BorrowerId == record.BorrowerId);
            SetBorrower(editBorrower == null ? null : new Option(editBorrower.BorrowerId, BorrowerText(editBorrower)));
            EquipmentAvailability editEquipment = equipmentResults.FirstOrDefault(item => item.Equipment.EquipmentId == record.EquipmentId);
            SetEquipment(editEquipment == null ? null : new Option(editEquipment.Equipment.EquipmentId, EquipmentText(editEquipment) +
                (editEquipment.FreeUnits < record.Quantity ? " - not available" : "")));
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
            var borrower = selectedBorrower;
            var equipment = selectedEquipment;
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
            bool saved = manager.Save(reservation, false, out canWaitlist, out error);
            string success = editingId == 0 ? "Reservation added with status Pending." : "Reservation updated.";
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

        // Lets staff move the selected reservation to another status (Pending, Confirmed, Waitlisted, Declined or Cancelled).
        private void EditStatus()
        {
            Reservation record = SelectedRecord();
            if (record == null)
            {
                MessageBox.Show("Select a reservation row first.", "No reservation selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ReservationStatus? chosen = PickStatus(record);
            if (!chosen.HasValue)
                return;
            ReservationStatus target = chosen.Value;
            ChangeSelected((int id, out string error) => manager.SetStatus(id, target, out error), "changed to " + target);
        }

        private ReservationStatus? PickStatus(Reservation record)
        {
            using (var dialog = new Form())
            {
                dialog.Text = "Edit Status";
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.MaximizeBox = dialog.MinimizeBox = dialog.ShowInTaskbar = false;
                dialog.ClientSize = new Size(340, 160);
                dialog.Font = Font;

                var info = new Label
                {
                    Text = "Reservation #" + record.ReservationId + Environment.NewLine + "Current status: " + record.Status,
                    Location = new Point(16, 14),
                    AutoSize = true
                };
                var prompt = new Label { Text = "New status:", Location = new Point(16, 64), AutoSize = true };
                var combo = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Location = new Point(16, 86),
                    Size = new Size(308, 24),
                    AccessibleName = "New reservation status"
                };
                foreach (ReservationStatus status in new[] { ReservationStatus.Pending, ReservationStatus.Confirmed,
                    ReservationStatus.Waitlisted, ReservationStatus.Declined, ReservationStatus.Cancelled })
                    if (status != record.Status)
                        combo.Items.Add(status);
                combo.SelectedIndex = 0;

                var ok = new Button { Text = "Save", DialogResult = DialogResult.OK, Location = new Point(166, 120), Size = new Size(76, 28) };
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(248, 120), Size = new Size(76, 28) };
                dialog.AcceptButton = ok;
                dialog.CancelButton = cancel;
                dialog.Controls.AddRange(new Control[] { info, prompt, combo, ok, cancel });

                return dialog.ShowDialog(this) == DialogResult.OK && combo.SelectedItem != null
                    ? (ReservationStatus?)combo.SelectedItem : null;
            }
        }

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
