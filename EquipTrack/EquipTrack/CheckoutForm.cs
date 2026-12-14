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
            btnAddItem.Click += AddEquipment;
            btnRemoveItem.Click += RemoveItem;
            btnConfirm.Click += ConfirmCheckout;
            btnCancel.Click += (sender, args) => ClearInputs();
            btnPrintSlip.Click += (sender, args) => ShowSlip(lastCheckoutId);
            cmbReservation.SelectionChangeCommitted += ReservationChosen;
            cmbBorrower.TextUpdate += FilterBorrowers;
            cmbBorrower.SelectedIndexChanged += BorrowerChosen;
            cmbBorrower.KeyDown += (sender, args) => OnEnter(args, FindBorrower);
            ResetEquipmentSearch();
            cmbEquipment.TextUpdate += FilterEquipment;
            cmbEquipment.KeyDown += (sender, args) => OnEnter(args, AddEquipment);
            VisibleChanged += (sender, args) =>
            {
                if (Visible && !reservationId.HasValue)
                    LoadReservations();
            };
            InitializeActiveCheckouts();
            FormNavigation.Wire(this);
        }

        private void OnEnter(KeyEventArgs args, EventHandler action)
        {
            if (args.KeyCode != Keys.Enter)
                return;
            args.SuppressKeyPress = true;
            action(this, EventArgs.Empty);
        }

        private void LoadReservations()
        {
            var options = new List<ReservationOption> { new ReservationOption(null, "None (walk-in checkout)") };
            foreach (Reservation item in manager.ConfirmedReservations())
            {
                Borrower borrower = WorkflowData.Borrowers.GetById(item.BorrowerId);
                Equipment equipment = WorkflowData.Equipment.GetById(item.EquipmentId);
                options.Add(new ReservationOption(item.ReservationId, "#" + item.ReservationId + "  " +
                    (borrower?.FullName ?? "Unknown") + " - " + item.Quantity + " x " + (equipment?.Name ?? "Unknown") +
                    " (" + item.PickupDate.ToString("MMM d") + " to " + item.ReturnDate.ToString("MMM d") + ")"));
            }
            cmbReservation.DisplayMember = "Text";
            cmbReservation.DataSource = options;
        }

        private void ResetDates()
        {
            dtpCheckoutDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(Math.Max(0, WorkflowData.CurrentPolicy().DefaultLoanDays));
        }

        private void ClearInputs()
        {
            ResetBorrowerSearch();
            ResetEquipmentSearch();
            ForgetBorrower();
            dgvItems.Rows.Clear();
            cmbReservation.SelectedIndex = 0;
            ResetDates();
            lblBName.Text = string.Empty;
        }

        // Editing the borrower ID invalidates the borrower and any reservation loaded for them.
        private void ForgetBorrower()
        {
            selectedBorrower = null;
            lblBName.Text = string.Empty;
            if (reservationId.HasValue)
            {
                reservationId = null;
                cmbReservation.SelectedIndex = 0;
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

        private sealed class EquipmentOption
        {
            public Equipment Item { get; }
            public EquipmentOption(Equipment item) { Item = item; }
            public override string ToString() => Item.AssetTag + " - " + Item.Name;
        }

        private EquipmentOption[] equipmentOptions;

        private void ResetEquipmentSearch()
        {
            equipmentOptions = WorkflowData.Equipment.GetAll().OrderBy(item => item.AssetTag)
                .Select(item => new EquipmentOption(item)).ToArray();
            cmbEquipment.DroppedDown = false;
            cmbEquipment.Items.Clear();
            cmbEquipment.Items.AddRange(equipmentOptions);
            cmbEquipment.SelectedIndex = -1;
            cmbEquipment.Text = string.Empty;
            lblItemHint.Text = equipmentOptions.Length == 0 ? "No equipment found." : "Select an item to add.";
        }

        private void FilterEquipment(object sender, EventArgs e)
        {
            lblItemHint.Text = FilterOptions(cmbEquipment, equipmentOptions) == 0
                ? "No matching equipment." : "Select an item to add.";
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
            var option = cmbReservation.Items.Cast<ReservationOption>().FirstOrDefault(item => item.Id == id);
            if (option == null)
            {
                Warn("This reservation is no longer available for checkout.", "Reservation");
                return false;
            }
            cmbReservation.SelectedItem = option;
            ReservationChosen(this, EventArgs.Empty);
            return reservationId == id;
        }

        private void ReservationChosen(object sender, EventArgs e)
        {
            var option = cmbReservation.SelectedItem as ReservationOption;
            if (option == null || !option.Id.HasValue)
            {
                if (reservationId.HasValue)
                {
                    reservationId = null;
                    dgvItems.Rows.Clear();
                    ResetDates();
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
            cmbReservation.SelectedItem = option;
            ResetDates();
            if (reservation.ReturnDate.Date >= DateTime.Today)
                dtpDueDate.Value = reservation.ReturnDate.Date;
            AddRow(equipment, reservation.Quantity);
        }

        private void AddRow(Equipment equipment, int quantity)
        {
            EquipmentCondition condition = equipment.Condition == EquipmentCondition.Missing
                ? EquipmentCondition.Good : equipment.Condition;
            int index = dgvItems.Rows.Add(equipment.AssetTag, equipment.Name, quantity.ToString(), condition,
                string.Join("; ", CheckoutManager.SuggestedAccessories(equipment.Category)));
            dgvItems.Rows[index].Tag = equipment.EquipmentId;
        }

        private void AddEquipment(object sender, EventArgs e)
        {
            string typed = cmbEquipment.Text.Trim();
            var match = equipmentOptions.FirstOrDefault(option =>
                string.Equals(option.Item.AssetTag, typed, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(option.ToString(), typed, StringComparison.OrdinalIgnoreCase));
            if (match == null && typed.Length > 0 && cmbEquipment.Items.Count == 1 &&
                cmbEquipment.Items[0].ToString().IndexOf(typed, StringComparison.OrdinalIgnoreCase) >= 0)
                match = (EquipmentOption)cmbEquipment.Items[0];

            if (match == null)
            {
                cmbEquipment.Focus();
                FilterEquipment(sender, e);
                return;
            }
            cmbEquipment.DroppedDown = false;
            Equipment equipment = WorkflowData.Equipment.GetById(match.Item.EquipmentId);
            if (equipment == null)
            {
                ResetEquipmentSearch();
                Warn("That equipment is no longer in the catalog.", "Item not added");
                return;
            }
            TryAddEquipment(equipment);
        }

        private void TryAddEquipment(Equipment equipment)
        {
            if (dgvItems.Rows.Cast<DataGridViewRow>().Any(row => (int)row.Tag == equipment.EquipmentId))
            {
                Warn(equipment.Name + " is already listed. Change its quantity in the table.", "Validation");
                return;
            }

            string error;
            if (!manager.ValidateItem(equipment, 1, dtpCheckoutDate.Value.Date, dtpDueDate.Value.Date, reservationId ?? 0, out error))
            {
                Warn(error, "Item not added");
                return;
            }
            AddRow(equipment, 1);
            ResetEquipmentSearch();
            cmbEquipment.Focus();
        }

        private void RemoveItem(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null)
            {
                Warn("Select an item to remove.", "Validation");
                return;
            }
            dgvItems.EndEdit();
            dgvItems.Rows.Remove(dgvItems.CurrentRow);
        }

        private void ConfirmCheckout(object sender, EventArgs e)
        {
            dgvItems.EndEdit();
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

            Checkout checkout;
            string error;
            if (!manager.CompleteCheckout(selectedBorrower.BorrowerId, lines, dtpCheckoutDate.Value.Date,
                dtpDueDate.Value.Date, reservationId, out checkout, out error))
            {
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

            public ReservationOption(int? id, string text)
            {
                Id = id;
                Text = text;
            }
        }
    }
}