using System.Drawing;
using System.Windows.Forms;

namespace EquipTrack
{
    partial class DamageReviewForm
    {
        private Label lblTitle;
        private CheckBox chkResolved;
        private DataGridView grid;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblPhoto;
        private PictureBox picPhoto;
        private Label lblCharge;
        private NumericUpDown numCharge;
        private Label lblResolution;
        private TextBox txtResolution;
        private Button btnStartReview;
        private Button btnResolve;

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.chkResolved = new CheckBox();
            this.grid = new DataGridView();
            this.lblDescription = new Label();
            this.txtDescription = new TextBox();
            this.lblPhoto = new Label();
            this.picPhoto = new PictureBox();
            this.lblCharge = new Label();
            this.numCharge = new NumericUpDown();
            this.lblResolution = new Label();
            this.txtResolution = new TextBox();
            this.btnStartReview = new Button();
            this.btnResolve = new Button();
            this.SuspendLayout();
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.ForeColor = Color.FromArgb(32, 37, 54);
            this.Font = new Font("Segoe UI", 9F);
            this.lblTitle.Location = new Point(20, 16);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Text = "Damage and Loss Review";
            this.lblTitle.Name = "lblTitle";
            this.Controls.Add(this.lblTitle);

            this.chkResolved.Location = new Point(860, 22);
            this.chkResolved.Size = new Size(140, 23);
            this.chkResolved.Name = "chkResolved";
            this.chkResolved.Text = "Show resolved";
            this.Controls.Add(this.chkResolved);

            this.grid.Location = new Point(20, 60);
            this.grid.Size = new Size(978, 250);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.RowHeadersVisible = false;
            this.grid.MultiSelect = false;
            this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = Color.White;
            this.grid.GridColor = Color.FromArgb(221, 225, 235);
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 235, 250);
            this.grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 235, 250);
            this.grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(32, 37, 54);
            this.Controls.Add(this.grid);

            this.lblDescription.Location = new Point(20, 322);
            this.lblDescription.AutoSize = true;
            this.lblDescription.Text = "Reported issue";
            this.lblDescription.Name = "lblDescription";
            this.Controls.Add(this.lblDescription);

            this.txtDescription.Location = new Point(20, 344);
            this.txtDescription.Size = new Size(480, 130);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = ScrollBars.Vertical;
            this.txtDescription.ReadOnly = true;
            this.txtDescription.BackColor = Color.White;
            this.Controls.Add(this.txtDescription);

            this.lblPhoto.Location = new Point(516, 322);
            this.lblPhoto.AutoSize = true;
            this.lblPhoto.Text = "Return photo";
            this.lblPhoto.Name = "lblPhoto";
            this.Controls.Add(this.lblPhoto);

            this.picPhoto.Location = new Point(516, 344);
            this.picPhoto.Size = new Size(200, 130);
            this.picPhoto.Name = "picPhoto";
            this.picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            this.picPhoto.BorderStyle = BorderStyle.FixedSingle;
            this.picPhoto.BackColor = Color.White;
            this.Controls.Add(this.picPhoto);

            this.lblCharge.Location = new Point(732, 322);
            this.lblCharge.AutoSize = true;
            this.lblCharge.Text = "Charge";
            this.lblCharge.Name = "lblCharge";
            this.Controls.Add(this.lblCharge);

            this.numCharge.Location = new Point(732, 344);
            this.numCharge.Size = new Size(266, 23);
            this.numCharge.Name = "numCharge";
            this.numCharge.DecimalPlaces = 2;
            this.numCharge.Maximum = 10000000;
            this.numCharge.ThousandsSeparator = true;
            this.Controls.Add(this.numCharge);

            this.lblResolution.Location = new Point(20, 490);
            this.lblResolution.AutoSize = true;
            this.lblResolution.Text = "Resolution";
            this.lblResolution.Name = "lblResolution";
            this.Controls.Add(this.lblResolution);

            this.txtResolution.Location = new Point(20, 512);
            this.txtResolution.Size = new Size(696, 100);
            this.txtResolution.Name = "txtResolution";
            this.txtResolution.Multiline = true;
            this.txtResolution.ScrollBars = ScrollBars.Vertical;
            this.Controls.Add(this.txtResolution);

            this.btnStartReview.Location = new Point(732, 512);
            this.btnStartReview.Size = new Size(130, 30);
            this.btnStartReview.Text = "Start review";
            this.btnStartReview.BackColor = Color.White;
            this.btnStartReview.ForeColor = Color.FromArgb(91, 67, 181);
            this.btnStartReview.FlatStyle = FlatStyle.Flat;
            this.btnStartReview.UseVisualStyleBackColor = false;
            this.btnStartReview.Cursor = Cursors.Hand;
            this.btnStartReview.Name = "btnStartReview";
            this.btnStartReview.FlatAppearance.BorderColor = Color.FromArgb(221, 225, 235);
            this.btnStartReview.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.Controls.Add(this.btnStartReview);

            this.btnResolve.Location = new Point(868, 512);
            this.btnResolve.Size = new Size(130, 30);
            this.btnResolve.Text = "Resolve";
            this.btnResolve.BackColor = Color.FromArgb(91, 67, 181);
            this.btnResolve.ForeColor = Color.White;
            this.btnResolve.FlatStyle = FlatStyle.Flat;
            this.btnResolve.UseVisualStyleBackColor = false;
            this.btnResolve.Cursor = Cursors.Hand;
            this.btnResolve.Name = "btnResolve";
            this.btnResolve.FlatAppearance.BorderSize = 0;
            this.btnResolve.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.Controls.Add(this.btnResolve);

            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1018, 640);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Name = "DamageReviewForm";
            this.Text = "Damage and Loss Review - EquipTrack";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
