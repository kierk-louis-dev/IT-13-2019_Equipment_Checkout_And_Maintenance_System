namespace EquipTrack
{
    partial class CategoryForm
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
        private System.Windows.Forms.Panel pnlEdit;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnToggleActive;
        private System.Windows.Forms.Panel pnlDepartment;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.Button btnRemoveDepartment;
        private System.Windows.Forms.Label lblNewDepartment;
        private System.Windows.Forms.TextBox txtNewDepartment;
        private System.Windows.Forms.Button btnAddDepartment;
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
            this.pnlEdit = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnToggleActive = new System.Windows.Forms.Button();
            this.pnlDepartment = new System.Windows.Forms.Panel();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.btnRemoveDepartment = new System.Windows.Forms.Button();
            this.lblNewDepartment = new System.Windows.Forms.Label();
            this.txtNewDepartment = new System.Windows.Forms.TextBox();
            this.btnAddDepartment = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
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
            this.lblTitle.Text = "Categories";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.lblTitle);
            // grid
            this.grid.Name = "grid";
            this.grid.Location = new System.Drawing.Point(236, 72);
            this.grid.Size = new System.Drawing.Size(640, 676);
            this.Controls.Add(this.grid);
            // pnlEdit
            this.pnlEdit.Name = "pnlEdit";
            this.pnlEdit.Location = new System.Drawing.Point(892, 72);
            this.pnlEdit.Size = new System.Drawing.Size(362, 300);
            this.pnlEdit.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.Controls.Add(this.pnlEdit);
            // lblName
            this.lblName.Name = "lblName";
            this.lblName.Location = new System.Drawing.Point(18, 16);
            this.lblName.Size = new System.Drawing.Size(300, 18);
            this.lblName.Text = "NAME";
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlEdit.Controls.Add(this.lblName);
            // txtName
            this.txtName.Name = "txtName";
            this.txtName.Location = new System.Drawing.Point(18, 38);
            this.txtName.Size = new System.Drawing.Size(326, 23);
            this.txtName.MaxLength = 100;
            this.pnlEdit.Controls.Add(this.txtName);
            // lblDescription
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Location = new System.Drawing.Point(18, 74);
            this.lblDescription.Size = new System.Drawing.Size(300, 18);
            this.lblDescription.Text = "DESCRIPTION";
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDescription.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlEdit.Controls.Add(this.lblDescription);
            // txtDescription
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Location = new System.Drawing.Point(18, 96);
            this.txtDescription.Size = new System.Drawing.Size(326, 80);
            this.txtDescription.Multiline = true;
            this.txtDescription.ReadOnly = false;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.MaxLength = 300;
            this.pnlEdit.Controls.Add(this.txtDescription);
            // btnSave
            this.btnSave.Name = "btnSave";
            this.btnSave.Location = new System.Drawing.Point(18, 196);
            this.btnSave.Size = new System.Drawing.Size(158, 34);
            this.btnSave.Text = "Save category";
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnSave.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlEdit.Controls.Add(this.btnSave);
            // btnNew
            this.btnNew.Name = "btnNew";
            this.btnNew.Location = new System.Drawing.Point(186, 196);
            this.btnNew.Size = new System.Drawing.Size(158, 34);
            this.btnNew.Text = "New category";
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnNew.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnNew.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnNew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlEdit.Controls.Add(this.btnNew);
            // btnToggleActive
            this.btnToggleActive.Name = "btnToggleActive";
            this.btnToggleActive.Location = new System.Drawing.Point(18, 240);
            this.btnToggleActive.Size = new System.Drawing.Size(326, 34);
            this.btnToggleActive.Text = "Deactivate";
            this.btnToggleActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleActive.UseVisualStyleBackColor = false;
            this.btnToggleActive.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnToggleActive.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnToggleActive.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnToggleActive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlEdit.Controls.Add(this.btnToggleActive);
            // pnlDepartment
            this.pnlDepartment.Name = "pnlDepartment";
            this.pnlDepartment.Location = new System.Drawing.Point(892, 388);
            this.pnlDepartment.Size = new System.Drawing.Size(362, 236);
            this.pnlDepartment.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.Controls.Add(this.pnlDepartment);
            // lblDepartment
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Location = new System.Drawing.Point(18, 16);
            this.lblDepartment.Size = new System.Drawing.Size(300, 18);
            this.lblDepartment.Text = "DEPARTMENT / CLASS";
            this.lblDepartment.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDepartment.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlDepartment.Controls.Add(this.lblDepartment);
            // cboDepartment
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Location = new System.Drawing.Point(18, 38);
            this.cboDepartment.Size = new System.Drawing.Size(326, 23);
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.DropDownWidth = 500;
            this.cboDepartment.MaxDropDownItems = 9;
            this.pnlDepartment.Controls.Add(this.cboDepartment);
            // btnRemoveDepartment
            this.btnRemoveDepartment.Name = "btnRemoveDepartment";
            this.btnRemoveDepartment.Location = new System.Drawing.Point(18, 72);
            this.btnRemoveDepartment.Size = new System.Drawing.Size(326, 34);
            this.btnRemoveDepartment.Text = "Remove selected";
            this.btnRemoveDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveDepartment.UseVisualStyleBackColor = false;
            this.btnRemoveDepartment.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnRemoveDepartment.ForeColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnRemoveDepartment.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnRemoveDepartment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlDepartment.Controls.Add(this.btnRemoveDepartment);
            // lblNewDepartment
            this.lblNewDepartment.Name = "lblNewDepartment";
            this.lblNewDepartment.Location = new System.Drawing.Point(18, 126);
            this.lblNewDepartment.Size = new System.Drawing.Size(300, 18);
            this.lblNewDepartment.Text = "NEW DEPARTMENT / CLASS";
            this.lblNewDepartment.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblNewDepartment.ForeColor = System.Drawing.ColorTranslator.FromHtml("#475569");
            this.pnlDepartment.Controls.Add(this.lblNewDepartment);
            // txtNewDepartment
            this.txtNewDepartment.Name = "txtNewDepartment";
            this.txtNewDepartment.Location = new System.Drawing.Point(18, 148);
            this.txtNewDepartment.Size = new System.Drawing.Size(326, 23);
            this.txtNewDepartment.MaxLength = 100;
            this.pnlDepartment.Controls.Add(this.txtNewDepartment);
            // btnAddDepartment
            this.btnAddDepartment.Name = "btnAddDepartment";
            this.btnAddDepartment.Location = new System.Drawing.Point(18, 184);
            this.btnAddDepartment.Size = new System.Drawing.Size(326, 34);
            this.btnAddDepartment.Text = "Add department / class";
            this.btnAddDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDepartment.UseVisualStyleBackColor = false;
            this.btnAddDepartment.BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5");
            this.btnAddDepartment.ForeColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.btnAddDepartment.FlatAppearance.BorderSize = 0;
            this.btnAddDepartment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.pnlDepartment.Controls.Add(this.btnAddDepartment);
            // CategoryForm
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F6FA");
            this.ForeColor = System.Drawing.ColorTranslator.FromHtml("#202536");
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.Name = "CategoryForm";
            this.Text = "Categories - EquipTrack";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
