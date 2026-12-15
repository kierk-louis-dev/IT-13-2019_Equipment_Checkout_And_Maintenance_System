using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class CheckoutForm : Form
    {
        private readonly CheckoutManager manager = new CheckoutManager();
        private readonly BorrowerManager borrowerManager = new BorrowerManager();
        private Borrower selectedBorrower;
        private int? reservationId;
        private List<ReservationOption> reservationOptions = new List<ReservationOption>();
        private ReservationOption selectedReservation;
        private int? lastCheckoutId;

        public CheckoutForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            colCondition.DataSource = new[] { EquipmentCondition.Excellent, EquipmentCondition.Good,
                EquipmentCondition.Fair, EquipmentCondition.Damaged };
            colCondition.ValueType = typeof(EquipmentCondition);
            LoadReservations();
            ResetDates();
            btnPrintSlip.Enabled = false;

            ResetBorrowerSearch();
            btnRemoveItem.Click += RemoveItem;
            btnConfirm.Click += ConfirmCheckout;
            btnCancel.Click += (sender, args) => ClearInputs();
            btnPrintSlip.Click += (sender, args) => ShowSlip(lastCheckoutId);
            btnBrowseReservation.Click += BrowseReservations;
            txtReservation.Click += BrowseReservations;
            cmbBorrower.TextUpdate += FilterBorrowers;
            cmbBorrower.SelectedIndexChanged += BorrowerChosen;
            cmbBorrower.KeyDown += (sender, args) => OnEnter(args, FindBorrower);
            VisibleChanged += (sender, args) =>
            {
                if (Visible && !reservationId.HasValue)
                    LoadReservations();
            };
            InitializeActiveCheckouts();
            InitializeInventory();
            FormNavigation.Wire(this);
        }

        private void OnEnter(KeyEventArgs args, EventHandler action)
        {
            if (args.KeyCode != Keys.Enter)
                return;
            args.SuppressKeyPress = true;
            action(this, EventArgs.Empty);
        }

        private const string NoReservationText = "No reservation selected";

        private void LoadReservations()
        {
            var options = new List<ReservationOption>();
            foreach (Reservation item in manager.ConfirmedReservations())
            {
                if (item.PickupDate.Date > DateTime.Today) continue;
                Borrower borrower = WorkflowData.Borrowers.GetById(item.BorrowerId);
                Equipment equipment = WorkflowData.Equipment.GetById(item.EquipmentId);
                options.Add(new ReservationOption(item.ReservationId, "#" + item.ReservationId + "  " +
                    (borrower?.FullName ?? "Unknown") + " - " + item.Quantity + " x " + (equipment?.Name ?? "Unknown") +
                    " (" + item.PickupDate.ToString("MMM d") + " to " + item.ReturnDate.ToString("MMM d") + ")")
                {
                    BorrowerName = borrower?.FullName ?? "Unknown",
                    EquipmentName = equipment?.Name ?? "Unknown",
                    Quantity = item.Quantity,
                    PickupDate = item.PickupDate.Date,
                    ReturnDate = item.ReturnDate.Date
                });
            }
            reservationOptions = options;
            if (!reservationId.HasValue)
                SetSelectedReservation(null);
        }

        private void SetSelectedReservation(ReservationOption option)
        {
            selectedReservation = option;
            txtReservation.Text = option == null ? NoReservationText : option.Text;
        }

        // Opens the reservation table dialog; the chosen row is loaded exactly as the old drop-down selection was.
        private void BrowseReservations(object sender, EventArgs e)
        {
            if (!fromReservation.Checked) return;
            LoadReservations();
            if (reservationOptions.Count == 0)
            {
                MessageBox.Show(this, "There are no confirmed reservations due for pickup today.",
                    "Confirmed reservations", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ReservationOption chosen = SearchPicker.Pick(this, "Confirmed reservations",
                "Search by reservation number, borrower, or equipment",
                reservationOptions,
                item => item.Id + " " + item.BorrowerName + " " + item.EquipmentName,
                string.Empty,
                new SearchPicker.Column<ReservationOption>("Res #", 60, item => "#" + item.Id),
                new SearchPicker.Column<ReservationOption>("Borrower", 170, item => item.BorrowerName),
                new SearchPicker.Column<ReservationOption>("Equipment", 200, item => item.EquipmentName),
                new SearchPicker.Column<ReservationOption>("Qty", 45, item => item.Quantity.ToString()),
                new SearchPicker.Column<ReservationOption>("Pickup", 80, item => item.PickupDate.ToString("MMM d")),
                new SearchPicker.Column<ReservationOption>("Return", 80, item => item.ReturnDate.ToString("MMM d")));
            if (chosen == null) return;

            SetSelectedReservation(chosen);
            ReservationChosen(this, EventArgs.Empty);
        }

        private void ResetDates()
        {
            dtpCheckoutDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(Math.Max(0, WorkflowData.CurrentPolicy().DefaultLoanDays));
        }

        private void ClearInputs()
        {
            ResetBorrowerSearch();
            walkIn.Checked = true;
            search.Clear();
            categories.SelectedIndex = 0;
            availableOnly.Checked = true;
            ForgetBorrower();
            dgvItems.Rows.Clear();
            SetSelectedReservation(null);
            ResetDates();
            RefreshStock();
            lblBName.Text = string.Empty;
        }

        // Editing the borrower ID invalidates the borrower and any reservation loaded for them.
        private void ForgetBorrower()
        {
            selectedBorrower = null;
            eligibleBorrower = false;
            btnConfirm.Enabled = false;
            lblBName.Text = string.Empty;
            if (reservationId.HasValue)
            {
                reservationId = null;
                SetSelectedReservation(null);
                dgvItems.Rows.Clear();
                ResetDates();
            }
        }

        private void ShowBorrower(Borrower borrower)
        {
            selectedBorrower = borrower;
            if (borrower == null)
            {
                lblBName.Text = "Borrower not found.";
                lblBName.ForeColor = Color.DarkRed;
                return;
            }

            bool eligible = borrowerManager.IsEligibleForCheckout(borrower);
            eligibleBorrower = eligible;
            RenderStock();
            int activeCheckouts = borrowerManager.ActiveCheckoutCount(borrower.BorrowerId);
            int effectiveLimit = borrowerManager.EffectiveBorrowingLimit(borrower);
            string checkoutLimit = effectiveLimit == 0 ? "No limit" : effectiveLimit.ToString();
            lblBName.Text = borrower.FullName + " - " + activeCheckouts + " of " +
                checkoutLimit + " checkouts in use" + (eligible ? string.Empty : " - NOT ELIGIBLE");
            lblBName.ForeColor = eligible ? Color.DarkGreen : Color.DarkRed;
        }

        private sealed class BorrowerOption
        {
            public Borrower Item { get; }
            public BorrowerOption(Borrower item) { Item = item; }
            public override string ToString() => Item.BorrowerCode + " - " + Item.FullName;
        }

        private BorrowerOption[] borrowerOptions;
        private bool filteringBorrowers;

        private void ResetBorrowerSearch()
        {
            borrowerOptions = WorkflowData.Borrowers.GetAll().OrderBy(item => item.FullName)
                .Select(item => new BorrowerOption(item)).ToArray();
            cmbBorrower.DroppedDown = false;
            cmbBorrower.Items.Clear();
            cmbBorrower.Items.AddRange(borrowerOptions);
            cmbBorrower.SelectedIndex = -1;
            cmbBorrower.Text = string.Empty;
        }

        private void FilterBorrowers(object sender, EventArgs e)
        {
            ForgetBorrower();
            filteringBorrowers = true;
            try
            {
                if (FilterOptions(cmbBorrower, borrowerOptions) == 0)
                {
                    lblBName.ForeColor = Color.DarkRed;
                    lblBName.Text = "No matching borrowers.";
                }
            }
            finally
            {
                filteringBorrowers = false;
            }
        }

        private void BorrowerChosen(object sender, EventArgs e)
        {
            if (filteringBorrowers || !(cmbBorrower.SelectedItem is BorrowerOption option))
                return;
            if (selectedBorrower?.BorrowerId != option.Item.BorrowerId)
                ForgetBorrower();
            ShowBorrower(option.Item);
        }

        private void FindBorrower(object sender, EventArgs e)
        {
            string typed = cmbBorrower.Text.Trim();
            var match = borrowerOptions.FirstOrDefault(option =>
                string.Equals(option.Item.BorrowerCode, typed, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(option.ToString(), typed, StringComparison.OrdinalIgnoreCase));
            if (match == null && typed.Length > 0 && cmbBorrower.Items.Count == 1)
                match = (BorrowerOption)cmbBorrower.Items[0];
            if (match == null)
            {
                FilterBorrowers(sender, e);
                return;
            }
            cmbBorrower.DroppedDown = false;
            cmbBorrower.SelectedItem = match;
            BorrowerChosen(sender, e);
        }

        private static int FilterOptions(ComboBox combo, object[] options)
        {
            string input = combo.Text;
            int caret = combo.SelectionStart;
            var matches = options.Where(option =>
                option.ToString().IndexOf(input.Trim(), StringComparison.OrdinalIgnoreCase) >= 0).ToArray();

            // Close the list while it still has items. Closing an emptied, open list
            // throws ArgumentOutOfRangeException.
            if (matches.Length == 0)
                combo.DroppedDown = false;

            combo.BeginUpdate();
            try
            {
                combo.Items.Clear();
                combo.Items.AddRange(matches);
            }
            finally
            {
                combo.EndUpdate();
            }
            if (matches.Length > 0)
                combo.DroppedDown = true;
            combo.Text = input;
            combo.Select(caret, 0);
            return matches.Length;
        }

        internal bool LoadReservation(int id)
        {
            fromReservation.Checked = true;
            var option = reservationOptions.FirstOrDefault(item => item.Id == id);
            if (option == null)
            {
                Warn("This reservation is no longer available for checkout.", "Reservation");
                return false;
            }
            SetSelectedReservation(option);
            ReservationChosen(this, EventArgs.Empty);
            return reservationId == id;
        }

        private void ReservationChosen(object sender, EventArgs e)
        {
            var option = selectedReservation;
            if (option == null || !option.Id.HasValue)
            {
                if (reservationId.HasValue)
                {
                    ForgetBorrower();
                    ResetBorrowerSearch();
                    RefreshStock();
                }
                return;
            }

            Reservation reservation = WorkflowData.Reservations.GetById(option.Id.Value);
            Borrower borrower = reservation == null ? null : WorkflowData.Borrowers.GetById(reservation.BorrowerId);
            Equipment equipment = reservation == null ? null : WorkflowData.Equipment.GetById(reservation.EquipmentId);
            if (borrower == null || equipment == null)
            {
                Warn("That reservation could not be loaded.", "Reservation");
                return;
            }

            reservationId = null;
            ResetBorrowerSearch();
            cmbBorrower.SelectedItem = borrowerOptions.FirstOrDefault(entry => entry.Item.BorrowerId == borrower.BorrowerId);
            dgvItems.Rows.Clear();
            reservationId = reservation.ReservationId;
            SetSelectedReservation(option);
            ResetDates();
            if (reservation.ReturnDate.Date >= DateTime.Today)
                dtpDueDate.Value = reservation.ReturnDate.Date;
            AddRow(equipment, reservation.Quantity);
            dgvItems.Rows[0].Cells[colQuantity.Index].ReadOnly = true;
            RefreshStock();
        }

        private void AddRow(Equipment equipment, int quantity)
        {
            EquipmentCondition condition = equipment.Condition == EquipmentCondition.Missing
                ? EquipmentCondition.Good : equipment.Condition;
            int index = dgvItems.Rows.Add(equipment.AssetTag, equipment.Name, quantity.ToString(), condition,
                string.Join("; ", CheckoutManager.SuggestedAccessories(equipment.Category)));
            dgvItems.Rows[index].Tag = equipment.EquipmentId;
        }

        private void RemoveItem(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null)
            {
                Warn("Select an item to remove.", "Validation");
                return;
            }
            if (!dgvItems.EndEdit()) return;
            if (reservationId.HasValue && dgvItems.CurrentRow.Index == 0) return;
            dgvItems.Rows.Remove(dgvItems.CurrentRow);
            RenderStock();
        }

        private void ConfirmCheckout(object sender, EventArgs e)
        {
            if (!dgvItems.EndEdit() || !btnConfirm.Enabled) return;
            if (selectedBorrower == null)
            {
                Warn("Select a borrower from the dropdown first.", "Checkout not completed");
                return;
            }

            var lines = new List<CheckoutLine>();
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                int quantity;
                if (!int.TryParse(Convert.ToString(row.Cells[colQuantity.Index].Value), out quantity) || quantity < 1)
                {
                    Warn("Enter a whole number of 1 or more for every quantity.", "Checkout not completed");
                    return;
                }
                lines.Add(new CheckoutLine
                {
                    EquipmentId = (int)row.Tag,
                    Quantity = quantity,
                    Condition = (EquipmentCondition)row.Cells[colCondition.Index].Value,
                    Accessories = CheckoutManager.ParseAccessories(Convert.ToString(row.Cells[colAccessories.Index].Value))
                });
            }

            foreach (var line in lines)
            {
                var asset = WorkflowData.Equipment.GetById(line.EquipmentId);
                var available = UnitTracking.Available(line.EquipmentId, dtpDueDate.Value.Date);
                if (available.Length < line.Quantity)
                {
                    RefreshStock();
                    Warn("Too few physical units are free. Review the dates and quantity.", "Checkout not completed");
                    return;
                }
                var picker = new CheckedListBox { CheckOnClick = true, Height = 210, HorizontalScrollbar = true };
                foreach (var unit in available)
                    picker.Items.Add($"{asset.AssetTag}-{unit.Number:D3}    {unit.Serial}", available.Length == line.Quantity);
                if (!Dialogs.Show(this, "Issue units — " + asset.Name, line == lines.Last() ? "Confirm issue" : "Continue", () =>
                {
                    if (picker.CheckedIndices.Count != line.Quantity) return $"Choose exactly {line.Quantity} unit(s).";
                    line.UnitNumbers = picker.CheckedIndices.Cast<int>().Select(index => available[index].Number).ToArray();
                    return null;
                }, new Dialogs.Field($"Select {line.Quantity} unit(s) for {selectedBorrower.FullName}", picker))) return;
            }
            Checkout checkout;
            string error;
            if (!manager.CompleteCheckout(selectedBorrower.BorrowerId, lines, dtpCheckoutDate.Value.Date,
                dtpDueDate.Value.Date, reservationId, out checkout, out error))
            {
                RefreshStock();
                Warn(error, "Checkout not completed");
                return;
            }

            lastCheckoutId = checkout.CheckoutId;
            btnPrintSlip.Enabled = true;
            ClearInputs();
            LoadReservations();
            activeSearch.Clear();
            activeStatus.SelectedIndex = 0;
            RefreshActiveCheckouts(checkout.CheckoutId);
            if (MessageBox.Show("Checkout #" + checkout.CheckoutId + " recorded. Open the checkout slip to print?", "Success",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                ShowSlip(checkout.CheckoutId);
        }

        private void ShowSlip(int? checkoutId)
        {
            if (!checkoutId.HasValue)
                return;
            try
            {
                using (PrintDocument document = CheckoutSlip.Create(checkoutId.Value))
                using (var preview = new PrintPreviewDialog { Document = document, Width = 900, Height = 700 })
                    preview.ShowDialog(this);
            }
            catch (InvalidPrinterException ex)
            {
                Warn("No usable printer is installed. " + ex.Message, "Print slip");
            }
            catch (Exception ex)
            {
                Warn("The slip could not be printed: " + ex.Message, "Print slip");
            }
        }

        private static void Warn(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private sealed class ReservationOption
        {
            public int? Id { get; }
            public string Text { get; }
            public string BorrowerName { get; set; }
            public string EquipmentName { get; set; }
            public int Quantity { get; set; }
            public DateTime PickupDate { get; set; }
            public DateTime ReturnDate { get; set; }

            public ReservationOption(int? id, string text)
            {
                Id = id;
                Text = text;
            }
        }
    }
}