namespace EquipTrack
{
    partial class ReturnForm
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
        private System.Windows.Forms.Button btnRecordReturn;
        private System.Windows.Forms.Panel pnlActive;
        private System.Windows.Forms.Label lblFindCheckout;
        private System.Windows.Forms.TextBox txtFindCheckout;
        private System.Windows.Forms.Button btnFindCheckout;
        private System.Windows.Forms.Label lblActiveInfo;
        private System.Windows.Forms.Panel pnlReturnDate;
        private System.Windows.Forms.Label lblReturnDate;
        private System.Windows.Forms.DateTimePicker dtpReturnDate;
        private System.Windows.Forms.Label chipOverdue;
        private System.Windows.Forms.Panel pnlChecklist;
        private System.Windows.Forms.Label lblCL;
        private System.Windows.Forms.DataGridView dgvChecklist;
        private System.Windows.Forms.Panel pnlIssue;
        private System.Windows.Forms.Label lblIS;
        private System.Windows.Forms.Label lblIssueType;
        private System.Windows.Forms.ComboBox cmbIssueType;
        private System.Windows.Forms.Label lblIssueNotes;
        private System.Windows.Forms.TextBox txtIssueNotes;
        private System.Windows.Forms.Button btnAddPhoto;
        private System.Windows.Forms.Label lblNewStatus;
        private System.Windows.Forms.ComboBox cmbNewStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvChecklistCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvChecklistCol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvChecklistCol2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvChecklistCol3;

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
            this.btnRecordReturn = new System.Windows.Forms.Button();
            this.pnlActive = new System.Windows.Forms.Panel();
            this.lblFindCheckout = new System.Windows.Forms.Label();
            this.txtFindCheckout = new System.Windows.Forms.TextBox();
            this.btnFindCheckout = new System.Windows.Forms.Button();
            this.lblActiveInfo = new System.Windows.Forms.Label();
            this.pnlReturnDate = new System.Windows.Forms.Panel();
            this.lblReturnDate = new System.Windows.Forms.Label();
            this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
            this.chipOverdue = new System.Windows.Forms.Label();
            this.pnlChecklist = new System.Windows.Forms.Panel();
            this.lblCL = new System.Windows.Forms.Label();
            this.dgvChecklist = new System.Windows.Forms.DataGridView();
            this.pnlIssue = new System.Windows.Forms.Panel();
            this.lblIS = new System.Windows.Forms.Label();
            this.lblIssueType = new System.Windows.Forms.Label();
            this.cmbIssueType = new System.Windows.Forms.ComboBox();
            this.lblIssueNotes = new System.Windows.Forms.Label();
            this.txtIssueNotes = new System.Windows.Forms.TextBox();
            this.btnAddPhoto = new System.Windows.Forms.Button();
            this.lblNewStatus = new System.Windows.Forms.Label();
            this.cmbNewStatus = new System.Windows.Forms.ComboBox();
            // pnlSidebar
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Size = new System.Drawing.Size(210, 780);
            this.pnlSidebar.TabIndex = 0;
            this.pnlSidebar.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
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
            this.lblBrand.BackColor = System.Drawing.ColorTranslator.FromHtml("#202334");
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
            this.btnNavEquipment.TabIndex = 3;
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
            this.btnNavBorrowers.TabIndex = 4;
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
            this.btnNavReservations.TabIndex = 5;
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
            this.btnNavCheckout.TabIndex = 6;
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
            this.btnNavReturns.TabIndex = 7;
            this.btnNavReturns.Text = "Returns";
            this.btnNavReturns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReturns.UseVisualStyleBackColor = false;
            this.btnNavReturns.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnNavReturns.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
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
            this.btnNavReports.TabIndex = 9;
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
            this.lblUser.TabIndex = 10;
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
            this.lblTitle.Size = new System.Drawing.Size(600, 34);
            this.lblTitle.TabIndex = 11;
            this.lblTitle.Text = "Return and Condition Assessment";
            this.lblTitle.AutoSize = false;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.Controls.Add(this.lblTitle);
            // btnRecordReturn
            this.btnRecordReturn.Name = "btnRecordReturn";
            this.btnRecordReturn.Location = new System.Drawing.Point(1114, 706);
            this.btnRecordReturn.Size = new System.Drawing.Size(140, 34);
            this.btnRecordReturn.TabIndex = 12;
            this.btnRecordReturn.Text = "Record return";
            this.btnRecordReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordReturn.UseVisualStyleBackColor = false;
            this.btnRecordReturn.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");this.btnRecordReturn.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnRecordReturn.FlatAppearance.BorderSize = 0;
            this.btnRecordReturn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.btnRecordReturn);
            // pnlActive
            this.pnlActive.Name = "pnlActive";
            this.pnlActive.Location = new System.Drawing.Point(236, 76);
            this.pnlActive.Size = new System.Drawing.Size(680, 110);
            this.pnlActive.TabIndex = 13;
            this.pnlActive.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlActive.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlActive);
            // lblFindCheckout
            this.lblFindCheckout.Name = "lblFindCheckout";
            this.lblFindCheckout.Location = new System.Drawing.Point(14, 12);
            this.lblFindCheckout.Size = new System.Drawing.Size(400, 16);
            this.lblFindCheckout.TabIndex = 14;
            this.lblFindCheckout.Text = "FIND ACTIVE CHECKOUT";
            this.lblFindCheckout.AutoSize = false;
            this.lblFindCheckout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFindCheckout.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblFindCheckout.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlActive.Controls.Add(this.lblFindCheckout);
            // txtFindCheckout
            this.txtFindCheckout.Name = "txtFindCheckout";
            this.txtFindCheckout.Location = new System.Drawing.Point(14, 30);
            this.txtFindCheckout.Size = new System.Drawing.Size(400, 27);
            this.txtFindCheckout.TabIndex = 15;
            this.txtFindCheckout.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlActive.Controls.Add(this.txtFindCheckout);
            // btnFindCheckout
            this.btnFindCheckout.Name = "btnFindCheckout";
            this.btnFindCheckout.Location = new System.Drawing.Point(426, 30);
            this.btnFindCheckout.Size = new System.Drawing.Size(90, 34);
            this.btnFindCheckout.TabIndex = 16;
            this.btnFindCheckout.Text = "Find";
            this.btnFindCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindCheckout.UseVisualStyleBackColor = false;
            this.btnFindCheckout.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnFindCheckout.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");this.btnFindCheckout.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnFindCheckout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlActive.Controls.Add(this.btnFindCheckout);
            // lblActiveInfo
            this.lblActiveInfo.Name = "lblActiveInfo";
            this.lblActiveInfo.Location = new System.Drawing.Point(14, 76);
            this.lblActiveInfo.Size = new System.Drawing.Size(650, 24);
            this.lblActiveInfo.TabIndex = 17;
            this.lblActiveInfo.Text = "Item - Borrower - Out date - Due date";
            this.lblActiveInfo.AutoSize = false;
            this.lblActiveInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblActiveInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblActiveInfo.ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.pnlActive.Controls.Add(this.lblActiveInfo);
            // pnlReturnDate
            this.pnlReturnDate.Name = "pnlReturnDate";
            this.pnlReturnDate.Location = new System.Drawing.Point(932, 76);
            this.pnlReturnDate.Size = new System.Drawing.Size(322, 110);
            this.pnlReturnDate.TabIndex = 18;
            this.pnlReturnDate.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlReturnDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlReturnDate);
            // lblReturnDate
            this.lblReturnDate.Name = "lblReturnDate";
            this.lblReturnDate.Location = new System.Drawing.Point(14, 12);
            this.lblReturnDate.Size = new System.Drawing.Size(294, 16);
            this.lblReturnDate.TabIndex = 19;
            this.lblReturnDate.Text = "ACTUAL RETURN DATE";
            this.lblReturnDate.AutoSize = false;
            this.lblReturnDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblReturnDate.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblReturnDate.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlReturnDate.Controls.Add(this.lblReturnDate);
            // dtpReturnDate
            this.dtpReturnDate.Name = "dtpReturnDate";
            this.dtpReturnDate.Location = new System.Drawing.Point(14, 30);
            this.dtpReturnDate.Size = new System.Drawing.Size(294, 27);
            this.dtpReturnDate.TabIndex = 20;
            this.dtpReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.pnlReturnDate.Controls.Add(this.dtpReturnDate);
            // chipOverdue
            this.chipOverdue.Name = "chipOverdue";
            this.chipOverdue.Location = new System.Drawing.Point(14, 76);
            this.chipOverdue.Size = new System.Drawing.Size(130, 22);
            this.chipOverdue.TabIndex = 21;
            this.chipOverdue.Text = "Overdue days: 0";
            this.chipOverdue.AutoSize = false;
            this.chipOverdue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chipOverdue.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.chipOverdue.BackColor = System.Drawing.ColorTranslator.FromHtml("#D1FAE5");
            this.chipOverdue.ForeColor = System.Drawing.ColorTranslator.FromHtml("#065F46");
            this.pnlReturnDate.Controls.Add(this.chipOverdue);
            // pnlChecklist
            this.pnlChecklist.Name = "pnlChecklist";
            this.pnlChecklist.Location = new System.Drawing.Point(236, 202);
            this.pnlChecklist.Size = new System.Drawing.Size(680, 484);
            this.pnlChecklist.TabIndex = 22;
            this.pnlChecklist.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlChecklist.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlChecklist);
            // lblCL
            this.lblCL.Name = "lblCL";
            this.lblCL.Location = new System.Drawing.Point(14, 12);
            this.lblCL.Size = new System.Drawing.Size(300, 18);
            this.lblCL.TabIndex = 23;
            this.lblCL.Text = "CONDITION CHECKLIST";
            this.lblCL.AutoSize = false;
            this.lblCL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCL.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCL.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlChecklist.Controls.Add(this.lblCL);
            // dgvChecklist
            this.dgvChecklist.Name = "dgvChecklist";
            this.dgvChecklist.Location = new System.Drawing.Point(14, 40);
            this.dgvChecklist.Size = new System.Drawing.Size(652, 428);
            this.dgvChecklist.TabIndex = 24;
            this.dgvChecklist.AllowUserToAddRows = false;this.dgvChecklist.ReadOnly = true;this.dgvChecklist.RowHeadersVisible = false;
            this.dgvChecklist.BackgroundColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.dgvChecklist.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvChecklist.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChecklist.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChecklist.GridColor = System.Drawing.ColorTranslator.FromHtml("#DDE1EB");
            this.dgvChecklist.DefaultCellStyle.SelectionBackColor = System.Drawing.ColorTranslator.FromHtml("#EFEBFA");
            this.dgvChecklist.DefaultCellStyle.SelectionForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.dgvChecklist.EnableHeadersVisualStyles = false;this.dgvChecklist.RowTemplate.Height = 30;
            this.dgvChecklist.ColumnHeadersHeight = 34;this.dgvChecklist.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { BackColor = System.Drawing.ColorTranslator.FromHtml("#EFEBFA"), ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536"), Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold) };
            this.dgvChecklistCol0 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvChecklistCol0.HeaderText = "Component / accessory";this.dgvChecklistCol0.Name = "dgvChecklistCol0";
            this.dgvChecklistCol1 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvChecklistCol1.HeaderText = "At checkout";this.dgvChecklistCol1.Name = "dgvChecklistCol1";
            this.dgvChecklistCol2 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvChecklistCol2.HeaderText = "At return";this.dgvChecklistCol2.Name = "dgvChecklistCol2";
            this.dgvChecklistCol3 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvChecklistCol3.HeaderText = "Missing?";this.dgvChecklistCol3.Name = "dgvChecklistCol3";
            this.dgvChecklist.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.dgvChecklistCol0, this.dgvChecklistCol1, this.dgvChecklistCol2, this.dgvChecklistCol3 });
            this.pnlChecklist.Controls.Add(this.dgvChecklist);
            // pnlIssue
            this.pnlIssue.Name = "pnlIssue";
            this.pnlIssue.Location = new System.Drawing.Point(932, 202);
            this.pnlIssue.Size = new System.Drawing.Size(322, 484);
            this.pnlIssue.TabIndex = 25;
            this.pnlIssue.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlIssue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlIssue);
            // lblIS
            this.lblIS.Name = "lblIS";
            this.lblIS.Location = new System.Drawing.Point(14, 12);
            this.lblIS.Size = new System.Drawing.Size(290, 18);
            this.lblIS.TabIndex = 26;
            this.lblIS.Text = "ISSUE NOTES";
            this.lblIS.AutoSize = false;
            this.lblIS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblIS.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblIS.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlIssue.Controls.Add(this.lblIS);
            // lblIssueType
            this.lblIssueType.Name = "lblIssueType";
            this.lblIssueType.Location = new System.Drawing.Point(14, 40);
            this.lblIssueType.Size = new System.Drawing.Size(294, 16);
            this.lblIssueType.TabIndex = 27;
            this.lblIssueType.Text = "ISSUE TYPE";
            this.lblIssueType.AutoSize = false;
            this.lblIssueType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblIssueType.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblIssueType.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlIssue.Controls.Add(this.lblIssueType);
            // cmbIssueType
            this.cmbIssueType.Name = "cmbIssueType";
            this.cmbIssueType.Location = new System.Drawing.Point(14, 58);
            this.cmbIssueType.Size = new System.Drawing.Size(294, 27);
            this.cmbIssueType.TabIndex = 28;
            this.cmbIssueType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIssueType.Items.AddRange(new object[] { "No issue", "Damage", "Loss", "Missing accessory" });
            this.cmbIssueType.SelectedIndex = 0;
            this.pnlIssue.Controls.Add(this.cmbIssueType);
            // lblIssueNotes
            this.lblIssueNotes.Name = "lblIssueNotes";
            this.lblIssueNotes.Location = new System.Drawing.Point(14, 106);
            this.lblIssueNotes.Size = new System.Drawing.Size(294, 16);
            this.lblIssueNotes.TabIndex = 29;
            this.lblIssueNotes.Text = "NOTES";
            this.lblIssueNotes.AutoSize = false;
            this.lblIssueNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblIssueNotes.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblIssueNotes.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlIssue.Controls.Add(this.lblIssueNotes);
            // txtIssueNotes
            this.txtIssueNotes.Name = "txtIssueNotes";
            this.txtIssueNotes.Location = new System.Drawing.Point(14, 124);
            this.txtIssueNotes.Size = new System.Drawing.Size(294, 140);
            this.txtIssueNotes.TabIndex = 30;
            this.txtIssueNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIssueNotes.Multiline = true;
            this.pnlIssue.Controls.Add(this.txtIssueNotes);
            // btnAddPhoto
            this.btnAddPhoto.Name = "btnAddPhoto";
            this.btnAddPhoto.Location = new System.Drawing.Point(14, 282);
            this.btnAddPhoto.Size = new System.Drawing.Size(160, 34);
            this.btnAddPhoto.TabIndex = 31;
            this.btnAddPhoto.Text = "Attach photo";
            this.btnAddPhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPhoto.UseVisualStyleBackColor = false;
            this.btnAddPhoto.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnAddPhoto.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");this.btnAddPhoto.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnAddPhoto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlIssue.Controls.Add(this.btnAddPhoto);
            // lblNewStatus
            this.lblNewStatus.Name = "lblNewStatus";
            this.lblNewStatus.Location = new System.Drawing.Point(14, 336);
            this.lblNewStatus.Size = new System.Drawing.Size(294, 16);
            this.lblNewStatus.TabIndex = 32;
            this.lblNewStatus.Text = "SET ITEM STATUS";
            this.lblNewStatus.AutoSize = false;
            this.lblNewStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNewStatus.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblNewStatus.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlIssue.Controls.Add(this.lblNewStatus);
            // cmbNewStatus
            this.cmbNewStatus.Name = "cmbNewStatus";
            this.cmbNewStatus.Location = new System.Drawing.Point(14, 354);
            this.cmbNewStatus.Size = new System.Drawing.Size(294, 27);
            this.cmbNewStatus.TabIndex = 33;
            this.cmbNewStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNewStatus.Items.AddRange(new object[] { "Available", "Under Maintenance", "Lost" });
            this.cmbNewStatus.SelectedIndex = 0;
            this.pnlIssue.Controls.Add(this.cmbNewStatus);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F6FA");this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "ReturnForm";this.Text = "EquipTrack - Return and Condition Assessment";
            this.ResumeLayout(false);this.PerformLayout();
        }
    }
}
