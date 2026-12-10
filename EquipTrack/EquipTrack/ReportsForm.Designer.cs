namespace EquipTrack
{
    partial class ReportsForm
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
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.Label lblReport;
        private System.Windows.Forms.ComboBox cmbReport;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DataGridView dgvReport;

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
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.lblReport = new System.Windows.Forms.Label();
            this.cmbReport = new System.Windows.Forms.ComboBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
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
            this.btnNavReports.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnNavReports.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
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
            this.lblTitle.Size = new System.Drawing.Size(600, 34);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Reports";
            this.lblTitle.AutoSize = false;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.Controls.Add(this.lblTitle);
            // btnPrint
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Location = new System.Drawing.Point(964, 18);
            this.btnPrint.Size = new System.Drawing.Size(140, 34);
            this.btnPrint.TabIndex = 1;
            this.btnPrint.Text = "Print report";
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnPrint.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Controls.Add(this.btnPrint);
            // btnExport
            this.btnExport.Name = "btnExport";
            this.btnExport.Location = new System.Drawing.Point(1114, 18);
            this.btnExport.Size = new System.Drawing.Size(140, 34);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "Export CSV";
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnExport.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Controls.Add(this.btnExport);
            // pnlFilters
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.BackColor = System.Drawing.Color.White;
            this.pnlFilters.Location = new System.Drawing.Point(236, 76);
            this.pnlFilters.Size = new System.Drawing.Size(1018, 66);
            this.pnlFilters.TabIndex = 3;
            this.Controls.Add(this.pnlFilters);
            // lblReport
            this.lblReport.Name = "lblReport";
            this.lblReport.Location = new System.Drawing.Point(16, 12);
            this.lblReport.Size = new System.Drawing.Size(354, 16);
            this.lblReport.Text = "REPORT";
            this.lblReport.AutoSize = false;
            this.lblReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblReport.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblReport.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlFilters.Controls.Add(this.lblReport);
            // cmbReport
            this.cmbReport.Name = "cmbReport";
            this.cmbReport.Location = new System.Drawing.Point(16, 32);
            this.cmbReport.Size = new System.Drawing.Size(354, 27);
            this.cmbReport.TabIndex = 0;
            this.cmbReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.pnlFilters.Controls.Add(this.cmbReport);
            // lblSummary
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Location = new System.Drawing.Point(390, 12);
            this.lblSummary.Size = new System.Drawing.Size(612, 47);
            this.lblSummary.AutoSize = false;
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSummary.ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.pnlFilters.Controls.Add(this.lblSummary);
            // dgvReport
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.Location = new System.Drawing.Point(236, 158);
            this.dgvReport.Size = new System.Drawing.Size(1018, 582);
            this.dgvReport.TabIndex = 4;
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AllowUserToResizeRows = false;
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.BackgroundColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.GridColor = System.Drawing.ColorTranslator.FromHtml("#DDE1EB");
            this.dgvReport.DefaultCellStyle.SelectionBackColor = System.Drawing.ColorTranslator.FromHtml("#EFEBFA");
            this.dgvReport.DefaultCellStyle.SelectionForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.dgvReport.EnableHeadersVisualStyles = false;
            this.dgvReport.RowTemplate.Height = 30;
            this.dgvReport.ColumnHeadersHeight = 34;
            this.dgvReport.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { BackColor = System.Drawing.ColorTranslator.FromHtml("#EFEBFA"), ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536"), Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold) };
            this.Controls.Add(this.dgvReport);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F6FA");
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "ReportsForm";
            this.Text = "EquipTrack - Reports";
            this.ResumeLayout(false);
        }
    }
}
