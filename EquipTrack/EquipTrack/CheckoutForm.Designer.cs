using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace EquipTrack
{
    partial class CheckoutForm
    {
        private Label lblTitle;
        private Label lblBorrowerId;
        private TextBox txtBorrowerId;
        private Button btnFind;
        private Label lblBName;
        private Label lblAssetTag;
        private TextBox txtAssetTag;
        private Button btnAddItem;
        private Label lblCheckoutDate;
        private DateTimePicker dtpCheckoutDate;
        private Label lblDueDate;
        private DateTimePicker dtpDueDate;
        private Button btnConfirm;
        private Button btnCancel;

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
        private Panel pnlBorrower;

        private Panel pnlEquipment;

        private Panel pnlCheckoutDetails;
        private Label lblReservation;
        private ComboBox cmbReservation;
        private Button btnRemoveItem;
        private Label lblItemHint;
        private Button btnPrintSlip;
        private Panel pnlItems;
        private Label lblItems;
        private DataGridView dgvItems;
        private DataGridViewTextBoxColumn colAssetTag;
        private DataGridViewTextBoxColumn colItem;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewComboBoxColumn colCondition;
        private DataGridViewTextBoxColumn colAccessories;

        private void InitializeComponent()
        {
            this.pnlCheckoutDetails = new Panel();
            this.pnlEquipment = new Panel();
            this.pnlBorrower = new Panel();
            this.lblTitle = new Label();
            this.lblBorrowerId = new Label();
            this.txtBorrowerId = new TextBox();
            this.btnFind = new Button();
            this.lblBName = new Label();
            this.lblAssetTag = new Label();
            this.txtAssetTag = new TextBox();
            this.btnAddItem = new Button();
            this.lblCheckoutDate = new Label();
            this.dtpCheckoutDate = new DateTimePicker();
            this.lblDueDate = new Label();
            this.dtpDueDate = new DateTimePicker();
            this.lblReservation = new Label();
            this.cmbReservation = new ComboBox();
            this.btnRemoveItem = new Button();
            this.lblItemHint = new Label();
            this.btnPrintSlip = new Button();
            this.pnlItems = new Panel();
            this.lblItems = new Label();
            this.dgvItems = new DataGridView();
            this.colAssetTag = new DataGridViewTextBoxColumn();
            this.colItem = new DataGridViewTextBoxColumn();
            this.colQuantity = new DataGridViewTextBoxColumn();
            this.colCondition = new DataGridViewComboBoxColumn();
            this.colAccessories = new DataGridViewTextBoxColumn();
            this.btnConfirm = new Button();
            this.btnCancel = new Button();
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
            this.lblTitle.Text = "Process Equipment Checkout";
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;

            this.lblBorrowerId.Location = new Point(20, 18);
            this.lblBorrowerId.AutoSize = true;
            this.lblBorrowerId.Text = "Borrower ID";
            this.lblBorrowerId.Name = "lblBorrowerId";
            this.lblBorrowerId.TabIndex = 1;

            this.txtBorrowerId.Location = new Point(20, 42);
            this.txtBorrowerId.Size = new Size(184, 23);
            this.txtBorrowerId.Name = "txtBorrowerId";
            this.txtBorrowerId.TabIndex = 2;

            this.btnFind.Location = new Point(220, 38);
            this.btnFind.Size = new Size(110, 30);
            this.btnFind.Text = "Find borrower";
            this.btnFind.BackColor = Color.White;
            this.btnFind.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnFind.FlatStyle = FlatStyle.Flat;
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.btnFind.Name = "btnFind";
            this.btnFind.TabIndex = 3;

            this.lblBName.Location = new Point(20, 80);
            this.lblBName.AutoSize = true;
            this.lblBName.Name = "lblBName";
            this.lblBName.TabIndex = 4;

            this.lblAssetTag.Location = new Point(20, 18);
            this.lblAssetTag.AutoSize = true;
            this.lblAssetTag.Text = "Asset tag";
            this.lblAssetTag.Name = "lblAssetTag";
            this.lblAssetTag.TabIndex = 5;

            this.txtAssetTag.Location = new Point(20, 42);
            this.txtAssetTag.Size = new Size(184, 23);
            this.txtAssetTag.Name = "txtAssetTag";
            this.txtAssetTag.TabIndex = 6;

            this.btnAddItem.Location = new Point(220, 38);
            this.btnAddItem.Size = new Size(110, 30);
            this.btnAddItem.Text = "Add equipment";
            this.btnAddItem.BackColor = Color.White;
            this.btnAddItem.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnAddItem.FlatStyle = FlatStyle.Flat;
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.TabIndex = 7;

            this.lblCheckoutDate.Location = new Point(20, 18);
            this.lblCheckoutDate.AutoSize = true;
            this.lblCheckoutDate.Text = "Checkout date";
            this.lblCheckoutDate.Name = "lblCheckoutDate";
            this.lblCheckoutDate.TabIndex = 8;

            this.dtpCheckoutDate.Location = new Point(20, 42);
            this.dtpCheckoutDate.CustomFormat = "MMM d, yyyy";
            this.dtpCheckoutDate.Format = DateTimePickerFormat.Custom;
            this.dtpCheckoutDate.Size = new Size(204, 23);
            this.dtpCheckoutDate.Name = "dtpCheckoutDate";
            this.dtpCheckoutDate.TabIndex = 9;

            this.lblDueDate.Location = new Point(248, 18);
            this.lblDueDate.AutoSize = true;
            this.lblDueDate.Text = "Due date";
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.TabIndex = 10;

            this.dtpDueDate.Location = new Point(248, 42);
            this.dtpDueDate.CustomFormat = "MMM d, yyyy";
            this.dtpDueDate.Format = DateTimePickerFormat.Custom;
            this.dtpDueDate.Size = new Size(204, 23);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.TabIndex = 11;

            this.btnConfirm.Location = new Point(1114, 328);
            this.btnConfirm.Size = new Size(140, 30);
            this.btnConfirm.Text = "Confirm checkout";
            this.btnConfirm.BackColor = Color.FromArgb(91, 67, 181);
            this.btnConfirm.ForeColor = Color.White;
            this.btnConfirm.FlatStyle = FlatStyle.Flat;
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.TabIndex = 14;

            this.btnCancel.Location = new Point(1018, 328);
            this.btnCancel.Size = new Size(80, 30);
            this.btnCancel.Text = "Clear";
            this.btnCancel.BackColor = Color.White;
            this.btnCancel.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 15;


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
            this.btnNavCheckout.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnNavCheckout.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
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
            this.Text = "Checkout - EquipTrack";
            this.Name = "CheckoutForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Controls.Add(this.lblTitle);
            this.pnlBorrower.Name = "pnlBorrower";
            this.pnlBorrower.BackColor = Color.White;
            this.pnlBorrower.Location = new Point(236, 80);
            this.pnlBorrower.Size = new Size(501, 116);
            this.Controls.Add(this.pnlBorrower);
            this.pnlBorrower.Controls.Add(this.lblBorrowerId);
            this.pnlBorrower.Controls.Add(this.txtBorrowerId);
            this.pnlBorrower.Controls.Add(this.btnFind);
            this.pnlBorrower.Controls.Add(this.lblBName);
            this.pnlEquipment.Name = "pnlEquipment";
            this.pnlEquipment.BackColor = Color.White;
            this.pnlEquipment.Location = new Point(753, 80);
            this.pnlEquipment.Size = new Size(501, 116);
            this.Controls.Add(this.pnlEquipment);
            this.pnlEquipment.Controls.Add(this.lblAssetTag);
            this.pnlEquipment.Controls.Add(this.txtAssetTag);
            this.pnlEquipment.Controls.Add(this.btnAddItem);
            this.pnlCheckoutDetails.Name = "pnlCheckoutDetails";
            this.pnlCheckoutDetails.BackColor = Color.White;
            this.pnlCheckoutDetails.Location = new Point(236, 212);
            this.pnlCheckoutDetails.Size = new Size(1018, 100);
            this.Controls.Add(this.pnlCheckoutDetails);
            this.pnlCheckoutDetails.Controls.Add(this.lblCheckoutDate);
            this.pnlCheckoutDetails.Controls.Add(this.dtpCheckoutDate);
            this.pnlCheckoutDetails.Controls.Add(this.lblDueDate);
            this.pnlCheckoutDetails.Controls.Add(this.dtpDueDate);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnCancel);

            this.lblReservation.Location = new Point(476, 18);
            this.lblReservation.AutoSize = true;
            this.lblReservation.Text = "Approved reservation (or walk-in)";
            this.lblReservation.Name = "lblReservation";
            this.pnlCheckoutDetails.Controls.Add(this.lblReservation);

            this.cmbReservation.Location = new Point(476, 42);
            this.cmbReservation.Size = new Size(522, 23);
            this.cmbReservation.Name = "cmbReservation";
            this.cmbReservation.DropDownStyle = ComboBoxStyle.DropDownList;
            this.pnlCheckoutDetails.Controls.Add(this.cmbReservation);

            this.btnRemoveItem.Location = new Point(340, 38);
            this.btnRemoveItem.Size = new Size(130, 30);
            this.btnRemoveItem.Text = "Remove selected";
            this.btnRemoveItem.BackColor = Color.White;
            this.btnRemoveItem.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnRemoveItem.FlatStyle = FlatStyle.Flat;
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Cursor = Cursors.Hand;
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.pnlEquipment.Controls.Add(this.btnRemoveItem);

            this.lblItemHint.Location = new Point(20, 80);
            this.lblItemHint.AutoSize = true;
            this.lblItemHint.Text = "Add each item by asset tag.";
            this.lblItemHint.Name = "lblItemHint";
            this.pnlEquipment.Controls.Add(this.lblItemHint);

            this.btnPrintSlip.Location = new Point(236, 328);
            this.btnPrintSlip.Size = new Size(140, 30);
            this.btnPrintSlip.Text = "Print last slip";
            this.btnPrintSlip.BackColor = Color.White;
            this.btnPrintSlip.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnPrintSlip.FlatStyle = FlatStyle.Flat;
            this.btnPrintSlip.UseVisualStyleBackColor = false;
            this.btnPrintSlip.Cursor = Cursors.Hand;
            this.btnPrintSlip.Name = "btnPrintSlip";
            this.btnPrintSlip.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.Controls.Add(this.btnPrintSlip);

            this.pnlItems.Name = "pnlItems";
            this.pnlItems.BackColor = Color.White;
            this.pnlItems.Location = new Point(236, 372);
            this.pnlItems.Size = new Size(1018, 380);
            this.Controls.Add(this.pnlItems);

            this.lblItems.Location = new Point(20, 14);
            this.lblItems.AutoSize = true;
            this.lblItems.Text = "Items on this checkout";
            this.lblItems.Name = "lblItems";
            this.pnlItems.Controls.Add(this.lblItems);
            this.colAssetTag.Name = "colAssetTag";
            this.colAssetTag.HeaderText = "Asset tag";
            this.colAssetTag.FillWeight = 14F;
            this.colAssetTag.ReadOnly = true;
            this.colAssetTag.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colItem.Name = "colItem";
            this.colItem.HeaderText = "Item";
            this.colItem.FillWeight = 24F;
            this.colItem.ReadOnly = true;
            this.colItem.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.HeaderText = "Qty";
            this.colQuantity.FillWeight = 8F;
            this.colQuantity.ReadOnly = false;
            this.colQuantity.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colCondition.Name = "colCondition";
            this.colCondition.HeaderText = "Condition";
            this.colCondition.FillWeight = 14F;
            this.colCondition.ReadOnly = false;
            this.colCondition.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colAccessories.Name = "colAccessories";
            this.colAccessories.HeaderText = "Accessories issued (separate with ;)";
            this.colAccessories.FillWeight = 40F;
            this.colAccessories.ReadOnly = false;
            this.colAccessories.SortMode = DataGridViewColumnSortMode.NotSortable;

            this.dgvItems.Location = new Point(20, 40);
            this.dgvItems.Size = new Size(978, 320);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.MultiSelect = false;
            this.dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.EditMode = DataGridViewEditMode.EditOnEnter;
            this.dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = Color.White;
            this.dgvItems.GridColor = Color.FromArgb(221, 225, 235);
            this.dgvItems.EnableHeadersVisualStyles = false;
            this.dgvItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 235, 250);
            this.dgvItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvItems.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 235, 250);
            this.dgvItems.DefaultCellStyle.SelectionForeColor = Color.FromArgb(32, 37, 54);
            this.dgvItems.Columns.AddRange(new DataGridViewColumn[] { this.colAssetTag, this.colItem, this.colQuantity, this.colCondition, this.colAccessories });
            this.pnlItems.Controls.Add(this.dgvItems);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
