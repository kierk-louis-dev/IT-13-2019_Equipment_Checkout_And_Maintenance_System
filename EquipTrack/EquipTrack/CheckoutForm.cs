using System.Windows.Forms;
using System;
using System.Drawing;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class CheckoutForm : Form
    {
        public CheckoutForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            dtpDueDate.Value = DateTime.Today.AddDays(7);
            cmbCondition.DataSource = Enum.GetValues(typeof(EquipmentCondition));
            cmbCondition.SelectedItem = EquipmentCondition.Good;

            btnFind.Click += FindBorrower;
            btnAddItem.Click += AddEquipment;
            btnConfirm.Click += ConfirmCheckout;
            btnCancel.Click += ClearInputs;
            btnBack.Click += GoBack;
            FormNavigation.Wire(this);
        }

        private Borrower selectedBorrower;
        private Equipment selectedEquipment;

        private void GoBack(object sender, EventArgs e)
        {
            // Closing returns to the page that opened this one (see FormNavigation.Navigate).
            Close();
        }

        private void ClearInputs(object sender, EventArgs e)
        {
            selectedBorrower = null;
            selectedEquipment = null;
            txtBorrowerId.Clear();
            txtAssetTag.Clear();
            lblBName.Text = "Checkout cleared. Select a borrower and equipment.";
            lblBName.ForeColor = Color.FromArgb(71, 85, 105);
            dtpCheckoutDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(7);
            cmbCondition.SelectedItem = EquipmentCondition.Good;
        }

        private void FindBorrower(object sender, EventArgs e)
        {
            selectedBorrower = new BorrowerManager().Find(txtBorrowerId.Text.Trim());
            lblBName.Text = selectedBorrower == null ? "Borrower not found." : selectedBorrower.FullName;
            lblBName.ForeColor = selectedBorrower == null ? Color.DarkRed : Color.DarkGreen;
        }

        private void AddEquipment(object sender, EventArgs e)
        {
            selectedEquipment = new EquipmentManager().FindByAssetTag(txtAssetTag.Text.Trim());
            if (selectedEquipment == null)
                MessageBox.Show("Equipment asset tag was not found.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                MessageBox.Show(selectedEquipment.Name + " selected.", "Equipment", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ConfirmCheckout(object sender, EventArgs e)
        {
            string error;
            CheckoutManager checkoutManager = new CheckoutManager();
            if (!checkoutManager.Validate(selectedBorrower, selectedEquipment, dtpCheckoutDate.Value, dtpDueDate.Value, out error))
            {
                MessageBox.Show(error, "Checkout not completed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Checkout checkout = new Checkout
            {
                BorrowerId = selectedBorrower.UserId,
                CheckoutDate = dtpCheckoutDate.Value.Date,
                DueDate = dtpDueDate.Value.Date,
                IssuedByUserId = 1,
                ConditionAtCheckout = (EquipmentCondition)cmbCondition.SelectedItem
            };
            checkout.Items.Add(new CheckoutItem { EquipmentId = selectedEquipment.EquipmentId, ConditionAtCheckout = checkout.ConditionAtCheckout });
            try
            {
                checkoutManager.Add(checkout);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The checkout could not be saved: " + ex.Message, "Save failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Checkout recorded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs(sender, e);
        }
    }
}
