namespace EquipTrack
{
    partial class DashboardForm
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
        private System.Windows.Forms.Button btnNewCheckout;
        private System.Windows.Forms.Button btnNewReservation;
        private System.Windows.Forms.Panel pnlStat0;
        private System.Windows.Forms.Label lblStatNum0;
        private System.Windows.Forms.Label lblStatCap0;
        private System.Windows.Forms.Panel pnlStat1;
        private System.Windows.Forms.Label lblStatNum1;
        private System.Windows.Forms.Label lblStatCap1;
        private System.Windows.Forms.Panel pnlStat2;
        private System.Windows.Forms.Label lblStatNum2;
        private System.Windows.Forms.Label lblStatCap2;
        private System.Windows.Forms.Panel pnlStat3;
        private System.Windows.Forms.Label lblStatNum3;
        private System.Windows.Forms.Label lblStatCap3;
        private System.Windows.Forms.Panel pnlDue;
        private System.Windows.Forms.Label lblDue;
        private System.Windows.Forms.DataGridView dgvDue;
        private System.Windows.Forms.Panel pnlAlerts;
        private System.Windows.Forms.Label lblAlerts;
        private System.Windows.Forms.Label chipAlert0;
        private System.Windows.Forms.Label chipAlert1;
        private System.Windows.Forms.Label chipAlert2;
        private System.Windows.Forms.Label chipAlert3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDueCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDueCol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDueCol2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDueCol3;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            pnlSidebar = new System.Windows.Forms.Panel();
            lblBrand = new System.Windows.Forms.Label();
            btnNavDashboard = new System.Windows.Forms.Button();
            btnNavEquipment = new System.Windows.Forms.Button();
            btnNavBorrowers = new System.Windows.Forms.Button();
            btnNavReservations = new System.Windows.Forms.Button();
            btnNavCheckout = new System.Windows.Forms.Button();
            btnNavReturns = new System.Windows.Forms.Button();
            btnNavMaintenance = new System.Windows.Forms.Button();
            btnNavReports = new System.Windows.Forms.Button();
            lblUser = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            btnNewCheckout = new System.Windows.Forms.Button();
            btnNewReservation = new System.Windows.Forms.Button();
            pnlStat0 = new System.Windows.Forms.Panel();
            lblStatNum0 = new System.Windows.Forms.Label();
            lblStatCap0 = new System.Windows.Forms.Label();
            pnlStat1 = new System.Windows.Forms.Panel();
            lblStatNum1 = new System.Windows.Forms.Label();
            lblStatCap1 = new System.Windows.Forms.Label();
            pnlStat2 = new System.Windows.Forms.Panel();
            lblStatNum2 = new System.Windows.Forms.Label();
            lblStatCap2 = new System.Windows.Forms.Label();
            pnlStat3 = new System.Windows.Forms.Panel();
            lblStatNum3 = new System.Windows.Forms.Label();
            lblStatCap3 = new System.Windows.Forms.Label();
            pnlDue = new System.Windows.Forms.Panel();
            lblDue = new System.Windows.Forms.Label();
            dgvDue = new System.Windows.Forms.DataGridView();
            dgvDueCol0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dgvDueCol1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dgvDueCol2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dgvDueCol3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            pnlAlerts = new System.Windows.Forms.Panel();
            lblAlerts = new System.Windows.Forms.Label();
            chipAlert0 = new System.Windows.Forms.Label();
            chipAlert1 = new System.Windows.Forms.Label();
            chipAlert2 = new System.Windows.Forms.Label();
            chipAlert3 = new System.Windows.Forms.Label();
            pnlSidebar.SuspendLayout();
            pnlStat0.SuspendLayout();
            pnlStat1.SuspendLayout();
            pnlStat2.SuspendLayout();
            pnlStat3.SuspendLayout();
            pnlDue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDue).BeginInit();
            pnlAlerts.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = System.Drawing.Color.FromArgb(20, 33, 61);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Controls.Add(btnNavDashboard);
            pnlSidebar.Controls.Add(btnNavEquipment);
            pnlSidebar.Controls.Add(btnNavBorrowers);
            pnlSidebar.Controls.Add(btnNavReservations);
            pnlSidebar.Controls.Add(btnNavCheckout);
            pnlSidebar.Controls.Add(btnNavReturns);
            pnlSidebar.Controls.Add(btnNavMaintenance);
            pnlSidebar.Controls.Add(btnNavReports);
            pnlSidebar.Controls.Add(lblUser);
            pnlSidebar.Location = new System.Drawing.Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new System.Drawing.Size(210, 780);
            pnlSidebar.TabIndex = 0;
            // 
            // lblBrand
            // 
            lblBrand.BackColor = System.Drawing.Color.FromArgb(20, 33, 61);
            lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            lblBrand.Location = new System.Drawing.Point(12, 18);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new System.Drawing.Size(186, 30);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "EquipTrack";
            lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnNavDashboard
            // 
            btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            btnNavDashboard.FlatAppearance.BorderSize = 0;
            btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            btnNavDashboard.Location = new System.Drawing.Point(12, 70);
            btnNavDashboard.Name = "btnNavDashboard";
            btnNavDashboard.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            btnNavDashboard.Size = new System.Drawing.Size(186, 38);
            btnNavDashboard.TabIndex = 2;
            btnNavDashboard.Text = "Dashboard";
            btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavDashboard.UseVisualStyleBackColor = false;
            btnNavDashboard.Click += btnNavDashboard_Click;
            // 
            // btnNavEquipment
            // 
            btnNavEquipment.BackColor = System.Drawing.Color.FromArgb(20, 33, 61);
            btnNavEquipment.FlatAppearance.BorderSize = 0;
            btnNavEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavEquipment.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnNavEquipment.Location = new System.Drawing.Point(12, 112);
            btnNavEquipment.Name = "btnNavEquipment";
            btnNavEquipment.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            btnNavEquipment.Size = new System.Drawing.Size(186, 38);
            btnNavEquipment.TabIndex = 3;
            btnNavEquipment.Text = "Equipment";
            btnNavEquipment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavEquipment.UseVisualStyleBackColor = false;
            // 
            // btnNavBorrowers
            // 
            btnNavBorrowers.BackColor = System.Drawing.Color.FromArgb(20, 33, 61);
            btnNavBorrowers.FlatAppearance.BorderSize = 0;
            btnNavBorrowers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavBorrowers.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnNavBorrowers.Location = new System.Drawing.Point(12, 154);
            btnNavBorrowers.Name = "btnNavBorrowers";
            btnNavBorrowers.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            btnNavBorrowers.Size = new System.Drawing.Size(186, 38);
            btnNavBorrowers.TabIndex = 4;
            btnNavBorrowers.Text = "Borrowers";
            btnNavBorrowers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavBorrowers.UseVisualStyleBackColor = false;
            // 
            // btnNavReservations
            // 
            btnNavReservations.BackColor = System.Drawing.Color.FromArgb(20, 33, 61);
            btnNavReservations.FlatAppearance.BorderSize = 0;
            btnNavReservations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavReservations.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnNavReservations.Location = new System.Drawing.Point(12, 196);
            btnNavReservations.Name = "btnNavReservations";
            btnNavReservations.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            btnNavReservations.Size = new System.Drawing.Size(186, 38);
            btnNavReservations.TabIndex = 5;
            btnNavReservations.Text = "Reservations";
            btnNavReservations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavReservations.UseVisualStyleBackColor = false;
            // 
            // btnNavCheckout
            // 
            btnNavCheckout.BackColor = System.Drawing.Color.FromArgb(20, 33, 61);
            btnNavCheckout.FlatAppearance.BorderSize = 0;
            btnNavCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavCheckout.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnNavCheckout.Location = new System.Drawing.Point(12, 238);
            btnNavCheckout.Name = "btnNavCheckout";
            btnNavCheckout.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            btnNavCheckout.Size = new System.Drawing.Size(186, 38);
            btnNavCheckout.TabIndex = 6;
            btnNavCheckout.Text = "Checkout";
            btnNavCheckout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavCheckout.UseVisualStyleBackColor = false;
            // 
            // btnNavReturns
            // 
            btnNavReturns.BackColor = System.Drawing.Color.FromArgb(20, 33, 61);
            btnNavReturns.FlatAppearance.BorderSize = 0;
            btnNavReturns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavReturns.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnNavReturns.Location = new System.Drawing.Point(12, 280);
            btnNavReturns.Name = "btnNavReturns";
            btnNavReturns.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            btnNavReturns.Size = new System.Drawing.Size(186, 38);
            btnNavReturns.TabIndex = 7;
            btnNavReturns.Text = "Returns";
            btnNavReturns.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavReturns.UseVisualStyleBackColor = false;
            // 
            // btnNavMaintenance
            // 
            btnNavMaintenance.BackColor = System.Drawing.Color.FromArgb(20, 33, 61);
            btnNavMaintenance.FlatAppearance.BorderSize = 0;
            btnNavMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavMaintenance.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnNavMaintenance.Location = new System.Drawing.Point(12, 322);
            btnNavMaintenance.Name = "btnNavMaintenance";
            btnNavMaintenance.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            btnNavMaintenance.Size = new System.Drawing.Size(186, 38);
            btnNavMaintenance.TabIndex = 8;
            btnNavMaintenance.Text = "Maintenance";
            btnNavMaintenance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavMaintenance.UseVisualStyleBackColor = false;
            // 
            // btnNavReports
            // 
            btnNavReports.BackColor = System.Drawing.Color.FromArgb(20, 33, 61);
            btnNavReports.FlatAppearance.BorderSize = 0;
            btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavReports.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnNavReports.Location = new System.Drawing.Point(12, 364);
            btnNavReports.Name = "btnNavReports";
            btnNavReports.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            btnNavReports.Size = new System.Drawing.Size(186, 38);
            btnNavReports.TabIndex = 9;
            btnNavReports.Text = "Reports";
            btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavReports.UseVisualStyleBackColor = false;
            // 
            // lblUser
            // 
            lblUser.BackColor = System.Drawing.Color.FromArgb(20, 33, 61);
            lblUser.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            lblUser.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            lblUser.Location = new System.Drawing.Point(12, 730);
            lblUser.Name = "lblUser";
            lblUser.Size = new System.Drawing.Size(186, 36);
            lblUser.TabIndex = 10;
            lblUser.Text = "Signed in: M. Reyes (Staff)";
            lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitle
            // 
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(27, 36, 51);
            lblTitle.Location = new System.Drawing.Point(236, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(600, 34);
            lblTitle.TabIndex = 11;
            lblTitle.Text = "Dashboard";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnNewCheckout
            // 
            btnNewCheckout.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            btnNewCheckout.FlatAppearance.BorderSize = 0;
            btnNewCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNewCheckout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnNewCheckout.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            btnNewCheckout.Location = new System.Drawing.Point(1114, 18);
            btnNewCheckout.Name = "btnNewCheckout";
            btnNewCheckout.Size = new System.Drawing.Size(140, 34);
            btnNewCheckout.TabIndex = 12;
            btnNewCheckout.Text = "New checkout";
            btnNewCheckout.UseVisualStyleBackColor = false;
            // 
            // btnNewReservation
            // 
            btnNewReservation.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            btnNewReservation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(15, 118, 110);
            btnNewReservation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNewReservation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnNewReservation.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            btnNewReservation.Location = new System.Drawing.Point(964, 18);
            btnNewReservation.Name = "btnNewReservation";
            btnNewReservation.Size = new System.Drawing.Size(140, 34);
            btnNewReservation.TabIndex = 13;
            btnNewReservation.Text = "New reservation";
            btnNewReservation.UseVisualStyleBackColor = false;
            // 
            // pnlStat0
            // 
            pnlStat0.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            pnlStat0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlStat0.Controls.Add(lblStatNum0);
            pnlStat0.Controls.Add(lblStatCap0);
            pnlStat0.Location = new System.Drawing.Point(236, 70);
            pnlStat0.Name = "pnlStat0";
            pnlStat0.Size = new System.Drawing.Size(242, 90);
            pnlStat0.TabIndex = 14;
            // 
            // lblStatNum0
            // 
            lblStatNum0.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            lblStatNum0.ForeColor = System.Drawing.Color.FromArgb(6, 95, 70);
            lblStatNum0.Location = new System.Drawing.Point(14, 10);
            lblStatNum0.Name = "lblStatNum0";
            lblStatNum0.Size = new System.Drawing.Size(200, 40);
            lblStatNum0.TabIndex = 15;
            lblStatNum0.Text = "142";
            lblStatNum0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatCap0
            // 
            lblStatCap0.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblStatCap0.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblStatCap0.Location = new System.Drawing.Point(14, 56);
            lblStatCap0.Name = "lblStatCap0";
            lblStatCap0.Size = new System.Drawing.Size(200, 20);
            lblStatCap0.TabIndex = 16;
            lblStatCap0.Text = "AVAILABLE";
            lblStatCap0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStat1
            // 
            pnlStat1.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            pnlStat1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlStat1.Controls.Add(lblStatNum1);
            pnlStat1.Controls.Add(lblStatCap1);
            pnlStat1.Location = new System.Drawing.Point(494, 70);
            pnlStat1.Name = "pnlStat1";
            pnlStat1.Size = new System.Drawing.Size(242, 90);
            pnlStat1.TabIndex = 17;
            // 
            // lblStatNum1
            // 
            lblStatNum1.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            lblStatNum1.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            lblStatNum1.Location = new System.Drawing.Point(14, 10);
            lblStatNum1.Name = "lblStatNum1";
            lblStatNum1.Size = new System.Drawing.Size(200, 40);
            lblStatNum1.TabIndex = 18;
            lblStatNum1.Text = "38";
            lblStatNum1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatCap1
            // 
            lblStatCap1.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblStatCap1.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblStatCap1.Location = new System.Drawing.Point(14, 56);
            lblStatCap1.Name = "lblStatCap1";
            lblStatCap1.Size = new System.Drawing.Size(200, 20);
            lblStatCap1.TabIndex = 19;
            lblStatCap1.Text = "CHECKED OUT";
            lblStatCap1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStat2
            // 
            pnlStat2.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            pnlStat2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlStat2.Controls.Add(lblStatNum2);
            pnlStat2.Controls.Add(lblStatCap2);
            pnlStat2.Location = new System.Drawing.Point(752, 70);
            pnlStat2.Name = "pnlStat2";
            pnlStat2.Size = new System.Drawing.Size(242, 90);
            pnlStat2.TabIndex = 20;
            // 
            // lblStatNum2
            // 
            lblStatNum2.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            lblStatNum2.ForeColor = System.Drawing.Color.FromArgb(153, 27, 27);
            lblStatNum2.Location = new System.Drawing.Point(14, 10);
            lblStatNum2.Name = "lblStatNum2";
            lblStatNum2.Size = new System.Drawing.Size(200, 40);
            lblStatNum2.TabIndex = 21;
            lblStatNum2.Text = "6";
            lblStatNum2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatCap2
            // 
            lblStatCap2.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblStatCap2.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblStatCap2.Location = new System.Drawing.Point(14, 56);
            lblStatCap2.Name = "lblStatCap2";
            lblStatCap2.Size = new System.Drawing.Size(200, 20);
            lblStatCap2.TabIndex = 22;
            lblStatCap2.Text = "OVERDUE";
            lblStatCap2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStat3
            // 
            pnlStat3.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            pnlStat3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlStat3.Controls.Add(lblStatNum3);
            pnlStat3.Controls.Add(lblStatCap3);
            pnlStat3.Location = new System.Drawing.Point(1010, 70);
            pnlStat3.Name = "pnlStat3";
            pnlStat3.Size = new System.Drawing.Size(242, 90);
            pnlStat3.TabIndex = 23;
            // 
            // lblStatNum3
            // 
            lblStatNum3.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            lblStatNum3.ForeColor = System.Drawing.Color.FromArgb(146, 64, 14);
            lblStatNum3.Location = new System.Drawing.Point(14, 10);
            lblStatNum3.Name = "lblStatNum3";
            lblStatNum3.Size = new System.Drawing.Size(200, 40);
            lblStatNum3.TabIndex = 24;
            lblStatNum3.Text = "9";
            lblStatNum3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatCap3
            // 
            lblStatCap3.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblStatCap3.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblStatCap3.Location = new System.Drawing.Point(14, 56);
            lblStatCap3.Name = "lblStatCap3";
            lblStatCap3.Size = new System.Drawing.Size(200, 20);
            lblStatCap3.TabIndex = 25;
            lblStatCap3.Text = "UNDER MAINTENANCE";
            lblStatCap3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlDue
            // 
            pnlDue.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            pnlDue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlDue.Controls.Add(lblDue);
            pnlDue.Controls.Add(dgvDue);
            pnlDue.Location = new System.Drawing.Point(236, 180);
            pnlDue.Name = "pnlDue";
            pnlDue.Size = new System.Drawing.Size(620, 560);
            pnlDue.TabIndex = 26;
            // 
            // lblDue
            // 
            lblDue.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblDue.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblDue.Location = new System.Drawing.Point(14, 12);
            lblDue.Name = "lblDue";
            lblDue.Size = new System.Drawing.Size(300, 18);
            lblDue.TabIndex = 27;
            lblDue.Text = "DUE SOON AND OVERDUE";
            lblDue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvDue
            // 
            dgvDue.AllowUserToAddRows = false;
            dgvDue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvDue.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dgvDue.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDue.ColumnHeadersHeight = 34;
            dgvDue.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dgvDueCol0, dgvDueCol1, dgvDueCol2, dgvDueCol3 });
            dgvDue.EnableHeadersVisualStyles = false;
            dgvDue.Location = new System.Drawing.Point(14, 40);
            dgvDue.Name = "dgvDue";
            dgvDue.ReadOnly = true;
            dgvDue.RowHeadersVisible = false;
            dgvDue.RowTemplate.Height = 30;
            dgvDue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvDue.Size = new System.Drawing.Size(590, 500);
            dgvDue.TabIndex = 28;
            // 
            // dgvDueCol0
            // 
            dgvDueCol0.HeaderText = "Item";
            dgvDueCol0.Name = "dgvDueCol0";
            dgvDueCol0.ReadOnly = true;
            // 
            // dgvDueCol1
            // 
            dgvDueCol1.HeaderText = "Borrower";
            dgvDueCol1.Name = "dgvDueCol1";
            dgvDueCol1.ReadOnly = true;
            // 
            // dgvDueCol2
            // 
            dgvDueCol2.HeaderText = "Due date";
            dgvDueCol2.Name = "dgvDueCol2";
            dgvDueCol2.ReadOnly = true;
            // 
            // dgvDueCol3
            // 
            dgvDueCol3.HeaderText = "Status";
            dgvDueCol3.Name = "dgvDueCol3";
            dgvDueCol3.ReadOnly = true;
            // 
            // pnlAlerts
            // 
            pnlAlerts.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            pnlAlerts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlAlerts.Controls.Add(lblAlerts);
            pnlAlerts.Controls.Add(chipAlert0);
            pnlAlerts.Controls.Add(chipAlert1);
            pnlAlerts.Controls.Add(chipAlert2);
            pnlAlerts.Controls.Add(chipAlert3);
            pnlAlerts.Location = new System.Drawing.Point(872, 180);
            pnlAlerts.Name = "pnlAlerts";
            pnlAlerts.Size = new System.Drawing.Size(382, 560);
            pnlAlerts.TabIndex = 29;
            // 
            // lblAlerts
            // 
            lblAlerts.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblAlerts.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblAlerts.Location = new System.Drawing.Point(14, 12);
            lblAlerts.Name = "lblAlerts";
            lblAlerts.Size = new System.Drawing.Size(300, 18);
            lblAlerts.TabIndex = 30;
            lblAlerts.Text = "ALERTS";
            lblAlerts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chipAlert0
            // 
            chipAlert0.BackColor = System.Drawing.Color.FromArgb(254, 226, 226);
            chipAlert0.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            chipAlert0.ForeColor = System.Drawing.Color.FromArgb(153, 27, 27);
            chipAlert0.Location = new System.Drawing.Point(14, 44);
            chipAlert0.Name = "chipAlert0";
            chipAlert0.Size = new System.Drawing.Size(260, 22);
            chipAlert0.TabIndex = 31;
            chipAlert0.Text = "6 overdue items";
            chipAlert0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chipAlert1
            // 
            chipAlert1.BackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            chipAlert1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            chipAlert1.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            chipAlert1.Location = new System.Drawing.Point(14, 80);
            chipAlert1.Name = "chipAlert1";
            chipAlert1.Size = new System.Drawing.Size(260, 22);
            chipAlert1.TabIndex = 32;
            chipAlert1.Text = "4 pending reservation requests";
            chipAlert1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chipAlert2
            // 
            chipAlert2.BackColor = System.Drawing.Color.FromArgb(254, 243, 199);
            chipAlert2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            chipAlert2.ForeColor = System.Drawing.Color.FromArgb(146, 64, 14);
            chipAlert2.Location = new System.Drawing.Point(14, 116);
            chipAlert2.Name = "chipAlert2";
            chipAlert2.Size = new System.Drawing.Size(260, 22);
            chipAlert2.TabIndex = 33;
            chipAlert2.Text = "3 maintenance due this week";
            chipAlert2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chipAlert3
            // 
            chipAlert3.BackColor = System.Drawing.Color.FromArgb(254, 226, 226);
            chipAlert3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            chipAlert3.ForeColor = System.Drawing.Color.FromArgb(153, 27, 27);
            chipAlert3.Location = new System.Drawing.Point(14, 152);
            chipAlert3.Name = "chipAlert3";
            chipAlert3.Size = new System.Drawing.Size(260, 22);
            chipAlert3.TabIndex = 34;
            chipAlert3.Text = "2 unresolved damage reports";
            chipAlert3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            ClientSize = new System.Drawing.Size(1280, 780);
            Controls.Add(pnlSidebar);
            Controls.Add(lblTitle);
            Controls.Add(btnNewCheckout);
            Controls.Add(btnNewReservation);
            Controls.Add(pnlStat0);
            Controls.Add(pnlStat1);
            Controls.Add(pnlStat2);
            Controls.Add(pnlStat3);
            Controls.Add(pnlDue);
            Controls.Add(pnlAlerts);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DashboardForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "EquipTrack - Dashboard";
            pnlSidebar.ResumeLayout(false);
            pnlStat0.ResumeLayout(false);
            pnlStat1.ResumeLayout(false);
            pnlStat2.ResumeLayout(false);
            pnlStat3.ResumeLayout(false);
            pnlDue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDue).EndInit();
            pnlAlerts.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
