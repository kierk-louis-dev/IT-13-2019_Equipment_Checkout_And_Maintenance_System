using System.Windows.Forms;
using System;
using System.Drawing;
using System.Linq;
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

            BuildCheckoutUi();
            FormNavigation.Wire(this);
        }

        private void CheckoutForm_Load(object sender, System.EventArgs e)
        {
        }

        private void BuildCheckoutUi()
        {
            Text = "Checkout - EquipTrack";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(760, 470);
            Controls.Clear();

            Controls.Add(new Label { Text = "Process Equipment Checkout", Font = new Font("Segoe UI", 18F, FontStyle.Bold), Location = new Point(24, 20), AutoSize = true });
            Controls.Add(new Label { Text = "Borrower ID", Location = new Point(24, 75), AutoSize = true });
            txtBorrowerId = new TextBox { Location = new Point(24, 95), Width = 180 };
            Controls.Add(txtBorrowerId);
            btnFind = new Button { Text = "Find borrower", Location = new Point(215, 93), Width = 110 };
            btnFind.Click += FindBorrower;
            Controls.Add(btnFind);
            lblBName = new Label { Location = new Point(345, 98), AutoSize = true };
            Controls.Add(lblBName);
            Controls.Add(new Label { Text = "Asset tag", Location = new Point(24, 145), AutoSize = true });
            txtAssetTag = new TextBox { Location = new Point(24, 165), Width = 180 };
            Controls.Add(txtAssetTag);
            btnAddItem = new Button { Text = "Add equipment", Location = new Point(215, 163), Width = 110 };
            btnAddItem.Click += AddEquipment;
            Controls.Add(btnAddItem);
            Controls.Add(new Label { Text = "Checkout date", Location = new Point(24, 215), AutoSize = true });
            dtpCheckoutDate = new DateTimePicker { Location = new Point(24, 235), Width = 135, Format = DateTimePickerFormat.Custom, CustomFormat = "MMM d, yyyy" };
            Controls.Add(dtpCheckoutDate);
            Controls.Add(new Label { Text = "Due date", Location = new Point(190, 215), AutoSize = true });
            dtpDueDate = new DateTimePicker { Location = new Point(205, 235), Width = 135, Format = DateTimePickerFormat.Custom, CustomFormat = "MMM d, yyyy", Value = DateTime.Today.AddDays(7) };
            Controls.Add(dtpDueDate);
            Controls.Add(new Label { Text = "Condition", Location = new Point(380, 215), AutoSize = true });
            cmbCondition = new ComboBox { Location = new Point(380, 235), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCondition.DataSource = Enum.GetValues(typeof(EquipmentCondition));
            cmbCondition.SelectedItem = EquipmentCondition.Good;
            Controls.Add(cmbCondition);
            btnConfirm = new Button { Text = "Confirm checkout", Location = new Point(24, 300), Width = 140 };
            btnConfirm.Click += ConfirmCheckout;
            Controls.Add(btnConfirm);
            btnCancel = new Button { Text = "Clear", Location = new Point(175, 300), Width = 80 };
            btnCancel.Click += delegate { txtBorrowerId.Clear(); txtAssetTag.Clear(); lblBName.Text = string.Empty; };
            Controls.Add(btnCancel);
        }

        private Borrower selectedBorrower;
        private Equipment selectedEquipment;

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
            checkoutManager.Add(checkout);
            MessageBox.Show("Checkout recorded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
