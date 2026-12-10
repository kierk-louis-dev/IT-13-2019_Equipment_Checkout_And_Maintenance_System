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
        private Label lblMessage;
        private DataGridView grid;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavEquipment;
        private System.Windows.Forms.Button btnNavBorrowers;
        private System.Windows.Forms.Button btnNavReservations;
        private System.Windows.Forms.Button btnNavCheckout;
        private System.Windows.Forms.Button btnNavReturns;
        private System.Windows.Forms.Button btnNavMaintenance;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Label lblUser;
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
            this.lblMessage = new Label();
            this.grid = new DataGridView();
            ((ISupportInitialize)this.numLimit).BeginInit();
            ((ISupportInitialize)this.grid).BeginInit();
            this.SuspendLayout();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnNavEquipment = new System.Windows.Forms.Button();
            this.btnNavBorrowers = new System.Windows.Forms.Button();
            this.btnNavReservations = new System.Windows.Forms.Button();
            this.btnNavCheckout = new System.Windows.Forms.Button();
            this.btnNavReturns = new System.Windows.Forms.Button();
            this.btnNavMaintenance = new System.Windows.Forms.Button();
            this.btnNavReports = new System.Windows.Forms.Button();
            this.lblUser = new System.Windows.Forms.Label();

            this.BackColor = Color.FromArgb(245, 246, 250);
            this.ForeColor = Color.FromArgb(32, 37, 54);
            this.Font = new Font("Segoe UI", 9F);

            this.lblTitle.Location = new Point(236, 24);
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
            this.txtDepartment.Size = new Size(426, 23);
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

            this.btnSave.Location = new Point(868, 148);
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

            this.btnClear.Location = new Point(774, 148);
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
            this.grid.Location = new Point(236, 286);
            this.grid.Size = new Size(1018, 462);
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


            // pnlSidebar
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Size = new System.Drawing.Size(210, 780);
            this.pnlSidebar.TabIndex = 100;
            this.pnlSidebar.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
            this.Controls.Add(this.pnlSidebar);
            // lblBrand
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Location = new System.Drawing.Point(12, 18);
            this.lblBrand.Size = new System.Drawing.Size(186, 30);
            this.lblBrand.TabIndex = 101;
            this.lblBrand.Text = "EquipTrack";
            this.lblBrand.AutoSize = false;
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBrand.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
            this.lblBrand.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlSidebar.Controls.Add(this.lblBrand);
            // btnNavDashboard
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 70);
            this.btnNavDashboard.Size = new System.Drawing.Size(186, 38);
            this.btnNavDashboard.TabIndex = 102;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
            this.btnNavDashboard.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            // btnNavEquipment
            this.btnNavEquipment.Name = "btnNavEquipment";
            this.btnNavEquipment.Location = new System.Drawing.Point(12, 112);
            this.btnNavEquipment.Size = new System.Drawing.Size(186, 38);
            this.btnNavEquipment.TabIndex = 103;
            this.btnNavEquipment.Text = "Equipment";
            this.btnNavEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavEquipment.UseVisualStyleBackColor = false;
            this.btnNavEquipment.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
            this.btnNavEquipment.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavEquipment.FlatAppearance.BorderSize = 0;
            this.btnNavEquipment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavEquipment.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavEquipment);
            // btnNavBorrowers
            this.btnNavBorrowers.Name = "btnNavBorrowers";
            this.btnNavBorrowers.Location = new System.Drawing.Point(12, 154);
            this.btnNavBorrowers.Size = new System.Drawing.Size(186, 38);
            this.btnNavBorrowers.TabIndex = 104;
            this.btnNavBorrowers.Text = "Borrowers";
            this.btnNavBorrowers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavBorrowers.UseVisualStyleBackColor = false;
            this.btnNavBorrowers.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnNavBorrowers.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnNavBorrowers.FlatAppearance.BorderSize = 0;
            this.btnNavBorrowers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavBorrowers.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavBorrowers);
            // btnNavReservations
            this.btnNavReservations.Name = "btnNavReservations";
            this.btnNavReservations.Location = new System.Drawing.Point(12, 196);
            this.btnNavReservations.Size = new System.Drawing.Size(186, 38);
            this.btnNavReservations.TabIndex = 105;
            this.btnNavReservations.Text = "Reservations";
            this.btnNavReservations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReservations.UseVisualStyleBackColor = false;
            this.btnNavReservations.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
            this.btnNavReservations.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavReservations.FlatAppearance.BorderSize = 0;
            this.btnNavReservations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReservations.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavReservations);
            // btnNavCheckout
            this.btnNavCheckout.Name = "btnNavCheckout";
            this.btnNavCheckout.Location = new System.Drawing.Point(12, 238);
            this.btnNavCheckout.Size = new System.Drawing.Size(186, 38);
            this.btnNavCheckout.TabIndex = 106;
            this.btnNavCheckout.Text = "Checkout";
            this.btnNavCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavCheckout.UseVisualStyleBackColor = false;
            this.btnNavCheckout.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
            this.btnNavCheckout.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavCheckout.FlatAppearance.BorderSize = 0;
            this.btnNavCheckout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCheckout.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavCheckout);
            // btnNavReturns
            this.btnNavReturns.Name = "btnNavReturns";
            this.btnNavReturns.Location = new System.Drawing.Point(12, 280);
            this.btnNavReturns.Size = new System.Drawing.Size(186, 38);
            this.btnNavReturns.TabIndex = 107;
            this.btnNavReturns.Text = "Returns";
            this.btnNavReturns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReturns.UseVisualStyleBackColor = false;
            this.btnNavReturns.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
            this.btnNavReturns.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavReturns.FlatAppearance.BorderSize = 0;
            this.btnNavReturns.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReturns.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavReturns);
            // btnNavMaintenance
            this.btnNavMaintenance.Name = "btnNavMaintenance";
            this.btnNavMaintenance.Location = new System.Drawing.Point(12, 322);
            this.btnNavMaintenance.Size = new System.Drawing.Size(186, 38);
            this.btnNavMaintenance.TabIndex = 108;
            this.btnNavMaintenance.Text = "Maintenance";
            this.btnNavMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavMaintenance.UseVisualStyleBackColor = false;
            this.btnNavMaintenance.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
            this.btnNavMaintenance.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavMaintenance.FlatAppearance.BorderSize = 0;
            this.btnNavMaintenance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavMaintenance.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavMaintenance);
            // btnNavReports
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Location = new System.Drawing.Point(12, 364);
            this.btnNavReports.Size = new System.Drawing.Size(186, 38);
            this.btnNavReports.TabIndex = 109;
            this.btnNavReports.Text = "Reports";
            this.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReports.UseVisualStyleBackColor = false;
            this.btnNavReports.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
            this.btnNavReports.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavReports.FlatAppearance.BorderSize = 0;
            this.btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReports.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavReports);
            // lblUser
            this.lblUser.Name = "lblUser";
            this.lblUser.Location = new System.Drawing.Point(12, 730);
            this.lblUser.Size = new System.Drawing.Size(186, 36);
            this.lblUser.TabIndex = 110;
            this.lblUser.Text = "Signed in: M. Reyes (Staff)";
            this.lblUser.AutoSize = false;
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular);
            this.lblUser.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
            this.lblUser.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.pnlSidebar.Controls.Add(this.lblUser);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "Borrowers - EquipTrack";
            this.Name = "BorrowerForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Controls.Add(this.lblTitle);
            this.pnlBorrowerDetails.Name = "pnlBorrowerDetails";
            this.pnlBorrowerDetails.BackColor = Color.White;
            this.pnlBorrowerDetails.Location = new Point(236, 72);
            this.pnlBorrowerDetails.Size = new Size(1018, 196);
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
