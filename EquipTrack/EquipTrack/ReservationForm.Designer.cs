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
        private Button btnBack;
        private DataGridView grid;

        private Panel pnlRequest;

        private void InitializeComponent()
        {
            this.pnlRequest = new Panel();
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
            this.btnBack = new Button();
            this.grid = new DataGridView();
            var headerStyle = new DataGridViewCellStyle();
            var cellStyle = new DataGridViewCellStyle();
            ((ISupportInitialize)this.grid).BeginInit();
            this.SuspendLayout();

            this.BackColor = Color.FromArgb(245, 246, 250);
            this.ForeColor = Color.FromArgb(32, 37, 54);
            this.Font = new Font("Segoe UI", 9F);

            headerStyle.BackColor = Color.FromArgb(239, 235, 250);
            headerStyle.ForeColor = Color.FromArgb(32, 37, 54);
            headerStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cellStyle.SelectionBackColor = Color.FromArgb(239, 235, 250);
            cellStyle.SelectionForeColor = Color.FromArgb(32, 37, 54);

            this.lblTitle.Location = new Point(32, 24);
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

            this.lblEquipment.Location = new Point(340, 16);
            this.lblEquipment.AutoSize = true;
            this.lblEquipment.Text = "Available equipment";
            this.lblEquipment.Name = "lblEquipment";
            this.lblEquipment.TabIndex = 3;

            this.cmbEquipment.Location = new Point(340, 38);
            this.cmbEquipment.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEquipment.Size = new Size(584, 23);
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

            this.lblNotes.Location = new Point(340, 82);
            this.lblNotes.AutoSize = true;
            this.lblNotes.Text = "Notes";
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.TabIndex = 9;

            this.txtNotes.Location = new Point(340, 104);
            this.txtNotes.Size = new Size(584, 23);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.TabIndex = 10;

            this.btnSubmit.Location = new Point(794, 148);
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

            this.grid.Location = new Point(32, 286);
            this.grid.Size = new Size(944, 378);
            this.grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.grid.ReadOnly = true;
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

            this.btnBack.Location = new Point(896, 28);
            this.btnBack.Size = new Size(80, 30);
            this.btnBack.Text = "Back";
            this.btnBack.BackColor = Color.White;
            this.btnBack.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnBack.Name = "btnBack";
            this.btnBack.TabIndex = 13;

            this.MinimumSize = new Size(1024, 735);
            this.ClientSize = new Size(1008, 696);
            this.Text = "Reservations - EquipTrack";
            this.Name = "ReservationForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnBack);
            this.pnlRequest.Name = "pnlRequest";
            this.pnlRequest.BackColor = Color.White;
            this.pnlRequest.Location = new Point(32, 72);
            this.pnlRequest.Size = new Size(944, 196);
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
            this.Controls.Add(this.grid);
            ((ISupportInitialize)this.grid).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
