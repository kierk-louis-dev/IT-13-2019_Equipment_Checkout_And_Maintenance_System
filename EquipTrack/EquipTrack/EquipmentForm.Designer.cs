namespace EquipTrack
{
    partial class EquipmentForm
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
        private System.Windows.Forms.Button btnAddEquipment;
        private System.Windows.Forms.Button btnStockAdjust;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.ComboBox cmbLocation;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.DataGridView dgvEquipment;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.Label lblDetailCap;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblDAssettag;
        private System.Windows.Forms.TextBox txtDAssettag;
        private System.Windows.Forms.Label lblDSerialnumber;
        private System.Windows.Forms.TextBox txtDSerialnumber;
        private System.Windows.Forms.Label lblDBrandandmodel;
        private System.Windows.Forms.TextBox txtDBrandandmodel;
        private System.Windows.Forms.Label lblDPurchasedate;
        private System.Windows.Forms.TextBox txtDPurchasedate;
        private System.Windows.Forms.Label lblDWarrantyexpiry;
        private System.Windows.Forms.TextBox txtDWarrantyexpiry;
        private System.Windows.Forms.Label lblDStoragelocation;
        private System.Windows.Forms.TextBox txtDStoragelocation;
        private System.Windows.Forms.Label lblDCondition;
        private System.Windows.Forms.TextBox txtDCondition;
        private System.Windows.Forms.Button btnEditItem;
        private System.Windows.Forms.Button btnItemHistory;
        private System.Windows.Forms.Button btnRetire;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvEquipmentCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvEquipmentCol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvEquipmentCol2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvEquipmentCol3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvEquipmentCol4;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Panel pnlFilters;

        private void InitializeComponent()
        {
            this.pnlFilters = new System.Windows.Forms.Panel();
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
            this.btnAddEquipment = new System.Windows.Forms.Button();
            this.btnStockAdjust = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.cmbLocation = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.dgvEquipment = new System.Windows.Forms.DataGridView();
            this.pnlDetail = new System.Windows.Forms.Panel();
            this.lblDetailCap = new System.Windows.Forms.Label();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblDAssettag = new System.Windows.Forms.Label();
            this.txtDAssettag = new System.Windows.Forms.TextBox();
            this.lblDSerialnumber = new System.Windows.Forms.Label();
            this.txtDSerialnumber = new System.Windows.Forms.TextBox();
            this.lblDBrandandmodel = new System.Windows.Forms.Label();
            this.txtDBrandandmodel = new System.Windows.Forms.TextBox();
            this.lblDPurchasedate = new System.Windows.Forms.Label();
            this.txtDPurchasedate = new System.Windows.Forms.TextBox();
            this.lblDWarrantyexpiry = new System.Windows.Forms.Label();
            this.txtDWarrantyexpiry = new System.Windows.Forms.TextBox();
            this.lblDStoragelocation = new System.Windows.Forms.Label();
            this.txtDStoragelocation = new System.Windows.Forms.TextBox();
            this.lblDCondition = new System.Windows.Forms.Label();
            this.txtDCondition = new System.Windows.Forms.TextBox();
            this.btnEditItem = new System.Windows.Forms.Button();
            this.btnItemHistory = new System.Windows.Forms.Button();
            this.btnRetire = new System.Windows.Forms.Button();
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
            this.btnNavEquipment.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnNavEquipment.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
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
            this.lblTitle.Text = "Equipment Catalog";
            this.lblTitle.AutoSize = false;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.Controls.Add(this.lblTitle);
            // btnAddEquipment
            this.btnAddEquipment.Name = "btnAddEquipment";
            this.btnAddEquipment.Location = new System.Drawing.Point(1114, 18);
            this.btnAddEquipment.Size = new System.Drawing.Size(140, 34);
            this.btnAddEquipment.TabIndex = 12;
            this.btnAddEquipment.Text = "Add equipment";
            this.btnAddEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddEquipment.UseVisualStyleBackColor = false;
            this.btnAddEquipment.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");this.btnAddEquipment.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnAddEquipment.FlatAppearance.BorderSize = 0;
            this.btnAddEquipment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.btnAddEquipment);
            // btnStockAdjust
            this.btnStockAdjust.Name = "btnStockAdjust";
            this.btnStockAdjust.Location = new System.Drawing.Point(964, 18);
            this.btnStockAdjust.Size = new System.Drawing.Size(140, 34);
            this.btnStockAdjust.TabIndex = 13;
            this.btnStockAdjust.Text = "Stock adjustment";
            this.btnStockAdjust.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockAdjust.UseVisualStyleBackColor = false;
            this.btnStockAdjust.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnStockAdjust.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");this.btnStockAdjust.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnStockAdjust.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.btnStockAdjust);
            // lblSearch
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Location = new System.Drawing.Point(16, 12);
            this.lblSearch.Size = new System.Drawing.Size(354, 16);
            this.lblSearch.TabIndex = 14;
            this.lblSearch.Text = "SEARCH";
            this.lblSearch.AutoSize = false;
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.BackColor = System.Drawing.Color.White;
            this.pnlFilters.Location = new System.Drawing.Point(236, 76);
            this.pnlFilters.Size = new System.Drawing.Size(1018, 66);
            this.Controls.Add(this.pnlFilters);
            this.pnlFilters.Controls.Add(this.lblSearch);
            // txtSearch
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Location = new System.Drawing.Point(16, 32);
            this.txtSearch.Size = new System.Drawing.Size(354, 27);
            this.txtSearch.TabIndex = 15;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilters.Controls.Add(this.txtSearch);
            // lblCategory
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Location = new System.Drawing.Point(390, 12);
            this.lblCategory.Size = new System.Drawing.Size(184, 16);
            this.lblCategory.TabIndex = 16;
            this.lblCategory.Text = "CATEGORY";
            this.lblCategory.AutoSize = false;
            this.lblCategory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlFilters.Controls.Add(this.lblCategory);
            // cmbCategory
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Location = new System.Drawing.Point(390, 32);
            this.cmbCategory.Size = new System.Drawing.Size(184, 27);
            this.cmbCategory.TabIndex = 17;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Items.AddRange(new object[] { "All categories", "Laptops", "Projectors", "Cameras", "Audio", "Accessories" });
            this.cmbCategory.SelectedIndex = 0;
            this.pnlFilters.Controls.Add(this.cmbCategory);
            // lblLocation
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Location = new System.Drawing.Point(594, 12);
            this.lblLocation.Size = new System.Drawing.Size(184, 16);
            this.lblLocation.TabIndex = 18;
            this.lblLocation.Text = "LOCATION";
            this.lblLocation.AutoSize = false;
            this.lblLocation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLocation.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlFilters.Controls.Add(this.lblLocation);
            // cmbLocation
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Location = new System.Drawing.Point(594, 32);
            this.cmbLocation.Size = new System.Drawing.Size(184, 27);
            this.cmbLocation.TabIndex = 19;
            this.cmbLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocation.Items.AddRange(new object[] { "All locations", "Room 201 Cabinet", "AV Storage", "Media Room" });
            this.cmbLocation.SelectedIndex = 0;
            this.pnlFilters.Controls.Add(this.cmbLocation);
            // lblStatus
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Location = new System.Drawing.Point(798, 12);
            this.lblStatus.Size = new System.Drawing.Size(204, 16);
            this.lblStatus.TabIndex = 20;
            this.lblStatus.Text = "STATUS";
            this.lblStatus.AutoSize = false;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlFilters.Controls.Add(this.lblStatus);
            // cmbStatus
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Location = new System.Drawing.Point(798, 32);
            this.cmbStatus.Size = new System.Drawing.Size(204, 27);
            this.cmbStatus.TabIndex = 21;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] { "All statuses", "Available", "Reserved", "Checked Out", "Under Maintenance", "Lost", "Retired" });
            this.cmbStatus.SelectedIndex = 0;
            this.pnlFilters.Controls.Add(this.cmbStatus);
            // dgvEquipment
            this.dgvEquipment.Name = "dgvEquipment";
            this.dgvEquipment.Location = new System.Drawing.Point(236, 158);
            this.dgvEquipment.Size = new System.Drawing.Size(690, 582);
            this.dgvEquipment.TabIndex = 22;
            this.dgvEquipment.AllowUserToAddRows = false;this.dgvEquipment.ReadOnly = true;this.dgvEquipment.RowHeadersVisible = false;
            this.dgvEquipment.BackgroundColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.dgvEquipment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvEquipment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEquipment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEquipment.GridColor = System.Drawing.ColorTranslator.FromHtml("#DDE1EB");
            this.dgvEquipment.DefaultCellStyle.SelectionBackColor = System.Drawing.ColorTranslator.FromHtml("#EFEBFA");
            this.dgvEquipment.DefaultCellStyle.SelectionForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.dgvEquipment.EnableHeadersVisualStyles = false;this.dgvEquipment.RowTemplate.Height = 30;
            this.dgvEquipment.ColumnHeadersHeight = 34;this.dgvEquipment.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { BackColor = System.Drawing.ColorTranslator.FromHtml("#EFEBFA"), ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536"), Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold) };
            this.dgvEquipmentCol0 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvEquipmentCol0.HeaderText = "Asset tag";this.dgvEquipmentCol0.Name = "dgvEquipmentCol0";
            this.dgvEquipmentCol1 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvEquipmentCol1.HeaderText = "Name";this.dgvEquipmentCol1.Name = "dgvEquipmentCol1";
            this.dgvEquipmentCol2 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvEquipmentCol2.HeaderText = "Category";this.dgvEquipmentCol2.Name = "dgvEquipmentCol2";
            this.dgvEquipmentCol3 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvEquipmentCol3.HeaderText = "Location";this.dgvEquipmentCol3.Name = "dgvEquipmentCol3";
            this.dgvEquipmentCol4 = new System.Windows.Forms.DataGridViewTextBoxColumn();this.dgvEquipmentCol4.HeaderText = "Status";this.dgvEquipmentCol4.Name = "dgvEquipmentCol4";
            this.dgvEquipment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.dgvEquipmentCol0, this.dgvEquipmentCol1, this.dgvEquipmentCol2, this.dgvEquipmentCol3, this.dgvEquipmentCol4 });
            this.Controls.Add(this.dgvEquipment);
            // pnlDetail
            this.pnlDetail.Name = "pnlDetail";
            this.pnlDetail.Location = new System.Drawing.Point(942, 158);
            this.pnlDetail.Size = new System.Drawing.Size(312, 582);
            this.pnlDetail.TabIndex = 23;
            this.pnlDetail.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.pnlDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlDetail);
            // lblDetailCap
            this.lblDetailCap.Name = "lblDetailCap";
            this.lblDetailCap.Location = new System.Drawing.Point(14, 12);
            this.lblDetailCap.Size = new System.Drawing.Size(200, 18);
            this.lblDetailCap.TabIndex = 24;
            this.lblDetailCap.Text = "SELECTED ITEM";
            this.lblDetailCap.AutoSize = false;
            this.lblDetailCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDetailCap.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblDetailCap.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlDetail.Controls.Add(this.lblDetailCap);
            // lblItemName
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Location = new System.Drawing.Point(14, 36);
            this.lblItemName.Size = new System.Drawing.Size(280, 30);
            this.lblItemName.TabIndex = 25;
            this.lblItemName.Text = "Item name";
            this.lblItemName.AutoSize = false;
            this.lblItemName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblItemName.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblItemName.ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.pnlDetail.Controls.Add(this.lblItemName);
            // lblDAssettag
            this.lblDAssettag.Name = "lblDAssettag";
            this.lblDAssettag.Location = new System.Drawing.Point(14, 76);
            this.lblDAssettag.Size = new System.Drawing.Size(282, 16);
            this.lblDAssettag.TabIndex = 26;
            this.lblDAssettag.Text = "ASSET TAG";
            this.lblDAssettag.AutoSize = false;
            this.lblDAssettag.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDAssettag.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDAssettag.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlDetail.Controls.Add(this.lblDAssettag);
            // txtDAssettag
            this.txtDAssettag.Name = "txtDAssettag";
            this.txtDAssettag.Location = new System.Drawing.Point(14, 94);
            this.txtDAssettag.Size = new System.Drawing.Size(282, 27);
            this.txtDAssettag.TabIndex = 27;
            this.txtDAssettag.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetail.Controls.Add(this.txtDAssettag);
            // lblDSerialnumber
            this.lblDSerialnumber.Name = "lblDSerialnumber";
            this.lblDSerialnumber.Location = new System.Drawing.Point(14, 130);
            this.lblDSerialnumber.Size = new System.Drawing.Size(282, 16);
            this.lblDSerialnumber.TabIndex = 28;
            this.lblDSerialnumber.Text = "SERIAL NUMBER";
            this.lblDSerialnumber.AutoSize = false;
            this.lblDSerialnumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDSerialnumber.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDSerialnumber.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlDetail.Controls.Add(this.lblDSerialnumber);
            // txtDSerialnumber
            this.txtDSerialnumber.Name = "txtDSerialnumber";
            this.txtDSerialnumber.Location = new System.Drawing.Point(14, 148);
            this.txtDSerialnumber.Size = new System.Drawing.Size(282, 27);
            this.txtDSerialnumber.TabIndex = 29;
            this.txtDSerialnumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetail.Controls.Add(this.txtDSerialnumber);
            // lblDBrandandmodel
            this.lblDBrandandmodel.Name = "lblDBrandandmodel";
            this.lblDBrandandmodel.Location = new System.Drawing.Point(14, 184);
            this.lblDBrandandmodel.Size = new System.Drawing.Size(282, 16);
            this.lblDBrandandmodel.TabIndex = 30;
            this.lblDBrandandmodel.Text = "BRAND AND MODEL";
            this.lblDBrandandmodel.AutoSize = false;
            this.lblDBrandandmodel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDBrandandmodel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDBrandandmodel.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlDetail.Controls.Add(this.lblDBrandandmodel);
            // txtDBrandandmodel
            this.txtDBrandandmodel.Name = "txtDBrandandmodel";
            this.txtDBrandandmodel.Location = new System.Drawing.Point(14, 202);
            this.txtDBrandandmodel.Size = new System.Drawing.Size(282, 27);
            this.txtDBrandandmodel.TabIndex = 31;
            this.txtDBrandandmodel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetail.Controls.Add(this.txtDBrandandmodel);
            // lblDPurchasedate
            this.lblDPurchasedate.Name = "lblDPurchasedate";
            this.lblDPurchasedate.Location = new System.Drawing.Point(14, 238);
            this.lblDPurchasedate.Size = new System.Drawing.Size(282, 16);
            this.lblDPurchasedate.TabIndex = 32;
            this.lblDPurchasedate.Text = "PURCHASE DATE";
            this.lblDPurchasedate.AutoSize = false;
            this.lblDPurchasedate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDPurchasedate.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDPurchasedate.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlDetail.Controls.Add(this.lblDPurchasedate);
            // txtDPurchasedate
            this.txtDPurchasedate.Name = "txtDPurchasedate";
            this.txtDPurchasedate.Location = new System.Drawing.Point(14, 256);
            this.txtDPurchasedate.Size = new System.Drawing.Size(282, 27);
            this.txtDPurchasedate.TabIndex = 33;
            this.txtDPurchasedate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetail.Controls.Add(this.txtDPurchasedate);
            // lblDWarrantyexpiry
            this.lblDWarrantyexpiry.Name = "lblDWarrantyexpiry";
            this.lblDWarrantyexpiry.Location = new System.Drawing.Point(14, 292);
            this.lblDWarrantyexpiry.Size = new System.Drawing.Size(282, 16);
            this.lblDWarrantyexpiry.TabIndex = 34;
            this.lblDWarrantyexpiry.Text = "WARRANTY EXPIRY";
            this.lblDWarrantyexpiry.AutoSize = false;
            this.lblDWarrantyexpiry.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDWarrantyexpiry.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDWarrantyexpiry.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlDetail.Controls.Add(this.lblDWarrantyexpiry);
            // txtDWarrantyexpiry
            this.txtDWarrantyexpiry.Name = "txtDWarrantyexpiry";
            this.txtDWarrantyexpiry.Location = new System.Drawing.Point(14, 310);
            this.txtDWarrantyexpiry.Size = new System.Drawing.Size(282, 27);
            this.txtDWarrantyexpiry.TabIndex = 35;
            this.txtDWarrantyexpiry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetail.Controls.Add(this.txtDWarrantyexpiry);
            // lblDStoragelocation
            this.lblDStoragelocation.Name = "lblDStoragelocation";
            this.lblDStoragelocation.Location = new System.Drawing.Point(14, 346);
            this.lblDStoragelocation.Size = new System.Drawing.Size(282, 16);
            this.lblDStoragelocation.TabIndex = 36;
            this.lblDStoragelocation.Text = "STORAGE LOCATION";
            this.lblDStoragelocation.AutoSize = false;
            this.lblDStoragelocation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDStoragelocation.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDStoragelocation.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlDetail.Controls.Add(this.lblDStoragelocation);
            // txtDStoragelocation
            this.txtDStoragelocation.Name = "txtDStoragelocation";
            this.txtDStoragelocation.Location = new System.Drawing.Point(14, 364);
            this.txtDStoragelocation.Size = new System.Drawing.Size(282, 27);
            this.txtDStoragelocation.TabIndex = 37;
            this.txtDStoragelocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetail.Controls.Add(this.txtDStoragelocation);
            // lblDCondition
            this.lblDCondition.Name = "lblDCondition";
            this.lblDCondition.Location = new System.Drawing.Point(14, 400);
            this.lblDCondition.Size = new System.Drawing.Size(282, 16);
            this.lblDCondition.TabIndex = 38;
            this.lblDCondition.Text = "CONDITION";
            this.lblDCondition.AutoSize = false;
            this.lblDCondition.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDCondition.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDCondition.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlDetail.Controls.Add(this.lblDCondition);
            // txtDCondition
            this.txtDCondition.Name = "txtDCondition";
            this.txtDCondition.Location = new System.Drawing.Point(14, 418);
            this.txtDCondition.Size = new System.Drawing.Size(282, 27);
            this.txtDCondition.TabIndex = 39;
            this.txtDCondition.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetail.Controls.Add(this.txtDCondition);
            // btnEditItem
            this.btnEditItem.Name = "btnEditItem";
            this.btnEditItem.Location = new System.Drawing.Point(14, 478);
            this.btnEditItem.Size = new System.Drawing.Size(134, 34);
            this.btnEditItem.TabIndex = 40;
            this.btnEditItem.Text = "Edit";
            this.btnEditItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditItem.UseVisualStyleBackColor = false;
            this.btnEditItem.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnEditItem.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");this.btnEditItem.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnEditItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlDetail.Controls.Add(this.btnEditItem);
            // btnItemHistory
            this.btnItemHistory.Name = "btnItemHistory";
            this.btnItemHistory.Location = new System.Drawing.Point(162, 478);
            this.btnItemHistory.Size = new System.Drawing.Size(134, 34);
            this.btnItemHistory.TabIndex = 41;
            this.btnItemHistory.Text = "History";
            this.btnItemHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnItemHistory.UseVisualStyleBackColor = false;
            this.btnItemHistory.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnItemHistory.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");this.btnItemHistory.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnItemHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlDetail.Controls.Add(this.btnItemHistory);
            // btnRetire
            this.btnRetire.Name = "btnRetire";
            this.btnRetire.Location = new System.Drawing.Point(14, 522);
            this.btnRetire.Size = new System.Drawing.Size(282, 34);
            this.btnRetire.TabIndex = 42;
            this.btnRetire.Text = "Retire item";
            this.btnRetire.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetire.UseVisualStyleBackColor = false;
            this.btnRetire.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");this.btnRetire.ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");this.btnRetire.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#DDE1EB");
            this.btnRetire.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlDetail.Controls.Add(this.btnRetire);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F6FA");this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "EquipmentForm";this.Text = "EquipTrack - Equipment Catalog";
            this.ResumeLayout(false);this.PerformLayout();
        }
    }
}
