using System.Drawing;
using System.Windows.Forms;

namespace EquipTrack
{
    partial class OverdueForm
    {
        private Label lblTitle;
        private DataGridView grid;
        private Label lblHistory;
        private DataGridView gridReminders;
        private Label lblNote;
        private TextBox txtNote;
        private Button btnRecord;

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.grid = new DataGridView();
            this.lblHistory = new Label();
            this.gridReminders = new DataGridView();
            this.lblNote = new Label();
            this.txtNote = new TextBox();
            this.btnRecord = new Button();
            this.SuspendLayout();
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.ForeColor = Color.FromArgb(32, 37, 54);
            this.Font = new Font("Segoe UI", 9F);
            this.lblTitle.Location = new Point(20, 16);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Text = "Overdue Checkouts";
            this.lblTitle.Name = "lblTitle";
            this.Controls.Add(this.lblTitle);

            this.grid.Location = new Point(20, 60);
            this.grid.Size = new Size(978, 270);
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

            this.lblHistory.Location = new Point(20, 344);
            this.lblHistory.AutoSize = true;
            this.lblHistory.Text = "Reminders for the selected checkout";
            this.lblHistory.Name = "lblHistory";
            this.Controls.Add(this.lblHistory);

            this.gridReminders.Location = new Point(20, 366);
            this.gridReminders.Size = new Size(978, 170);
            this.gridReminders.Name = "gridReminders";
            this.gridReminders.ReadOnly = true;
            this.gridReminders.AllowUserToAddRows = false;
            this.gridReminders.RowHeadersVisible = false;
            this.gridReminders.MultiSelect = false;
            this.gridReminders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridReminders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridReminders.BackgroundColor = Color.White;
            this.gridReminders.GridColor = Color.FromArgb(221, 225, 235);
            this.gridReminders.EnableHeadersVisualStyles = false;
            this.gridReminders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 235, 250);
            this.gridReminders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.gridReminders.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 235, 250);
            this.gridReminders.DefaultCellStyle.SelectionForeColor = Color.FromArgb(32, 37, 54);
            this.Controls.Add(this.gridReminders);

            this.lblNote.Location = new Point(20, 552);
            this.lblNote.AutoSize = true;
            this.lblNote.Text = "Reminder note (for example: called the borrower)";
            this.lblNote.Name = "lblNote";
            this.Controls.Add(this.lblNote);

            this.txtNote.Location = new Point(20, 576);
            this.txtNote.Size = new Size(822, 23);
            this.txtNote.Name = "txtNote";
            this.Controls.Add(this.txtNote);

            this.btnRecord.Location = new Point(856, 572);
            this.btnRecord.Size = new Size(142, 30);
            this.btnRecord.Text = "Record reminder";
            this.btnRecord.BackColor = Color.FromArgb(91, 67, 181);
            this.btnRecord.ForeColor = Color.White;
            this.btnRecord.FlatStyle = FlatStyle.Flat;
            this.btnRecord.UseVisualStyleBackColor = false;
            this.btnRecord.Cursor = Cursors.Hand;
            this.btnRecord.Name = "btnRecord";
            this.btnRecord.FlatAppearance.BorderSize = 0;
            this.btnRecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.Controls.Add(this.btnRecord);

            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1018, 640);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Name = "OverdueForm";
            this.Text = "Overdue Checkouts - EquipTrack";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
