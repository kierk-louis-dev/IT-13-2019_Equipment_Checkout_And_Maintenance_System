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
            this.btnNewCheckout = new System.Windows.Forms.Button();
            this.btnNewReservation = new System.Windows.Forms.Button();
            this.pnlStat0 = new System.Windows.Forms.Panel();
            this.lblStatNum0 = new System.Windows.Forms.Label();
            this.lblStatCap0 = new System.Windows.Forms.Label();
            this.pnlStat1 = new System.Windows.Forms.Panel();
            this.lblStatNum1 = new System.Windows.Forms.Label();
            this.lblStatCap1 = new System.Windows.Forms.Label();
            this.pnlStat2 = new System.Windows.Forms.Panel();
            this.lblStatNum2 = new System.Windows.Forms.Label();
            this.lblStatCap2 = new System.Windows.Forms.Label();
            this.pnlStat3 = new System.Windows.Forms.Panel();
            this.lblStatNum3 = new System.Windows.Forms.Label();
            this.lblStatCap3 = new System.Windows.Forms.Label();
            this.pnlDue = new System.Windows.Forms.Panel();
            this.lblDue = new System.Windows.Forms.Label();
            this.dgvDue = new System.Windows.Forms.DataGridView();
            this.pnlAlerts = new System.Windows.Forms.Panel();
            this.lblAlerts = new System.Windows.Forms.Label();
            this.chipAlert0 = new System.Windows.Forms.Label();
            this.chipAlert1 = new System.Windows.Forms.Label();
            this.chipAlert2 = new System.Windows.Forms.Label();
            this.chipAlert3 = new System.Windows.Forms.Label();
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
            this.btnNavDashboard.BackColor = System.Drawing.ColorTranslator.FromHtml("#0F766E");
            this.btnNavDashboard.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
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
            this.btnNavCheckout.BackColor = System.Drawing.ColorTranslator.FromHtml("#14213D");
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
            this.lblTitle.Text = "Dashboard";
            this.lblTitle.AutoSize = false;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#1B2433");
            this.Controls.Add(this.lblTitle);
            // btnNewCheckout
            this.btnNewCheckout.Name = "btnNewCheckout";
            this.btnNewCheckout.Location = new System.Drawing.Point(1114, 18);
            this.btnNewCheckout.Size = new System.Drawing.Size(140, 34);
            this.btnNewCheckout.TabIndex = 12;
            this.btnNewCheckout.Text = "New checkout";
            this.btnNewCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewCheckout.UseVisualStyleBackColor = false;
            this.btnNewCheckout.BackColor = System.Drawing.ColorTranslator.FromHtml("#0F766E");this.btnNewCheckout.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnNewCheckout.FlatAppearance.BorderSize = 0;
            this.btnNewCheckout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.btnNewCheckout);
            // btnNewReservation
            this.btnNewReservation.Name = "btnNewReservation";
            this.btnNewReservation.Location = new System.Drawing.Point(964, 18);
            this.btnNewReservation.Size = new System.Drawing.Size(140, 34);
            this.btnNewReservation.TabIndex = 13;
            this.btnNewReservation.Text = "New reservation";
            this.btnNewReservation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewReservation.UseVisualStyleBackColor = false;
            this.btnNewReservation.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnNewReservation.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0F766E");this.btnNewReservation.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#0F766E");
            this.btnNewReservation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.btnNewReservation);
            // pnlStat0
            this.pnlStat0.Name = "pnlStat0";
            this.pnlStat0.Location = new System.Drawing.Point(236, 70);
            this.pnlStat0.Size = new System.Drawing.Size(242, 90);
            this.pnlStat0.TabIndex = 14;
            this.pnlStat0.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlStat0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlStat0);
            // lblStatNum0
            this.lblStatNum0.Name = "lblStatNum0";
            this.lblStatNum0.Location = new System.Drawing.Point(14, 10);
            this.lblStatNum0.Size = new System.Drawing.Size(200, 40);
            this.lblStatNum0.TabIndex = 15;
            this.lblStatNum0.Text = "142";
            this.lblStatNum0.AutoSize = false;
            this.lblStatNum0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatNum0.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblStatNum0.ForeColor = System.Drawing.ColorTranslator.FromHtml("#065F46");
            this.pnlStat0.Controls.Add(this.lblStatNum0);
            // lblStatCap0
            this.lblStatCap0.Name = "lblStatCap0";
            this.lblStatCap0.Location = new System.Drawing.Point(14, 56);
            this.lblStatCap0.Size = new System.Drawing.Size(200, 20);
            this.lblStatCap0.TabIndex = 16;
            this.lblStatCap0.Text = "AVAILABLE";
            this.lblStatCap0.AutoSize = false;
            this.lblStatCap0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatCap0.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblStatCap0.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlStat0.Controls.Add(this.lblStatCap0);
            // pnlStat1
            this.pnlStat1.Name = "pnlStat1";
            this.pnlStat1.Location = new System.Drawing.Point(494, 70);
            this.pnlStat1.Size = new System.Drawing.Size(242, 90);
            this.pnlStat1.TabIndex = 17;
            this.pnlStat1.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlStat1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlStat1);
            // lblStatNum1
            this.lblStatNum1.Name = "lblStatNum1";
            this.lblStatNum1.Location = new System.Drawing.Point(14, 10);
            this.lblStatNum1.Size = new System.Drawing.Size(200, 40);
            this.lblStatNum1.TabIndex = 18;
            this.lblStatNum1.Text = "38";
            this.lblStatNum1.AutoSize = false;
            this.lblStatNum1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatNum1.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblStatNum1.ForeColor = System.Drawing.ColorTranslator.FromHtml("#1E40AF");
            this.pnlStat1.Controls.Add(this.lblStatNum1);
            // lblStatCap1
            this.lblStatCap1.Name = "lblStatCap1";
            this.lblStatCap1.Location = new System.Drawing.Point(14, 56);
            this.lblStatCap1.Size = new System.Drawing.Size(200, 20);
            this.lblStatCap1.TabIndex = 19;
            this.lblStatCap1.Text = "CHECKED OUT";
            this.lblStatCap1.AutoSize = false;
            this.lblStatCap1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatCap1.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblStatCap1.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlStat1.Controls.Add(this.lblStatCap1);
            // pnlStat2
            this.pnlStat2.Name = "pnlStat2";
            this.pnlStat2.Location = new System.Drawing.Point(752, 70);
            this.pnlStat2.Size = new System.Drawing.Size(242, 90);
            this.pnlStat2.TabIndex = 20;
            this.pnlStat2.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlStat2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlStat2);
            // lblStatNum2
            this.lblStatNum2.Name = "lblStatNum2";
            this.lblStatNum2.Location = new System.Drawing.Point(14, 10);
            this.lblStatNum2.Size = new System.Drawing.Size(200, 40);
            this.lblStatNum2.TabIndex = 21;
            this.lblStatNum2.Text = "6";
            this.lblStatNum2.AutoSize = false;
            this.lblStatNum2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatNum2.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblStatNum2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#991B1B");
            this.pnlStat2.Controls.Add(this.lblStatNum2);
            // lblStatCap2
            this.lblStatCap2.Name = "lblStatCap2";
            this.lblStatCap2.Location = new System.Drawing.Point(14, 56);
            this.lblStatCap2.Size = new System.Drawing.Size(200, 20);
            this.lblStatCap2.TabIndex = 22;
            this.lblStatCap2.Text = "OVERDUE";
            this.lblStatCap2.AutoSize = false;
            this.lblStatCap2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatCap2.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblStatCap2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlStat2.Controls.Add(this.lblStatCap2);
            // pnlStat3
            this.pnlStat3.Name = "pnlStat3";
            this.pnlStat3.Location = new System.Drawing.Point(1010, 70);
            this.pnlStat3.Size = new System.Drawing.Size(242, 90);
            this.pnlStat3.TabIndex = 23;
            this.pnlStat3.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlStat3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlStat3);
            // lblStatNum3
            this.lblStatNum3.Name = "lblStatNum3";
            this.lblStatNum3.Location = new System.Drawing.Point(14, 10);
            this.lblStatNum3.Size = new System.Drawing.Size(200, 40);
            this.lblStatNum3.TabIndex = 24;
            this.lblStatNum3.Text = "9";
            this.lblStatNum3.AutoSize = false;
            this.lblStatNum3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatNum3.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblStatNum3.ForeColor = System.Drawing.ColorTranslator.FromHtml("#92400E");
            this.pnlStat3.Controls.Add(this.lblStatNum3);
            // lblStatCap3
            this.lblStatCap3.Name = "lblStatCap3";
            this.lblStatCap3.Location = new System.Drawing.Point(14, 56);
            this.lblStatCap3.Size = new System.Drawing.Size(200, 20);
            this.lblStatCap3.TabIndex = 25;
            this.lblStatCap3.Text = "UNDER MAINTENANCE";
            this.lblStatCap3.AutoSize = false;
            this.lblStatCap3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatCap3.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblStatCap3.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlStat3.Controls.Add(this.lblStatCap3);
            // pnlDue
            this.pnlDue.Name = "pnlDue";
            this.pnlDue.Location = new System.Drawing.Point(236, 180);
            this.pnlDue.Size = new System.Drawing.Size(620, 560);
            this.pnlDue.TabIndex = 26;
            this.pnlDue.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlDue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlDue);
            // lblDue
            this.lblDue.Name = "lblDue";
            this.lblDue.Location = new System.Drawing.Point(14, 12);
            this.lblDue.Size = new System.Drawing.Size(300, 18);
            this.lblDue.TabIndex = 27;
            this.lblDue.Text = "DUE SOON AND OVERDUE";
            this.lblDue.AutoSize = false;
            this.lblDue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDue.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblDue.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlDue.Controls.Add(this.lblDue);
            // dgvDue
            this.dgvDue.Name = "dgvDue";
            this.dgvDue.Location = new System.Drawing.Point(14, 40);
            this.dgvDue.Size = new System.Drawing.Size(590, 500);
            this.dgvDue.TabIndex = 28;
            this.dgvDue.AllowUserToAddRows = false;this.dgvDue.ReadOnly = true;this.dgvDue.RowHeadersVisible = false;
            this.dgvDue.BackgroundColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.dgvDue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvDue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDue.EnableHeadersVisualStyles = false;this.dgvDue.RowTemplate.Height = 30;
            this.dgvDue.ColumnHeadersHeight = 34;this.dgvDue.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { BackColor = System.Drawing.ColorTranslator.FromHtml("#E5EAF0"), ForeColor = System.Drawing.ColorTranslator.FromHtml("#334155"), Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold) };
            this.dgvDueCol0 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvDueCol0.HeaderText = "Item";this.dgvDueCol0.Name = "dgvDueCol0";
            this.dgvDueCol1 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvDueCol1.HeaderText = "Borrower";this.dgvDueCol1.Name = "dgvDueCol1";
            this.dgvDueCol2 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvDueCol2.HeaderText = "Due date";this.dgvDueCol2.Name = "dgvDueCol2";
            this.dgvDueCol3 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvDueCol3.HeaderText = "Status";this.dgvDueCol3.Name = "dgvDueCol3";
            this.dgvDue.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.dgvDueCol0, this.dgvDueCol1, this.dgvDueCol2, this.dgvDueCol3 });
            this.pnlDue.Controls.Add(this.dgvDue);
            // pnlAlerts
            this.pnlAlerts.Name = "pnlAlerts";
            this.pnlAlerts.Location = new System.Drawing.Point(872, 180);
            this.pnlAlerts.Size = new System.Drawing.Size(382, 560);
            this.pnlAlerts.TabIndex = 29;
            this.pnlAlerts.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlAlerts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlAlerts);
            // lblAlerts
            this.lblAlerts.Name = "lblAlerts";
            this.lblAlerts.Location = new System.Drawing.Point(14, 12);
            this.lblAlerts.Size = new System.Drawing.Size(300, 18);
            this.lblAlerts.TabIndex = 30;
            this.lblAlerts.Text = "ALERTS";
            this.lblAlerts.AutoSize = false;
            this.lblAlerts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAlerts.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAlerts.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlAlerts.Controls.Add(this.lblAlerts);
            // chipAlert0
            this.chipAlert0.Name = "chipAlert0";
            this.chipAlert0.Location = new System.Drawing.Point(14, 44);
            this.chipAlert0.Size = new System.Drawing.Size(260, 22);
            this.chipAlert0.TabIndex = 31;
            this.chipAlert0.Text = "6 overdue items";
            this.chipAlert0.AutoSize = false;
            this.chipAlert0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chipAlert0.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.chipAlert0.BackColor = System.Drawing.ColorTranslator.FromHtml("#FEE2E2");
            this.chipAlert0.ForeColor = System.Drawing.ColorTranslator.FromHtml("#991B1B");
            this.pnlAlerts.Controls.Add(this.chipAlert0);
            // chipAlert1
            this.chipAlert1.Name = "chipAlert1";
            this.chipAlert1.Location = new System.Drawing.Point(14, 80);
            this.chipAlert1.Size = new System.Drawing.Size(260, 22);
            this.chipAlert1.TabIndex = 32;
            this.chipAlert1.Text = "4 pending reservation requests";
            this.chipAlert1.AutoSize = false;
            this.chipAlert1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chipAlert1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.chipAlert1.BackColor = System.Drawing.ColorTranslator.FromHtml("#DBEAFE");
            this.chipAlert1.ForeColor = System.Drawing.ColorTranslator.FromHtml("#1E40AF");
            this.pnlAlerts.Controls.Add(this.chipAlert1);
            // chipAlert2
            this.chipAlert2.Name = "chipAlert2";
            this.chipAlert2.Location = new System.Drawing.Point(14, 116);
            this.chipAlert2.Size = new System.Drawing.Size(260, 22);
            this.chipAlert2.TabIndex = 33;
            this.chipAlert2.Text = "3 maintenance due this week";
            this.chipAlert2.AutoSize = false;
            this.chipAlert2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chipAlert2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.chipAlert2.BackColor = System.Drawing.ColorTranslator.FromHtml("#FEF3C7");
            this.chipAlert2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#92400E");
            this.pnlAlerts.Controls.Add(this.chipAlert2);
            // chipAlert3
            this.chipAlert3.Name = "chipAlert3";
            this.chipAlert3.Location = new System.Drawing.Point(14, 152);
            this.chipAlert3.Size = new System.Drawing.Size(260, 22);
            this.chipAlert3.TabIndex = 34;
            this.chipAlert3.Text = "2 unresolved damage reports";
            this.chipAlert3.AutoSize = false;
            this.chipAlert3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chipAlert3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.chipAlert3.BackColor = System.Drawing.ColorTranslator.FromHtml("#FEE2E2");
            this.chipAlert3.ForeColor = System.Drawing.ColorTranslator.FromHtml("#991B1B");
            this.pnlAlerts.Controls.Add(this.chipAlert3);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F2F5F8");this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "DashboardForm";this.Text = "EquipTrack - Dashboard";
            this.ResumeLayout(false);this.PerformLayout();
        }
    }
}
