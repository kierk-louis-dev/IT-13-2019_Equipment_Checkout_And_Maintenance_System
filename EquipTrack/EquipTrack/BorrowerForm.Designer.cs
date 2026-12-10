using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace EquipTrack
{
    partial class BorrowerForm
    {
        private Label lblTitle;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblName;
        private TextBox txtName;
        private Label lblDepartment;
        private TextBox txtDepartment;
        private Label lblContact;
        private TextBox txtContact;
        private Label lblLimit;
        private NumericUpDown numLimit;
        private CheckBox chkEligible;
        private Button btnSave;
        private Button btnClear;
        private Button btnBack;
        private Label lblMessage;
        private DataGridView grid;

        private Panel pnlBorrowerDetails;

        private void InitializeComponent()
        {
            this.pnlBorrowerDetails = new Panel();
            this.lblTitle = new Label();
            this.lblCode = new Label();
            this.txtCode = new TextBox();
            this.lblName = new Label();
            this.txtName = new TextBox();
            this.lblDepartment = new Label();
            this.txtDepartment = new TextBox();
            this.lblContact = new Label();
            this.txtContact = new TextBox();
            this.lblLimit = new Label();
            this.numLimit = new NumericUpDown();
            this.chkEligible = new CheckBox();
            this.btnSave = new Button();
            this.btnClear = new Button();
            this.btnBack = new Button();
            this.lblMessage = new Label();
            this.grid = new DataGridView();
            ((ISupportInitialize)this.numLimit).BeginInit();
            ((ISupportInitialize)this.grid).BeginInit();
            this.SuspendLayout();

            this.BackColor = Color.FromArgb(245, 246, 250);
            this.ForeColor = Color.FromArgb(32, 37, 54);
            this.Font = new Font("Segoe UI", 9F);

            this.lblTitle.Location = new Point(32, 24);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Text = "Borrower Management";
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;

            this.lblCode.Location = new Point(20, 16);
            this.lblCode.AutoSize = true;
            this.lblCode.Text = "Borrower ID";
            this.lblCode.Name = "lblCode";
            this.lblCode.TabIndex = 1;

            this.txtCode.Location = new Point(20, 38);
            this.txtCode.Size = new Size(184, 23);
            this.txtCode.Name = "txtCode";
            this.txtCode.TabIndex = 2;

            this.lblName.Location = new Point(224, 16);
            this.lblName.AutoSize = true;
            this.lblName.Text = "Full name";
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 3;

            this.txtName.Location = new Point(224, 38);
            this.txtName.Size = new Size(328, 23);
            this.txtName.Name = "txtName";
            this.txtName.TabIndex = 4;

            this.lblDepartment.Location = new Point(572, 16);
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Text = "Department / class";
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.TabIndex = 5;

            this.txtDepartment.Location = new Point(572, 38);
            this.txtDepartment.Size = new Size(352, 23);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.TabIndex = 6;

            this.lblContact.Location = new Point(20, 82);
            this.lblContact.AutoSize = true;
            this.lblContact.Text = "Contact";
            this.lblContact.Name = "lblContact";
            this.lblContact.TabIndex = 7;

            this.txtContact.Location = new Point(20, 104);
            this.txtContact.Size = new Size(220, 23);
            this.txtContact.Name = "txtContact";
            this.txtContact.TabIndex = 8;

            this.lblLimit.Location = new Point(260, 82);
            this.lblLimit.AutoSize = true;
            this.lblLimit.Text = "Limit";
            this.lblLimit.Name = "lblLimit";
            this.lblLimit.TabIndex = 9;

            this.numLimit.Location = new Point(260, 104);
            this.numLimit.Size = new Size(124, 23);
            this.numLimit.Minimum = 1M;
            this.numLimit.Maximum = 20M;
            this.numLimit.Value = 3M;
            this.numLimit.Name = "numLimit";
            this.numLimit.TabIndex = 10;

            this.chkEligible.Location = new Point(416, 104);
            this.chkEligible.Text = "Eligible";
            this.chkEligible.Checked = true;
            this.chkEligible.Name = "chkEligible";
            this.chkEligible.TabIndex = 11;

            this.btnSave.Location = new Point(794, 148);
            this.btnSave.Size = new Size(130, 30);
            this.btnSave.Text = "Save borrower";
            this.btnSave.BackColor = Color.FromArgb(91, 67, 181);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 12;

            this.btnClear.Location = new Point(700, 148);
            this.btnClear.Size = new Size(80, 30);
            this.btnClear.Text = "Clear";
            this.btnClear.BackColor = Color.White;
            this.btnClear.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.btnClear.Name = "btnClear";
            this.btnClear.TabIndex = 13;

            this.lblMessage.Location = new Point(20, 155);
            this.lblMessage.AutoSize = true;
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.TabIndex = 14;

            this.grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.grid.Location = new Point(32, 286);
            this.grid.Size = new Size(944, 378);
            this.grid.BackgroundColor = Color.White;
            this.grid.GridColor = Color.FromArgb(221, 225, 235);
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 235, 250);
            this.grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(32, 37, 54);
            this.grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 235, 250);
            this.grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(32, 37, 54);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.grid.Name = "grid";
            this.grid.TabIndex = 15;

            this.btnBack.Location = new Point(896, 28);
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

            this.ClientSize = new Size(1008, 696);
            this.MinimumSize = new Size(1024, 735);
            this.Text = "Borrowers - EquipTrack";
            this.Name = "BorrowerForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnBack);
            this.pnlBorrowerDetails.Name = "pnlBorrowerDetails";
            this.pnlBorrowerDetails.BackColor = Color.White;
            this.pnlBorrowerDetails.Location = new Point(32, 72);
            this.pnlBorrowerDetails.Size = new Size(944, 196);
            this.pnlBorrowerDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(this.pnlBorrowerDetails);
            this.pnlBorrowerDetails.Controls.Add(this.lblCode);
            this.pnlBorrowerDetails.Controls.Add(this.txtCode);
            this.pnlBorrowerDetails.Controls.Add(this.lblName);
            this.pnlBorrowerDetails.Controls.Add(this.txtName);
            this.pnlBorrowerDetails.Controls.Add(this.lblDepartment);
            this.pnlBorrowerDetails.Controls.Add(this.txtDepartment);
            this.pnlBorrowerDetails.Controls.Add(this.lblContact);
            this.pnlBorrowerDetails.Controls.Add(this.txtContact);
            this.pnlBorrowerDetails.Controls.Add(this.lblLimit);
            this.pnlBorrowerDetails.Controls.Add(this.numLimit);
            this.pnlBorrowerDetails.Controls.Add(this.chkEligible);
            this.pnlBorrowerDetails.Controls.Add(this.btnSave);
            this.pnlBorrowerDetails.Controls.Add(this.btnClear);
            this.pnlBorrowerDetails.Controls.Add(this.lblMessage);
            this.Controls.Add(this.grid);
            ((ISupportInitialize)this.numLimit).EndInit();
            ((ISupportInitialize)this.grid).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
