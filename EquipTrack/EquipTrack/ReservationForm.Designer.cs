using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace EquipTrack
{
    partial class ReservationForm
    {
        private Label lblTitle;
        private Label lblBorrower;
        private ComboBox cmbBorrower;
        private Label lblEquipment;
        private ComboBox cmbEquipment;
        private Label lblPickup;
        private DateTimePicker dtpPickup;
        private Label lblReturn;
        private DateTimePicker dtpReturn;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnSubmit;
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
        private Panel pnlRequest;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblLocation;
        private ComboBox cmbLocation;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private CheckBox chkShowBooked;
        private Button btnApprove;
        private Button btnDecline;
        private Button btnCancelReservation;
        private Button btnWaitlist;
        private Button btnPromote;

        private void InitializeComponent()
        {
            this.pnlRequest = new Panel();
            this.lblCategory = new Label();
            this.cmbCategory = new ComboBox();
            this.lblLocation = new Label();
            this.cmbLocation = new ComboBox();
            this.lblQuantity = new Label();
            this.numQuantity = new NumericUpDown();
            this.chkShowBooked = new CheckBox();
            this.btnApprove = new Button();
            this.btnDecline = new Button();
            this.btnCancelReservation = new Button();
            this.btnWaitlist = new Button();
            this.btnPromote = new Button();
            this.lblTitle = new Label();
            this.lblBorrower = new Label();
            this.cmbBorrower = new ComboBox();
            this.lblEquipment = new Label();
            this.cmbEquipment = new ComboBox();
            this.lblPickup = new Label();
            this.dtpPickup = new DateTimePicker();
            this.lblReturn = new Label();
            this.dtpReturn = new DateTimePicker();
            this.lblNotes = new Label();
            this.txtNotes = new TextBox();
            this.btnSubmit = new Button();
            this.grid = new DataGridView();
            var headerStyle = new DataGridViewCellStyle();
            var cellStyle = new DataGridViewCellStyle();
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

            headerStyle.BackColor = Color.FromArgb(239, 235, 250);
            headerStyle.ForeColor = Color.FromArgb(32, 37, 54);
            headerStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cellStyle.SelectionBackColor = Color.FromArgb(239, 235, 250);
            cellStyle.SelectionForeColor = Color.FromArgb(32, 37, 54);

            this.lblTitle.Location = new Point(236, 24);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Text = "Reservation Requests";
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(32, 37, 54);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;

            this.lblBorrower.Location = new Point(20, 16);
            this.lblBorrower.AutoSize = true;
            this.lblBorrower.Text = "Borrower";
            this.lblBorrower.Name = "lblBorrower";
            this.lblBorrower.TabIndex = 1;

            this.cmbBorrower.Location = new Point(20, 38);
            this.cmbBorrower.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBorrower.Size = new Size(296, 23);
            this.cmbBorrower.Name = "cmbBorrower";
            this.cmbBorrower.TabIndex = 2;

            this.lblEquipment.Location = new Point(340, 82);
            this.lblEquipment.AutoSize = true;
            this.lblEquipment.Text = "Available equipment (free units)";
            this.lblEquipment.Name = "lblEquipment";
            this.lblEquipment.TabIndex = 3;

            this.cmbEquipment.Location = new Point(340, 104);
            this.cmbEquipment.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEquipment.Size = new Size(416, 23);
            this.cmbEquipment.Name = "cmbEquipment";
            this.cmbEquipment.TabIndex = 4;

            this.lblPickup.Location = new Point(20, 82);
            this.lblPickup.AutoSize = true;
            this.lblPickup.Text = "Pickup date";
            this.lblPickup.Name = "lblPickup";
            this.lblPickup.TabIndex = 5;

            this.dtpPickup.Location = new Point(20, 104);
            this.dtpPickup.CustomFormat = "MMM d, yyyy";
            this.dtpPickup.Format = DateTimePickerFormat.Custom;
            this.dtpPickup.Size = new Size(128, 23);
            this.dtpPickup.Name = "dtpPickup";
            this.dtpPickup.TabIndex = 6;

            this.lblReturn.Location = new Point(168, 82);
            this.lblReturn.AutoSize = true;
            this.lblReturn.Text = "Return date";
            this.lblReturn.Name = "lblReturn";
            this.lblReturn.TabIndex = 7;

            this.dtpReturn.Location = new Point(168, 104);
            this.dtpReturn.CustomFormat = "MMM d, yyyy";
            this.dtpReturn.Format = DateTimePickerFormat.Custom;
            this.dtpReturn.Size = new Size(148, 23);
            this.dtpReturn.Name = "dtpReturn";
            this.dtpReturn.TabIndex = 8;

            this.lblNotes.Location = new Point(772, 82);
            this.lblNotes.AutoSize = true;
            this.lblNotes.Text = "Notes";
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.TabIndex = 9;

            this.txtNotes.Location = new Point(772, 104);
            this.txtNotes.Size = new Size(226, 23);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.TabIndex = 10;

            this.btnSubmit.Location = new Point(868, 148);
            this.btnSubmit.Size = new Size(130, 30);
            this.btnSubmit.Text = "Submit request";
            this.btnSubmit.BackColor = Color.FromArgb(91, 67, 181);
            this.btnSubmit.ForeColor = Color.White;
            this.btnSubmit.FlatStyle = FlatStyle.Flat;
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.TabIndex = 11;

            this.grid.Location = new Point(236, 286);
            this.grid.Size = new Size(1018, 462);
            this.grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.grid.ReadOnly = true;
            this.grid.MultiSelect = false;
            this.grid.AllowUserToAddRows = false;
            this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            this.grid.BackgroundColor = Color.White;
            this.grid.BorderStyle = BorderStyle.FixedSingle;
            this.grid.GridColor = Color.FromArgb(221, 225, 235);
            this.grid.RowHeadersVisible = false;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.ColumnHeadersDefaultCellStyle = headerStyle;
            this.grid.DefaultCellStyle = cellStyle;
            this.grid.Name = "grid";
            this.grid.TabIndex = 12;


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
            this.btnNavReservations.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnNavReservations.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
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
            this.Text = "Reservations - EquipTrack";
            this.Name = "ReservationForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Controls.Add(this.lblTitle);
            this.pnlRequest.Name = "pnlRequest";
            this.pnlRequest.BackColor = Color.White;
            this.pnlRequest.Location = new Point(236, 72);
            this.pnlRequest.Size = new Size(1018, 196);
            this.pnlRequest.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(this.pnlRequest);
            this.pnlRequest.Controls.Add(this.lblBorrower);
            this.pnlRequest.Controls.Add(this.cmbBorrower);
            this.pnlRequest.Controls.Add(this.lblEquipment);
            this.pnlRequest.Controls.Add(this.cmbEquipment);
            this.pnlRequest.Controls.Add(this.lblPickup);
            this.pnlRequest.Controls.Add(this.dtpPickup);
            this.pnlRequest.Controls.Add(this.lblReturn);
            this.pnlRequest.Controls.Add(this.dtpReturn);
            this.pnlRequest.Controls.Add(this.lblNotes);
            this.pnlRequest.Controls.Add(this.txtNotes);
            this.pnlRequest.Controls.Add(this.btnSubmit);

            this.lblCategory.Location = new Point(340, 16);
            this.lblCategory.AutoSize = true;
            this.lblCategory.Text = "Category";
            this.lblCategory.Name = "lblCategory";
            this.pnlRequest.Controls.Add(this.lblCategory);

            this.cmbCategory.Location = new Point(340, 38);
            this.cmbCategory.Size = new Size(200, 23);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.pnlRequest.Controls.Add(this.cmbCategory);

            this.lblLocation.Location = new Point(556, 16);
            this.lblLocation.AutoSize = true;
            this.lblLocation.Text = "Location";
            this.lblLocation.Name = "lblLocation";
            this.pnlRequest.Controls.Add(this.lblLocation);

            this.cmbLocation.Location = new Point(556, 38);
            this.cmbLocation.Size = new Size(200, 23);
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.DropDownStyle = ComboBoxStyle.DropDownList;
            this.pnlRequest.Controls.Add(this.cmbLocation);

            this.lblQuantity.Location = new Point(772, 16);
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Text = "Quantity";
            this.lblQuantity.Name = "lblQuantity";
            this.pnlRequest.Controls.Add(this.lblQuantity);

            this.numQuantity.Location = new Point(772, 38);
            this.numQuantity.Size = new Size(70, 23);
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Minimum = 1;
            this.numQuantity.Maximum = 999;
            this.numQuantity.Value = 1;
            this.pnlRequest.Controls.Add(this.numQuantity);

            this.chkShowBooked.Location = new Point(862, 38);
            this.chkShowBooked.Size = new Size(140, 23);
            this.chkShowBooked.Name = "chkShowBooked";
            this.chkShowBooked.Text = "Include booked";
            this.pnlRequest.Controls.Add(this.chkShowBooked);

            this.btnApprove.Location = new Point(20, 148);
            this.btnApprove.Size = new Size(110, 30);
            this.btnApprove.Text = "Approve";
            this.btnApprove.BackColor = ColorTranslator.FromHtml("#065F46");
            this.btnApprove.ForeColor = Color.White;
            this.btnApprove.FlatStyle = FlatStyle.Flat;
            this.btnApprove.UseVisualStyleBackColor = false;
            this.btnApprove.Cursor = Cursors.Hand;
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.FlatAppearance.BorderSize = 0;
            this.btnApprove.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.pnlRequest.Controls.Add(this.btnApprove);

            this.btnDecline.Location = new Point(140, 148);
            this.btnDecline.Size = new Size(110, 30);
            this.btnDecline.Text = "Decline";
            this.btnDecline.BackColor = ColorTranslator.FromHtml("#991B1B");
            this.btnDecline.ForeColor = Color.White;
            this.btnDecline.FlatStyle = FlatStyle.Flat;
            this.btnDecline.UseVisualStyleBackColor = false;
            this.btnDecline.Cursor = Cursors.Hand;
            this.btnDecline.Name = "btnDecline";
            this.btnDecline.FlatAppearance.BorderSize = 0;
            this.btnDecline.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.pnlRequest.Controls.Add(this.btnDecline);

            this.btnCancelReservation.Location = new Point(260, 148);
            this.btnCancelReservation.Size = new Size(110, 30);
            this.btnCancelReservation.Text = "Cancel selected";
            this.btnCancelReservation.BackColor = ColorTranslator.FromHtml("#475569");
            this.btnCancelReservation.ForeColor = Color.White;
            this.btnCancelReservation.FlatStyle = FlatStyle.Flat;
            this.btnCancelReservation.UseVisualStyleBackColor = false;
            this.btnCancelReservation.Cursor = Cursors.Hand;
            this.btnCancelReservation.Name = "btnCancelReservation";
            this.btnCancelReservation.FlatAppearance.BorderSize = 0;
            this.btnCancelReservation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.pnlRequest.Controls.Add(this.btnCancelReservation);

            this.btnWaitlist.Location = new Point(380, 148);
            this.btnWaitlist.Size = new Size(110, 30);
            this.btnWaitlist.Text = "Waitlist";
            this.btnWaitlist.BackColor = Color.White;
            this.btnWaitlist.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnWaitlist.FlatStyle = FlatStyle.Flat;
            this.btnWaitlist.UseVisualStyleBackColor = false;
            this.btnWaitlist.Cursor = Cursors.Hand;
            this.btnWaitlist.Name = "btnWaitlist";
            this.btnWaitlist.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.btnWaitlist.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.pnlRequest.Controls.Add(this.btnWaitlist);

            this.btnPromote.Location = new Point(500, 148);
            this.btnPromote.Size = new Size(150, 30);
            this.btnPromote.Text = "Promote waitlisted";
            this.btnPromote.BackColor = Color.White;
            this.btnPromote.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnPromote.FlatStyle = FlatStyle.Flat;
            this.btnPromote.UseVisualStyleBackColor = false;
            this.btnPromote.Cursor = Cursors.Hand;
            this.btnPromote.Name = "btnPromote";
            this.btnPromote.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.btnPromote.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.pnlRequest.Controls.Add(this.btnPromote);
            this.Controls.Add(this.grid);
            ((ISupportInitialize)this.grid).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
