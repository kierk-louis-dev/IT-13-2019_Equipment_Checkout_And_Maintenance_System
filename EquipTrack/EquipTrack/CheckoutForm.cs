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

            btnFind.Click += FindBorrower;
            btnAddItem.Click += AddEquipment;
            btnRemoveItem.Click += RemoveItem;
            btnConfirm.Click += ConfirmCheckout;
            btnCancel.Click += (sender, args) => ClearInputs();
            btnPrintSlip.Click += (sender, args) => ShowSlip();
            cmbReservation.SelectionChangeCommitted += ReservationChosen;
            txtBorrowerId.TextChanged += (sender, args) => ForgetBorrower();
            txtBorrowerId.KeyDown += (sender, args) => OnEnter(args, FindBorrower);
            txtAssetTag.KeyDown += (sender, args) => OnEnter(args, AddEquipment);
            VisibleChanged += (sender, args) =>
            {
                if (Visible && !reservationId.HasValue)
                    LoadReservations();
            };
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
            foreach (Reservation item in manager.ApprovedReservations())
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
            txtBorrowerId.Clear();
            txtAssetTag.Clear();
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
            lblBName.Text = borrower.FullName + " - " + borrowerManager.ActiveCheckoutCount(borrower.BorrowerId) + " of " +
                borrower.BorrowingLimit + " checkouts in use" + (eligible ? string.Empty : " - NOT ELIGIBLE");
            lblBName.ForeColor = eligible ? Color.DarkGreen : Color.DarkRed;
        }

        private void FindBorrower(object sender, EventArgs e)
        {
            string typed = txtBorrowerId.Text.Trim();
            Borrower exact = typed.Length == 0 ? null : WorkflowData.Borrowers.FindByCode(typed);
            if (exact != null)
            {
                ShowBorrower(exact);
                return;
            }

            // No exact ID: let the user search by partial ID, name, department or contact number.
            if (!SearchBorrower() && typed.Length > 0)
                ShowBorrower(null);
        }

        /// <summary>Opens the borrower search. Returns true when a borrower was picked and loaded.</summary>
        private bool SearchBorrower()
        {
            Borrower picked = SearchPicker.Pick<Borrower>(this, "Search borrowers",
                "Type a borrower ID, name, department or contact number:",
                WorkflowData.Borrowers.GetAll(),
                b => b.BorrowerCode + " " + b.FullName + " " + b.DepartmentOrClass + " " + b.ContactNumber,
                txtBorrowerId.Text.Trim(),
                new SearchPicker.Column<Borrower>("Borrower ID", 100, b => b.BorrowerCode),
                new SearchPicker.Column<Borrower>("Name", 190, b => b.FullName),
                new SearchPicker.Column<Borrower>("Department / Class", 150, b => b.DepartmentOrClass),
                new SearchPicker.Column<Borrower>("Status", 90, b => !b.IsActive ? "Inactive" : (b.IsEligible ? "Eligible" : "Suspended")));
            if (picked == null)
                return false;

            txtBorrowerId.Text = picked.BorrowerCode; // TextChanged clears the old borrower first
            ShowBorrower(picked);
            return true;
        }

        /// <summary>Opens the equipment search. Returns the picked item, or null when cancelled.</summary>
        private Equipment SearchEquipment()
        {
            Equipment picked = SearchPicker.Pick<Equipment>(this, "Search equipment",
                "Type an asset tag, name, brand, model, serial number or category:",
                WorkflowData.Equipment.GetAll(),
                e => e.AssetTag + " " + e.Name + " " + e.Brand + " " + e.Model + " " + e.SerialNumber + " " + e.Category,
                txtAssetTag.Text.Trim(),
                new SearchPicker.Column<Equipment>("Asset tag", 100, e => e.AssetTag),
                new SearchPicker.Column<Equipment>("Name", 190, e => e.Name),
                new SearchPicker.Column<Equipment>("Category", 120, e => e.Category),
                new SearchPicker.Column<Equipment>("Status", 100, e => e.Status.ToString()));
            if (picked != null)
            {
                txtAssetTag.Text = picked.AssetTag;
                TryAddEquipment(picked);
            }
            return picked;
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
            txtBorrowerId.Text = borrower.BorrowerCode;
            ShowBorrower(borrower);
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
            string typed = txtAssetTag.Text.Trim();
            Equipment equipment = typed.Length == 0 ? null : WorkflowData.Equipment.FindByAssetTag(typed);
            if (equipment == null)
            {
                // No exact asset tag: open the search, pre-filled with what was typed.
                SearchEquipment();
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
            txtAssetTag.Clear();
            txtAssetTag.Focus();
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
                Warn("Find the borrower first.", "Checkout not completed");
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
            if (MessageBox.Show("Checkout #" + checkout.CheckoutId + " recorded. Open the checkout slip to print?", "Success",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                ShowSlip();
        }

        private void ShowSlip()
        {
            if (!lastCheckoutId.HasValue)
                return;
            try
            {
                using (PrintDocument document = CheckoutSlip.Create(lastCheckoutId.Value))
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
