namespace EquipTrack
{
    partial class CheckoutForm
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
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlBorrower;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.Label lblBorrowerId;
        private System.Windows.Forms.TextBox txtBorrowerId;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label lblBName;
        private System.Windows.Forms.Label chipElig;
        private System.Windows.Forms.Label chipLimit;
        private System.Windows.Forms.Label chipOver;
        private System.Windows.Forms.Panel pnlItems;
        private System.Windows.Forms.Label lblI;
        private System.Windows.Forms.Label lblAssetTag;
        private System.Windows.Forms.TextBox txtAssetTag;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.DataGridView dgvCheckoutItems;
        private System.Windows.Forms.Panel pnlTerms;
        private System.Windows.Forms.Label lblT;
        private System.Windows.Forms.Label lblCheckoutDate;
        private System.Windows.Forms.DateTimePicker dtpCheckoutDate;
        private System.Windows.Forms.Label lblDueDate;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.ComboBox cmbCondition;
        private System.Windows.Forms.Label lblStaff;
        private System.Windows.Forms.TextBox txtStaff;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCheckoutItemsCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCheckoutItemsCol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCheckoutItemsCol2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlBorrower = new System.Windows.Forms.Panel();
            this.lblB = new System.Windows.Forms.Label();
            this.lblBorrowerId = new System.Windows.Forms.Label();
            this.txtBorrowerId = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.lblBName = new System.Windows.Forms.Label();
            this.chipElig = new System.Windows.Forms.Label();
            this.chipLimit = new System.Windows.Forms.Label();
            this.chipOver = new System.Windows.Forms.Label();
            this.pnlItems = new System.Windows.Forms.Panel();
            this.lblI = new System.Windows.Forms.Label();
            this.lblAssetTag = new System.Windows.Forms.Label();
            this.txtAssetTag = new System.Windows.Forms.TextBox();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.dgvCheckoutItems = new System.Windows.Forms.DataGridView();
            this.pnlTerms = new System.Windows.Forms.Panel();
            this.lblT = new System.Windows.Forms.Label();
            this.lblCheckoutDate = new System.Windows.Forms.Label();
            this.dtpCheckoutDate = new System.Windows.Forms.DateTimePicker();
            this.lblDueDate = new System.Windows.Forms.Label();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.lblCondition = new System.Windows.Forms.Label();
            this.cmbCondition = new System.Windows.Forms.ComboBox();
            this.lblStaff = new System.Windows.Forms.Label();
            this.txtStaff = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            // pnlSidebar
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Size = new System.Drawing.Size(210, 780);
            this.pnlSidebar.TabIndex = 0;
            this.pnlSidebar.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.Controls.Add(this.pnlSidebar);
            // lblBrand
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Location = new System.Drawing.Point(12, 18);
            this.lblBrand.Size = new System.Drawing.Size(186, 30);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "EquipTrack";
            this.lblBrand.AutoSize = false;
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBrand.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.lblBrand.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlSidebar.Controls.Add(this.lblBrand);
            // btnNavDashboard
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 70);
            this.btnNavDashboard.Size = new System.Drawing.Size(186, 38);
            this.btnNavDashboard.TabIndex = 2;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.btnNavDashboard.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            // btnNavEquipment
            this.btnNavEquipment.Name = "btnNavEquipment";
            this.btnNavEquipment.Location = new System.Drawing.Point(12, 112);
            this.btnNavEquipment.Size = new System.Drawing.Size(186, 38);
            this.btnNavEquipment.TabIndex = 3;
            this.btnNavEquipment.Text = "Equipment";
            this.btnNavEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavEquipment.UseVisualStyleBackColor = false;
            this.btnNavEquipment.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.btnNavEquipment.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavEquipment.FlatAppearance.BorderSize = 0;
            this.btnNavEquipment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavEquipment.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavEquipment);
            // btnNavBorrowers
            this.btnNavBorrowers.Name = "btnNavBorrowers";
            this.btnNavBorrowers.Location = new System.Drawing.Point(12, 154);
            this.btnNavBorrowers.Size = new System.Drawing.Size(186, 38);
            this.btnNavBorrowers.TabIndex = 4;
            this.btnNavBorrowers.Text = "Borrowers";
            this.btnNavBorrowers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavBorrowers.UseVisualStyleBackColor = false;
            this.btnNavBorrowers.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.btnNavBorrowers.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavBorrowers.FlatAppearance.BorderSize = 0;
            this.btnNavBorrowers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavBorrowers.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavBorrowers);
            // btnNavReservations
            this.btnNavReservations.Name = "btnNavReservations";
            this.btnNavReservations.Location = new System.Drawing.Point(12, 196);
            this.btnNavReservations.Size = new System.Drawing.Size(186, 38);
            this.btnNavReservations.TabIndex = 5;
            this.btnNavReservations.Text = "Reservations";
            this.btnNavReservations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReservations.UseVisualStyleBackColor = false;
            this.btnNavReservations.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.btnNavReservations.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavReservations.FlatAppearance.BorderSize = 0;
            this.btnNavReservations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReservations.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavReservations);
            // btnNavCheckout
            this.btnNavCheckout.Name = "btnNavCheckout";
            this.btnNavCheckout.Location = new System.Drawing.Point(12, 238);
            this.btnNavCheckout.Size = new System.Drawing.Size(186, 38);
            this.btnNavCheckout.TabIndex = 6;
            this.btnNavCheckout.Text = "Checkout";
            this.btnNavCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavCheckout.UseVisualStyleBackColor = false;
            this.btnNavCheckout.BackColor = System.Drawing.ColorTranslator.FromHtml("#0F766E");
            this.btnNavCheckout.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnNavCheckout.FlatAppearance.BorderSize = 0;
            this.btnNavCheckout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCheckout.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavCheckout);
            // btnNavReturns
            this.btnNavReturns.Name = "btnNavReturns";
            this.btnNavReturns.Location = new System.Drawing.Point(12, 280);
            this.btnNavReturns.Size = new System.Drawing.Size(186, 38);
            this.btnNavReturns.TabIndex = 7;
            this.btnNavReturns.Text = "Returns";
            this.btnNavReturns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReturns.UseVisualStyleBackColor = false;
            this.btnNavReturns.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.btnNavReturns.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavReturns.FlatAppearance.BorderSize = 0;
            this.btnNavReturns.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReturns.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavReturns);
            // btnNavMaintenance
            this.btnNavMaintenance.Name = "btnNavMaintenance";
            this.btnNavMaintenance.Location = new System.Drawing.Point(12, 322);
            this.btnNavMaintenance.Size = new System.Drawing.Size(186, 38);
            this.btnNavMaintenance.TabIndex = 8;
            this.btnNavMaintenance.Text = "Maintenance";
            this.btnNavMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavMaintenance.UseVisualStyleBackColor = false;
            this.btnNavMaintenance.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.btnNavMaintenance.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavMaintenance.FlatAppearance.BorderSize = 0;
            this.btnNavMaintenance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavMaintenance.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavMaintenance);
            // btnNavReports
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Location = new System.Drawing.Point(12, 364);
            this.btnNavReports.Size = new System.Drawing.Size(186, 38);
            this.btnNavReports.TabIndex = 9;
            this.btnNavReports.Text = "Reports";
            this.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReports.UseVisualStyleBackColor = false;
            this.btnNavReports.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.btnNavReports.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.btnNavReports.FlatAppearance.BorderSize = 0;
            this.btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReports.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlSidebar.Controls.Add(this.btnNavReports);
            // lblUser
            this.lblUser.Name = "lblUser";
            this.lblUser.Location = new System.Drawing.Point(12, 730);
            this.lblUser.Size = new System.Drawing.Size(186, 36);
            this.lblUser.TabIndex = 10;
            this.lblUser.Text = "Signed in: M. Reyes (Staff)";
            this.lblUser.AutoSize = false;
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular);
            this.lblUser.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
            this.lblUser.ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1");
            this.pnlSidebar.Controls.Add(this.lblUser);
            // lblTitle
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(236, 20);
            this.lblTitle.Size = new System.Drawing.Size(600, 34);
            this.lblTitle.TabIndex = 11;
            this.lblTitle.Text = "Checkout";
            this.lblTitle.AutoSize = false;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#1B2433");
            this.Controls.Add(this.lblTitle);
            // btnConfirm
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Location = new System.Drawing.Point(1054, 18);
            this.btnConfirm.Size = new System.Drawing.Size(200, 34);
            this.btnConfirm.TabIndex = 12;
            this.btnConfirm.Text = "Confirm and print slip";
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.BackColor = System.Drawing.ColorTranslator.FromHtml("#0F766E");this.btnConfirm.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.btnConfirm);
            // btnCancel
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Location = new System.Drawing.Point(944, 18);
            this.btnCancel.Size = new System.Drawing.Size(100, 34);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnCancel.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0F766E");this.btnCancel.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#0F766E");
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.btnCancel);
            // pnlBorrower
            this.pnlBorrower.Name = "pnlBorrower";
            this.pnlBorrower.Location = new System.Drawing.Point(236, 70);
            this.pnlBorrower.Size = new System.Drawing.Size(380, 300);
            this.pnlBorrower.TabIndex = 14;
            this.pnlBorrower.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlBorrower.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlBorrower);
            // lblB
            this.lblB.Name = "lblB";
            this.lblB.Location = new System.Drawing.Point(14, 12);
            this.lblB.Size = new System.Drawing.Size(200, 18);
            this.lblB.TabIndex = 15;
            this.lblB.Text = "1. BORROWER";
            this.lblB.AutoSize = false;
            this.lblB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblB.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblB.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlBorrower.Controls.Add(this.lblB);
            // lblBorrowerId
            this.lblBorrowerId.Name = "lblBorrowerId";
            this.lblBorrowerId.Location = new System.Drawing.Point(14, 40);
            this.lblBorrowerId.Size = new System.Drawing.Size(250, 16);
            this.lblBorrowerId.TabIndex = 16;
            this.lblBorrowerId.Text = "BORROWER ID";
            this.lblBorrowerId.AutoSize = false;
            this.lblBorrowerId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBorrowerId.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblBorrowerId.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlBorrower.Controls.Add(this.lblBorrowerId);
            // txtBorrowerId
            this.txtBorrowerId.Name = "txtBorrowerId";
            this.txtBorrowerId.Location = new System.Drawing.Point(14, 58);
            this.txtBorrowerId.Size = new System.Drawing.Size(250, 27);
            this.txtBorrowerId.TabIndex = 17;
            this.txtBorrowerId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBorrower.Controls.Add(this.txtBorrowerId);
            // btnFind
            this.btnFind.Name = "btnFind";
            this.btnFind.Location = new System.Drawing.Point(276, 58);
            this.btnFind.Size = new System.Drawing.Size(90, 34);
            this.btnFind.TabIndex = 18;
            this.btnFind.Text = "Find";
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnFind.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0F766E");this.btnFind.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#0F766E");
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlBorrower.Controls.Add(this.btnFind);
            // lblBName
            this.lblBName.Name = "lblBName";
            this.lblBName.Location = new System.Drawing.Point(14, 112);
            this.lblBName.Size = new System.Drawing.Size(350, 26);
            this.lblBName.TabIndex = 19;
            this.lblBName.Text = "Borrower name - Department / class";
            this.lblBName.AutoSize = false;
            this.lblBName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBName.ForeColor = System.Drawing.ColorTranslator.FromHtml("#1B2433");
            this.pnlBorrower.Controls.Add(this.lblBName);
            // chipElig
            this.chipElig.Name = "chipElig";
            this.chipElig.Location = new System.Drawing.Point(14, 150);
            this.chipElig.Size = new System.Drawing.Size(100, 22);
            this.chipElig.TabIndex = 20;
            this.chipElig.Text = "Eligible";
            this.chipElig.AutoSize = false;
            this.chipElig.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chipElig.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.chipElig.BackColor = System.Drawing.ColorTranslator.FromHtml("#D1FAE5");
            this.chipElig.ForeColor = System.Drawing.ColorTranslator.FromHtml("#065F46");
            this.pnlBorrower.Controls.Add(this.chipElig);
            // chipLimit
            this.chipLimit.Name = "chipLimit";
            this.chipLimit.Location = new System.Drawing.Point(124, 150);
            this.chipLimit.Size = new System.Drawing.Size(130, 22);
            this.chipLimit.TabIndex = 21;
            this.chipLimit.Text = "Limit used: 1 of 3";
            this.chipLimit.AutoSize = false;
            this.chipLimit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chipLimit.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.chipLimit.BackColor = System.Drawing.ColorTranslator.FromHtml("#DBEAFE");
            this.chipLimit.ForeColor = System.Drawing.ColorTranslator.FromHtml("#1E40AF");
            this.pnlBorrower.Controls.Add(this.chipLimit);
            // chipOver
            this.chipOver.Name = "chipOver";
            this.chipOver.Location = new System.Drawing.Point(264, 150);
            this.chipOver.Size = new System.Drawing.Size(100, 22);
            this.chipOver.TabIndex = 22;
            this.chipOver.Text = "No overdue";
            this.chipOver.AutoSize = false;
            this.chipOver.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chipOver.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.chipOver.BackColor = System.Drawing.ColorTranslator.FromHtml("#D1FAE5");
            this.chipOver.ForeColor = System.Drawing.ColorTranslator.FromHtml("#065F46");
            this.pnlBorrower.Controls.Add(this.chipOver);
            // pnlItems
            this.pnlItems.Name = "pnlItems";
            this.pnlItems.Location = new System.Drawing.Point(632, 70);
            this.pnlItems.Size = new System.Drawing.Size(622, 300);
            this.pnlItems.TabIndex = 23;
            this.pnlItems.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlItems);
            // lblI
            this.lblI.Name = "lblI";
            this.lblI.Location = new System.Drawing.Point(14, 12);
            this.lblI.Size = new System.Drawing.Size(200, 18);
            this.lblI.TabIndex = 24;
            this.lblI.Text = "2. ITEMS";
            this.lblI.AutoSize = false;
            this.lblI.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblI.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblI.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlItems.Controls.Add(this.lblI);
            // lblAssetTag
            this.lblAssetTag.Name = "lblAssetTag";
            this.lblAssetTag.Location = new System.Drawing.Point(14, 36);
            this.lblAssetTag.Size = new System.Drawing.Size(400, 16);
            this.lblAssetTag.TabIndex = 25;
            this.lblAssetTag.Text = "SCAN OR ENTER ASSET TAG";
            this.lblAssetTag.AutoSize = false;
            this.lblAssetTag.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAssetTag.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAssetTag.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlItems.Controls.Add(this.lblAssetTag);
            // txtAssetTag
            this.txtAssetTag.Name = "txtAssetTag";
            this.txtAssetTag.Location = new System.Drawing.Point(14, 54);
            this.txtAssetTag.Size = new System.Drawing.Size(400, 27);
            this.txtAssetTag.TabIndex = 26;
            this.txtAssetTag.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlItems.Controls.Add(this.txtAssetTag);
            // btnAddItem
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Location = new System.Drawing.Point(426, 54);
            this.btnAddItem.Size = new System.Drawing.Size(100, 34);
            this.btnAddItem.TabIndex = 27;
            this.btnAddItem.Text = "Add item";
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.BackColor = System.Drawing.ColorTranslator.FromHtml("#0F766E");this.btnAddItem.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnAddItem.FlatAppearance.BorderSize = 0;
            this.btnAddItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlItems.Controls.Add(this.btnAddItem);
            // dgvCheckoutItems
            this.dgvCheckoutItems.Name = "dgvCheckoutItems";
            this.dgvCheckoutItems.Location = new System.Drawing.Point(14, 100);
            this.dgvCheckoutItems.Size = new System.Drawing.Size(592, 184);
            this.dgvCheckoutItems.TabIndex = 28;
            this.dgvCheckoutItems.AllowUserToAddRows = false;this.dgvCheckoutItems.ReadOnly = true;this.dgvCheckoutItems.RowHeadersVisible = false;
            this.dgvCheckoutItems.BackgroundColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.dgvCheckoutItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvCheckoutItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCheckoutItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCheckoutItems.EnableHeadersVisualStyles = false;this.dgvCheckoutItems.RowTemplate.Height = 30;
            this.dgvCheckoutItems.ColumnHeadersHeight = 34;this.dgvCheckoutItems.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { BackColor = System.Drawing.ColorTranslator.FromHtml("#E5EAF0"), ForeColor = System.Drawing.ColorTranslator.FromHtml("#334155"), Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold) };
            this.dgvCheckoutItemsCol0 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvCheckoutItemsCol0.HeaderText = "Asset tag";this.dgvCheckoutItemsCol0.Name = "dgvCheckoutItemsCol0";
            this.dgvCheckoutItemsCol1 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvCheckoutItemsCol1.HeaderText = "Item";this.dgvCheckoutItemsCol1.Name = "dgvCheckoutItemsCol1";
            this.dgvCheckoutItemsCol2 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvCheckoutItemsCol2.HeaderText = "Availability";this.dgvCheckoutItemsCol2.Name = "dgvCheckoutItemsCol2";
            this.dgvCheckoutItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.dgvCheckoutItemsCol0, this.dgvCheckoutItemsCol1, this.dgvCheckoutItemsCol2 });
            this.pnlItems.Controls.Add(this.dgvCheckoutItems);
            // pnlTerms
            this.pnlTerms.Name = "pnlTerms";
            this.pnlTerms.Location = new System.Drawing.Point(236, 386);
            this.pnlTerms.Size = new System.Drawing.Size(1018, 190);
            this.pnlTerms.TabIndex = 29;
            this.pnlTerms.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlTerms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlTerms);
            // lblT
            this.lblT.Name = "lblT";
            this.lblT.Location = new System.Drawing.Point(14, 12);
            this.lblT.Size = new System.Drawing.Size(300, 18);
            this.lblT.TabIndex = 30;
            this.lblT.Text = "3. DATES AND CONDITION";
            this.lblT.AutoSize = false;
            this.lblT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblT.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblT.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlTerms.Controls.Add(this.lblT);
            // lblCheckoutDate
            this.lblCheckoutDate.Name = "lblCheckoutDate";
            this.lblCheckoutDate.Location = new System.Drawing.Point(14, 40);
            this.lblCheckoutDate.Size = new System.Drawing.Size(300, 16);
            this.lblCheckoutDate.TabIndex = 31;
            this.lblCheckoutDate.Text = "CHECKOUT DATE";
            this.lblCheckoutDate.AutoSize = false;
            this.lblCheckoutDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCheckoutDate.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCheckoutDate.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlTerms.Controls.Add(this.lblCheckoutDate);
            // dtpCheckoutDate
            this.dtpCheckoutDate.Name = "dtpCheckoutDate";
            this.dtpCheckoutDate.Location = new System.Drawing.Point(14, 58);
            this.dtpCheckoutDate.Size = new System.Drawing.Size(300, 27);
            this.dtpCheckoutDate.TabIndex = 32;
            this.dtpCheckoutDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.pnlTerms.Controls.Add(this.dtpCheckoutDate);
            // lblDueDate
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.Location = new System.Drawing.Point(14, 106);
            this.lblDueDate.Size = new System.Drawing.Size(300, 16);
            this.lblDueDate.TabIndex = 33;
            this.lblDueDate.Text = "DUE DATE";
            this.lblDueDate.AutoSize = false;
            this.lblDueDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDueDate.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDueDate.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlTerms.Controls.Add(this.lblDueDate);
            // dtpDueDate
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Location = new System.Drawing.Point(14, 124);
            this.dtpDueDate.Size = new System.Drawing.Size(300, 27);
            this.dtpDueDate.TabIndex = 34;
            this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.pnlTerms.Controls.Add(this.dtpDueDate);
            // lblCondition
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Location = new System.Drawing.Point(340, 40);
            this.lblCondition.Size = new System.Drawing.Size(300, 16);
            this.lblCondition.TabIndex = 35;
            this.lblCondition.Text = "CONDITION AT CHECKOUT";
            this.lblCondition.AutoSize = false;
            this.lblCondition.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCondition.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCondition.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlTerms.Controls.Add(this.lblCondition);
            // cmbCondition
            this.cmbCondition.Name = "cmbCondition";
            this.cmbCondition.Location = new System.Drawing.Point(340, 58);
            this.cmbCondition.Size = new System.Drawing.Size(300, 27);
            this.cmbCondition.TabIndex = 36;
            this.cmbCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCondition.Items.AddRange(new object[] { "Excellent", "Good", "Fair", "Poor" });
            this.cmbCondition.SelectedIndex = 0;
            this.pnlTerms.Controls.Add(this.cmbCondition);
            // lblStaff
            this.lblStaff.Name = "lblStaff";
            this.lblStaff.Location = new System.Drawing.Point(340, 106);
            this.lblStaff.Size = new System.Drawing.Size(300, 16);
            this.lblStaff.TabIndex = 37;
            this.lblStaff.Text = "ISSUING STAFF";
            this.lblStaff.AutoSize = false;
            this.lblStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStaff.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblStaff.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlTerms.Controls.Add(this.lblStaff);
            // txtStaff
            this.txtStaff.Name = "txtStaff";
            this.txtStaff.Location = new System.Drawing.Point(340, 124);
            this.txtStaff.Size = new System.Drawing.Size(300, 27);
            this.txtStaff.TabIndex = 38;
            this.txtStaff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTerms.Controls.Add(this.txtStaff);
            // lblNotes
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Location = new System.Drawing.Point(666, 40);
            this.lblNotes.Size = new System.Drawing.Size(336, 16);
            this.lblNotes.TabIndex = 39;
            this.lblNotes.Text = "ACCESSORIES AND NOTES";
            this.lblNotes.AutoSize = false;
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblNotes.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlTerms.Controls.Add(this.lblNotes);
            // txtNotes
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Location = new System.Drawing.Point(666, 58);
            this.txtNotes.Size = new System.Drawing.Size(336, 90);
            this.txtNotes.TabIndex = 40;
            this.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNotes.Multiline = true;
            this.pnlTerms.Controls.Add(this.txtNotes);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F5F8");this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "CheckoutForm";this.Text = "EquipTrack - Checkout";
            this.ResumeLayout(false);this.PerformLayout();
        }
    }
}
