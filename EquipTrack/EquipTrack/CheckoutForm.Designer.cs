using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace EquipTrack
{
    partial class CheckoutForm
    {
        private Label lblTitle;
        private Label lblBorrowerId;
        private TextBox txtBorrowerId;
        private Button btnFind;
        private Label lblBName;
        private Label lblAssetTag;
        private TextBox txtAssetTag;
        private Button btnAddItem;
        private Label lblCheckoutDate;
        private DateTimePicker dtpCheckoutDate;
        private Label lblDueDate;
        private DateTimePicker dtpDueDate;
        private Label lblCondition;
        private ComboBox cmbCondition;
        private Button btnConfirm;
        private Button btnCancel;
        private Button btnBack;

        private Panel pnlBorrower;

        private Panel pnlEquipment;

        private Panel pnlCheckoutDetails;

        private void InitializeComponent()
        {
            this.pnlCheckoutDetails = new Panel();
            this.pnlEquipment = new Panel();
            this.pnlBorrower = new Panel();
            this.lblTitle = new Label();
            this.lblBorrowerId = new Label();
            this.txtBorrowerId = new TextBox();
            this.btnFind = new Button();
            this.lblBName = new Label();
            this.lblAssetTag = new Label();
            this.txtAssetTag = new TextBox();
            this.btnAddItem = new Button();
            this.lblCheckoutDate = new Label();
            this.dtpCheckoutDate = new DateTimePicker();
            this.lblDueDate = new Label();
            this.dtpDueDate = new DateTimePicker();
            this.lblCondition = new Label();
            this.cmbCondition = new ComboBox();
            this.btnConfirm = new Button();
            this.btnCancel = new Button();
            this.btnBack = new Button();
            this.SuspendLayout();

            this.BackColor = Color.FromArgb(245, 246, 250);
            this.ForeColor = Color.FromArgb(32, 37, 54);
            this.Font = new Font("Segoe UI", 9F);

            this.lblTitle.Location = new Point(32, 24);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Text = "Process Equipment Checkout";
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;

            this.lblBorrowerId.Location = new Point(20, 18);
            this.lblBorrowerId.AutoSize = true;
            this.lblBorrowerId.Text = "Borrower ID";
            this.lblBorrowerId.Name = "lblBorrowerId";
            this.lblBorrowerId.TabIndex = 1;

            this.txtBorrowerId.Location = new Point(20, 42);
            this.txtBorrowerId.Size = new Size(184, 23);
            this.txtBorrowerId.Name = "txtBorrowerId";
            this.txtBorrowerId.TabIndex = 2;

            this.btnFind.Location = new Point(220, 38);
            this.btnFind.Size = new Size(110, 30);
            this.btnFind.Text = "Find borrower";
            this.btnFind.BackColor = Color.White;
            this.btnFind.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnFind.FlatStyle = FlatStyle.Flat;
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.btnFind.Name = "btnFind";
            this.btnFind.TabIndex = 3;

            this.lblBName.Location = new Point(20, 80);
            this.lblBName.AutoSize = true;
            this.lblBName.Name = "lblBName";
            this.lblBName.TabIndex = 4;

            this.lblAssetTag.Location = new Point(20, 18);
            this.lblAssetTag.AutoSize = true;
            this.lblAssetTag.Text = "Asset tag";
            this.lblAssetTag.Name = "lblAssetTag";
            this.lblAssetTag.TabIndex = 5;

            this.txtAssetTag.Location = new Point(20, 42);
            this.txtAssetTag.Size = new Size(184, 23);
            this.txtAssetTag.Name = "txtAssetTag";
            this.txtAssetTag.TabIndex = 6;

            this.btnAddItem.Location = new Point(220, 38);
            this.btnAddItem.Size = new Size(110, 30);
            this.btnAddItem.Text = "Add equipment";
            this.btnAddItem.BackColor = Color.White;
            this.btnAddItem.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnAddItem.FlatStyle = FlatStyle.Flat;
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.TabIndex = 7;

            this.lblCheckoutDate.Location = new Point(20, 18);
            this.lblCheckoutDate.AutoSize = true;
            this.lblCheckoutDate.Text = "Checkout date";
            this.lblCheckoutDate.Name = "lblCheckoutDate";
            this.lblCheckoutDate.TabIndex = 8;

            this.dtpCheckoutDate.Location = new Point(20, 42);
            this.dtpCheckoutDate.CustomFormat = "MMM d, yyyy";
            this.dtpCheckoutDate.Format = DateTimePickerFormat.Custom;
            this.dtpCheckoutDate.Size = new Size(204, 23);
            this.dtpCheckoutDate.Name = "dtpCheckoutDate";
            this.dtpCheckoutDate.TabIndex = 9;

            this.lblDueDate.Location = new Point(248, 18);
            this.lblDueDate.AutoSize = true;
            this.lblDueDate.Text = "Due date";
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.TabIndex = 10;

            this.dtpDueDate.Location = new Point(248, 42);
            this.dtpDueDate.CustomFormat = "MMM d, yyyy";
            this.dtpDueDate.Format = DateTimePickerFormat.Custom;
            this.dtpDueDate.Size = new Size(204, 23);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.TabIndex = 11;

            this.lblCondition.Location = new Point(476, 18);
            this.lblCondition.AutoSize = true;
            this.lblCondition.Text = "Condition";
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.TabIndex = 12;

            this.cmbCondition.Location = new Point(476, 42);
            this.cmbCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCondition.Size = new Size(264, 23);
            this.cmbCondition.Name = "cmbCondition";
            this.cmbCondition.TabIndex = 13;

            this.btnConfirm.Location = new Point(652, 344);
            this.btnConfirm.Size = new Size(140, 30);
            this.btnConfirm.Text = "Confirm checkout";
            this.btnConfirm.BackColor = Color.FromArgb(91, 67, 181);
            this.btnConfirm.ForeColor = Color.White;
            this.btnConfirm.FlatStyle = FlatStyle.Flat;
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.TabIndex = 14;

            this.btnCancel.Location = new Point(556, 344);
            this.btnCancel.Size = new Size(80, 30);
            this.btnCancel.Text = "Clear";
            this.btnCancel.BackColor = Color.White;
            this.btnCancel.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 15;

            this.btnBack.Location = new Point(712, 28);
            this.btnBack.Size = new Size(80, 30);
            this.btnBack.Text = "Back";
            this.btnBack.BackColor = Color.White;
            this.btnBack.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnBack.Name = "btnBack";
            this.btnBack.TabIndex = 16;

            this.ClientSize = new Size(824, 406);
            this.MinimumSize = new Size(840, 445);
            this.Text = "Checkout - EquipTrack";
            this.Name = "CheckoutForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnBack);
            this.pnlBorrower.Name = "pnlBorrower";
            this.pnlBorrower.BackColor = Color.White;
            this.pnlBorrower.Location = new Point(32, 80);
            this.pnlBorrower.Size = new Size(372, 116);
            this.Controls.Add(this.pnlBorrower);
            this.pnlBorrower.Controls.Add(this.lblBorrowerId);
            this.pnlBorrower.Controls.Add(this.txtBorrowerId);
            this.pnlBorrower.Controls.Add(this.btnFind);
            this.pnlBorrower.Controls.Add(this.lblBName);
            this.pnlEquipment.Name = "pnlEquipment";
            this.pnlEquipment.BackColor = Color.White;
            this.pnlEquipment.Location = new Point(420, 80);
            this.pnlEquipment.Size = new Size(372, 116);
            this.Controls.Add(this.pnlEquipment);
            this.pnlEquipment.Controls.Add(this.lblAssetTag);
            this.pnlEquipment.Controls.Add(this.txtAssetTag);
            this.pnlEquipment.Controls.Add(this.btnAddItem);
            this.pnlCheckoutDetails.Name = "pnlCheckoutDetails";
            this.pnlCheckoutDetails.BackColor = Color.White;
            this.pnlCheckoutDetails.Location = new Point(32, 212);
            this.pnlCheckoutDetails.Size = new Size(760, 100);
            this.Controls.Add(this.pnlCheckoutDetails);
            this.pnlCheckoutDetails.Controls.Add(this.lblCheckoutDate);
            this.pnlCheckoutDetails.Controls.Add(this.dtpCheckoutDate);
            this.pnlCheckoutDetails.Controls.Add(this.lblDueDate);
            this.pnlCheckoutDetails.Controls.Add(this.dtpDueDate);
            this.pnlCheckoutDetails.Controls.Add(this.lblCondition);
            this.pnlCheckoutDetails.Controls.Add(this.cmbCondition);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnCancel);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
