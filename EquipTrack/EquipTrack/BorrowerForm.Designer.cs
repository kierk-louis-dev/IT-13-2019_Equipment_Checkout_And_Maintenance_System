namespace EquipTrack
{
    partial class BorrowerForm
    {
        private System.ComponentModel.IContainer components = null;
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
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlBorrowerDetails;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label lblLimit;
        private System.Windows.Forms.NumericUpDown numLimit;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Button btnSuspend;
        private System.Windows.Forms.Button btnReinstate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Label lblStanding;
        private System.Windows.Forms.TextBox txtStanding;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBorrowerDetails = new System.Windows.Forms.Panel();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblMiddleName = new System.Windows.Forms.Label();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.lblLimit = new System.Windows.Forms.Label();
            this.numLimit = new System.Windows.Forms.NumericUpDown();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnSuspend = new System.Windows.Forms.Button();
            this.btnReinstate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.lblHistory = new System.Windows.Forms.Label();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.lblStanding = new System.Windows.Forms.Label();
            this.txtStanding = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();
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
            // lblTitle
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(236, 20);
            this.lblTitle.Size = new System.Drawing.Size(500, 36);
            this.lblTitle.Text = "Borrower Management";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.lblTitle);
            // pnlBorrowerDetails
            this.pnlBorrowerDetails.Name = "pnlBorrowerDetails";
            this.pnlBorrowerDetails.Location = new System.Drawing.Point(236, 72);
            this.pnlBorrowerDetails.Size = new System.Drawing.Size(1018, 196);
            this.pnlBorrowerDetails.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.Controls.Add(this.pnlBorrowerDetails);
            // lblCode
            this.lblCode.Name = "lblCode";
            this.lblCode.Location = new System.Drawing.Point(20, 16);
            this.lblCode.Size = new System.Drawing.Size(180, 18);
            this.lblCode.Text = "BORROWER ID";
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCode.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlBorrowerDetails.Controls.Add(this.lblCode);
            // txtCode
            this.txtCode.Name = "txtCode";
            this.txtCode.Location = new System.Drawing.Point(20, 38);
            this.txtCode.Size = new System.Drawing.Size(160, 23);
            this.txtCode.ReadOnly = true;
            this.txtCode.Enabled = false;
            this.txtCode.TabStop = false;
            this.txtCode.BackColor = System.Drawing.ColorTranslator.FromHtml("#F1F3F8");
            this.txtCode.MaxLength = 30;
            this.pnlBorrowerDetails.Controls.Add(this.txtCode);
            // lblLastName
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Location = new System.Drawing.Point(200, 16);
            this.lblLastName.Size = new System.Drawing.Size(260, 18);
            this.lblLastName.Text = "LAST NAME";
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLastName.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlBorrowerDetails.Controls.Add(this.lblLastName);
            // txtLastName
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Location = new System.Drawing.Point(200, 38);
            this.txtLastName.Size = new System.Drawing.Size(260, 23);
            this.txtLastName.MaxLength = 60;
            this.pnlBorrowerDetails.Controls.Add(this.txtLastName);
            // lblFirstName
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Location = new System.Drawing.Point(480, 16);
            this.lblFirstName.Size = new System.Drawing.Size(260, 18);
            this.lblFirstName.Text = "FIRST NAME";
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblFirstName.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlBorrowerDetails.Controls.Add(this.lblFirstName);
            // txtFirstName
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Location = new System.Drawing.Point(480, 38);
            this.txtFirstName.Size = new System.Drawing.Size(260, 23);
            this.txtFirstName.MaxLength = 60;
            this.pnlBorrowerDetails.Controls.Add(this.txtFirstName);
            // lblMiddleName
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.Location = new System.Drawing.Point(760, 16);
            this.lblMiddleName.Size = new System.Drawing.Size(238, 18);
            this.lblMiddleName.Text = "MIDDLE NAME (OPTIONAL)";
            this.lblMiddleName.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMiddleName.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlBorrowerDetails.Controls.Add(this.lblMiddleName);
            // txtMiddleName
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Location = new System.Drawing.Point(760, 38);
            this.txtMiddleName.Size = new System.Drawing.Size(238, 23);
            this.txtMiddleName.MaxLength = 60;
            this.pnlBorrowerDetails.Controls.Add(this.txtMiddleName);
            // lblDepartment
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Location = new System.Drawing.Point(20, 82);
            this.lblDepartment.Size = new System.Drawing.Size(300, 18);
            this.lblDepartment.Text = "DEPARTMENT / CLASS";
            this.lblDepartment.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDepartment.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlBorrowerDetails.Controls.Add(this.lblDepartment);
            // cboDepartment
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Location = new System.Drawing.Point(20, 104);
            this.cboDepartment.Size = new System.Drawing.Size(360, 23);
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.DropDownWidth = 500;
            this.cboDepartment.MaxDropDownItems = 9;
            this.pnlBorrowerDetails.Controls.Add(this.cboDepartment);
            // lblContact
            this.lblContact.Name = "lblContact";
            this.lblContact.Location = new System.Drawing.Point(400, 82);
            this.lblContact.Size = new System.Drawing.Size(200, 18);
            this.lblContact.Text = "CONTACT";
            this.lblContact.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblContact.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlBorrowerDetails.Controls.Add(this.lblContact);
            // txtContact
            this.txtContact.Name = "txtContact";
            this.txtContact.Location = new System.Drawing.Point(400, 104);
            this.txtContact.Size = new System.Drawing.Size(220, 23);
            this.txtContact.MaxLength = 40;
            this.pnlBorrowerDetails.Controls.Add(this.txtContact);
            // lblLimit
            this.lblLimit.Name = "lblLimit";
            this.lblLimit.Location = new System.Drawing.Point(640, 82);
            this.lblLimit.Size = new System.Drawing.Size(130, 18);
            this.lblLimit.Text = "BORROWING LIMIT";
            this.lblLimit.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLimit.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlBorrowerDetails.Controls.Add(this.lblLimit);
            // numLimit
            this.numLimit.Name = "numLimit";
            this.numLimit.Location = new System.Drawing.Point(640, 104);
            this.numLimit.Size = new System.Drawing.Size(124, 23);
            this.numLimit.Minimum = 0M;
            this.numLimit.Maximum = 2147483647M;
            this.numLimit.Value = 3M;
            this.pnlBorrowerDetails.Controls.Add(this.numLimit);
            // chkActive
            this.chkActive.Name = "chkActive";
            this.chkActive.Location = new System.Drawing.Point(790, 104);
            this.chkActive.Size = new System.Drawing.Size(100, 24);
            this.chkActive.Text = "Active";
            this.chkActive.Checked = true;
            this.pnlBorrowerDetails.Controls.Add(this.chkActive);
            // lblMessage
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Location = new System.Drawing.Point(20, 155);
            this.lblMessage.Size = new System.Drawing.Size(480, 24);
            this.pnlBorrowerDetails.Controls.Add(this.lblMessage);
            // btnSuspend
            this.btnSuspend.Name = "btnSuspend";
            this.btnSuspend.Location = new System.Drawing.Point(522, 148);
            this.btnSuspend.Size = new System.Drawing.Size(110, 30);
            this.btnSuspend.Text = "Suspend";
            this.btnSuspend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuspend.UseVisualStyleBackColor = false;
            this.btnSuspend.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnSuspend.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnSuspend.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnSuspend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlBorrowerDetails.Controls.Add(this.btnSuspend);
            // btnReinstate
            this.btnReinstate.Name = "btnReinstate";
            this.btnReinstate.Location = new System.Drawing.Point(642, 148);
            this.btnReinstate.Size = new System.Drawing.Size(110, 30);
            this.btnReinstate.Text = "Reinstate";
            this.btnReinstate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReinstate.UseVisualStyleBackColor = false;
            this.btnReinstate.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnReinstate.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnReinstate.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnReinstate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlBorrowerDetails.Controls.Add(this.btnReinstate);
            // btnClear
            this.btnClear.Name = "btnClear";
            this.btnClear.Location = new System.Drawing.Point(774, 148);
            this.btnClear.Size = new System.Drawing.Size(80, 30);
            this.btnClear.Text = "Clear";
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnClear.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlBorrowerDetails.Controls.Add(this.btnClear);
            // btnSave
            this.btnSave.Name = "btnSave";
            this.btnSave.Location = new System.Drawing.Point(868, 148);
            this.btnSave.Size = new System.Drawing.Size(130, 30);
            this.btnSave.Text = "Save borrower";
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnSave.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlBorrowerDetails.Controls.Add(this.btnSave);
            // grid
            this.grid.Name = "grid";
            this.grid.Location = new System.Drawing.Point(236, 282);
            this.grid.Size = new System.Drawing.Size(640, 250);
            this.Controls.Add(this.grid);
            // lblHistory
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Location = new System.Drawing.Point(236, 542);
            this.lblHistory.Size = new System.Drawing.Size(300, 18);
            this.lblHistory.Text = "CHECKOUT HISTORY";
            this.lblHistory.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHistory.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.Controls.Add(this.lblHistory);
            // dgvHistory
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.Location = new System.Drawing.Point(236, 564);
            this.dgvHistory.Size = new System.Drawing.Size(640, 184);
            this.Controls.Add(this.dgvHistory);
            // lblStanding
            this.lblStanding.Name = "lblStanding";
            this.lblStanding.Location = new System.Drawing.Point(892, 282);
            this.lblStanding.Size = new System.Drawing.Size(300, 18);
            this.lblStanding.Text = "STANDING";
            this.lblStanding.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblStanding.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.Controls.Add(this.lblStanding);
            // txtStanding
            this.txtStanding.Name = "txtStanding";
            this.txtStanding.Location = new System.Drawing.Point(892, 304);
            this.txtStanding.Size = new System.Drawing.Size(362, 444);
            this.txtStanding.Multiline = true;
            this.txtStanding.ReadOnly = true;
            this.txtStanding.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtStanding.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.txtStanding.MaxLength = 32767;
            this.Controls.Add(this.txtStanding);
            // BorrowerForm
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F6FA");
            this.ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.Name = "BorrowerForm";
            this.Text = "Borrowers - EquipTrack";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            ((System.ComponentModel.ISupportInitialize)(this.numLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
