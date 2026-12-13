namespace EquipTrack
{
    partial class UsersForm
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
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel pnlAccount;
        private System.Windows.Forms.Label lblAccount;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnToggleActive;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Panel pnlPolicy;
        private System.Windows.Forms.Label lblPolicy;
        private System.Windows.Forms.Label lblLimit;
        private System.Windows.Forms.NumericUpDown numLimit;
        private System.Windows.Forms.Label lblLoanDays;
        private System.Windows.Forms.NumericUpDown numLoanDays;
        private System.Windows.Forms.Label lblPenalty;
        private System.Windows.Forms.NumericUpDown numPenalty;
        private System.Windows.Forms.Label lblGrace;
        private System.Windows.Forms.NumericUpDown numGrace;
        private System.Windows.Forms.Button btnSavePolicy;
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
            this.grid = new System.Windows.Forms.DataGridView();
            this.pnlAccount = new System.Windows.Forms.Panel();
            this.lblAccount = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblMiddleName = new System.Windows.Forms.Label();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnToggleActive = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.pnlPolicy = new System.Windows.Forms.Panel();
            this.lblPolicy = new System.Windows.Forms.Label();
            this.lblLimit = new System.Windows.Forms.Label();
            this.numLimit = new System.Windows.Forms.NumericUpDown();
            this.lblLoanDays = new System.Windows.Forms.Label();
            this.numLoanDays = new System.Windows.Forms.NumericUpDown();
            this.lblPenalty = new System.Windows.Forms.Label();
            this.numPenalty = new System.Windows.Forms.NumericUpDown();
            this.lblGrace = new System.Windows.Forms.Label();
            this.numGrace = new System.Windows.Forms.NumericUpDown();
            this.btnSavePolicy = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLoanDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPenalty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGrace)).BeginInit();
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
            this.btnNavBorrowers.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
            this.btnNavBorrowers.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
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
            this.lblTitle.Text = "Users and Policy";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.lblTitle);
            // grid
            this.grid.Name = "grid";
            this.grid.Location = new System.Drawing.Point(236, 72);
            this.grid.Size = new System.Drawing.Size(640, 450);
            this.Controls.Add(this.grid);
            // pnlAccount
            this.pnlAccount.Name = "pnlAccount";
            this.pnlAccount.Location = new System.Drawing.Point(892, 72);
            this.pnlAccount.Size = new System.Drawing.Size(362, 450);
            this.pnlAccount.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.Controls.Add(this.pnlAccount);
            // lblAccount
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.Location = new System.Drawing.Point(18, 16);
            this.lblAccount.Size = new System.Drawing.Size(300, 18);
            this.lblAccount.Text = "STAFF ACCOUNT";
            this.lblAccount.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAccount.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlAccount.Controls.Add(this.lblAccount);
            // lblUsername
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Location = new System.Drawing.Point(18, 48);
            this.lblUsername.Size = new System.Drawing.Size(300, 18);
            this.lblUsername.Text = "USERNAME";
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlAccount.Controls.Add(this.lblUsername);
            // txtUsername
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Location = new System.Drawing.Point(18, 70);
            this.txtUsername.Size = new System.Drawing.Size(326, 23);
            this.txtUsername.MaxLength = 50;
            this.pnlAccount.Controls.Add(this.txtUsername);
            // lblLastName
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Location = new System.Drawing.Point(18, 106);
            this.lblLastName.Size = new System.Drawing.Size(300, 18);
            this.lblLastName.Text = "LAST NAME";
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLastName.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlAccount.Controls.Add(this.lblLastName);
            // txtLastName
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Location = new System.Drawing.Point(18, 128);
            this.txtLastName.Size = new System.Drawing.Size(326, 23);
            this.txtLastName.MaxLength = 60;
            this.pnlAccount.Controls.Add(this.txtLastName);
            // lblFirstName
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Location = new System.Drawing.Point(18, 164);
            this.lblFirstName.Size = new System.Drawing.Size(300, 18);
            this.lblFirstName.Text = "FIRST NAME";
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblFirstName.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlAccount.Controls.Add(this.lblFirstName);
            // txtFirstName
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Location = new System.Drawing.Point(18, 186);
            this.txtFirstName.Size = new System.Drawing.Size(326, 23);
            this.txtFirstName.MaxLength = 60;
            this.pnlAccount.Controls.Add(this.txtFirstName);
            // lblMiddleName
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.Location = new System.Drawing.Point(18, 222);
            this.lblMiddleName.Size = new System.Drawing.Size(300, 18);
            this.lblMiddleName.Text = "MIDDLE NAME (OPTIONAL)";
            this.lblMiddleName.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMiddleName.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlAccount.Controls.Add(this.lblMiddleName);
            // txtMiddleName
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Location = new System.Drawing.Point(18, 244);
            this.txtMiddleName.Size = new System.Drawing.Size(326, 23);
            this.txtMiddleName.MaxLength = 60;
            this.pnlAccount.Controls.Add(this.txtMiddleName);
            // lblPassword
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Location = new System.Drawing.Point(18, 280);
            this.lblPassword.Size = new System.Drawing.Size(300, 18);
            this.lblPassword.Text = "PASSWORD (NEW ACCOUNTS)";
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlAccount.Controls.Add(this.lblPassword);
            // txtPassword
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Location = new System.Drawing.Point(18, 302);
            this.txtPassword.Size = new System.Drawing.Size(326, 23);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.MaxLength = 100;
            this.pnlAccount.Controls.Add(this.txtPassword);
            // btnSave
            this.btnSave.Name = "btnSave";
            this.btnSave.Location = new System.Drawing.Point(18, 348);
            this.btnSave.Size = new System.Drawing.Size(158, 34);
            this.btnSave.Text = "Save account";
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnSave.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlAccount.Controls.Add(this.btnSave);
            // btnNew
            this.btnNew.Name = "btnNew";
            this.btnNew.Location = new System.Drawing.Point(186, 348);
            this.btnNew.Size = new System.Drawing.Size(158, 34);
            this.btnNew.Text = "New account";
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnNew.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnNew.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlAccount.Controls.Add(this.btnNew);
            // btnToggleActive
            this.btnToggleActive.Name = "btnToggleActive";
            this.btnToggleActive.Location = new System.Drawing.Point(18, 398);
            this.btnToggleActive.Size = new System.Drawing.Size(158, 34);
            this.btnToggleActive.Text = "Deactivate";
            this.btnToggleActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleActive.UseVisualStyleBackColor = false;
            this.btnToggleActive.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnToggleActive.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnToggleActive.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnToggleActive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlAccount.Controls.Add(this.btnToggleActive);
            // btnResetPassword
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Location = new System.Drawing.Point(186, 398);
            this.btnResetPassword.Size = new System.Drawing.Size(158, 34);
            this.btnResetPassword.Text = "Reset password";
            this.btnResetPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetPassword.UseVisualStyleBackColor = false;
            this.btnResetPassword.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnResetPassword.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnResetPassword.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnResetPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlAccount.Controls.Add(this.btnResetPassword);
            // pnlPolicy
            this.pnlPolicy.Name = "pnlPolicy";
            this.pnlPolicy.Location = new System.Drawing.Point(236, 540);
            this.pnlPolicy.Size = new System.Drawing.Size(1018, 130);
            this.pnlPolicy.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.Controls.Add(this.pnlPolicy);
            // lblPolicy
            this.lblPolicy.Name = "lblPolicy";
            this.lblPolicy.Location = new System.Drawing.Point(18, 14);
            this.lblPolicy.Size = new System.Drawing.Size(300, 18);
            this.lblPolicy.Text = "BORROWING POLICY";
            this.lblPolicy.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPolicy.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlPolicy.Controls.Add(this.lblPolicy);
            // lblLimit
            this.lblLimit.Name = "lblLimit";
            this.lblLimit.Location = new System.Drawing.Point(18, 48);
            this.lblLimit.Size = new System.Drawing.Size(190, 18);
            this.lblLimit.Text = "DEFAULT LIMIT (0 = NO LIMIT)";
            this.lblLimit.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLimit.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlPolicy.Controls.Add(this.lblLimit);
            // numLimit
            this.numLimit.Name = "numLimit";
            this.numLimit.Location = new System.Drawing.Point(18, 70);
            this.numLimit.Size = new System.Drawing.Size(160, 23);
            this.numLimit.Minimum = 0M;
            this.numLimit.Maximum = 20M;
            this.numLimit.Value = 3M;
            this.pnlPolicy.Controls.Add(this.numLimit);
            // lblLoanDays
            this.lblLoanDays.Name = "lblLoanDays";
            this.lblLoanDays.Location = new System.Drawing.Point(218, 48);
            this.lblLoanDays.Size = new System.Drawing.Size(190, 18);
            this.lblLoanDays.Text = "DEFAULT LOAN DAYS";
            this.lblLoanDays.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLoanDays.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlPolicy.Controls.Add(this.lblLoanDays);
            // numLoanDays
            this.numLoanDays.Name = "numLoanDays";
            this.numLoanDays.Location = new System.Drawing.Point(218, 70);
            this.numLoanDays.Size = new System.Drawing.Size(160, 23);
            this.numLoanDays.Minimum = 1M;
            this.numLoanDays.Maximum = 365M;
            this.numLoanDays.Value = 7M;
            this.pnlPolicy.Controls.Add(this.numLoanDays);
            // lblPenalty
            this.lblPenalty.Name = "lblPenalty";
            this.lblPenalty.Location = new System.Drawing.Point(418, 48);
            this.lblPenalty.Size = new System.Drawing.Size(190, 18);
            this.lblPenalty.Text = "PENALTY PER DAY";
            this.lblPenalty.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPenalty.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlPolicy.Controls.Add(this.lblPenalty);
            // numPenalty
            this.numPenalty.Name = "numPenalty";
            this.numPenalty.Location = new System.Drawing.Point(418, 70);
            this.numPenalty.Size = new System.Drawing.Size(160, 23);
            this.numPenalty.Maximum = 100000M;
            this.numPenalty.DecimalPlaces = 2;
            this.pnlPolicy.Controls.Add(this.numPenalty);
            // lblGrace
            this.lblGrace.Name = "lblGrace";
            this.lblGrace.Location = new System.Drawing.Point(618, 48);
            this.lblGrace.Size = new System.Drawing.Size(190, 18);
            this.lblGrace.Text = "GRACE DAYS";
            this.lblGrace.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblGrace.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlPolicy.Controls.Add(this.lblGrace);
            // numGrace
            this.numGrace.Name = "numGrace";
            this.numGrace.Location = new System.Drawing.Point(618, 70);
            this.numGrace.Size = new System.Drawing.Size(160, 23);
            this.numGrace.Maximum = 60M;
            this.pnlPolicy.Controls.Add(this.numGrace);
            // btnSavePolicy
            this.btnSavePolicy.Name = "btnSavePolicy";
            this.btnSavePolicy.Location = new System.Drawing.Point(850, 64);
            this.btnSavePolicy.Size = new System.Drawing.Size(150, 34);
            this.btnSavePolicy.Text = "Save policy";
            this.btnSavePolicy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePolicy.UseVisualStyleBackColor = false;
            this.btnSavePolicy.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnSavePolicy.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnSavePolicy.FlatAppearance.BorderSize = 0;
            this.btnSavePolicy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlPolicy.Controls.Add(this.btnSavePolicy);
            // UsersForm
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F6FA");
            this.ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.Name = "UsersForm";
            this.Text = "Users and Policy - EquipTrack";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLoanDays)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPenalty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGrace)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
