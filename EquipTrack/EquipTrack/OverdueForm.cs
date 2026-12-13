using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class OverdueForm : Form
    {
        private readonly ReturnManager manager = new ReturnManager();

        public OverdueForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            grid.SelectionChanged += (sender, args) => LoadReminders();
            btnRecord.Click += RecordReminder;
            Shown += (sender, args) => LoadOverdue();
            FormNavigation.Wire(this);
        }

        private void LoadOverdue()
        {
            int? selected = SelectedId();
            grid.DataSource = manager.OverdueCheckouts().Select(item =>
            {
                Borrower borrower = WorkflowData.Borrowers.GetById(item.BorrowerId);
                IList<ReminderRecord> reminders = manager.Reminders(item.CheckoutId);
                DateTime next = manager.NextReminder(item);
                return new
                {
                    item.CheckoutId,
                    Borrower = borrower?.FullName ?? "Unknown",
                    Contact = borrower?.ContactNumber,
                    Due = item.DueDate.ToShortDateString(),
                    DaysOverdue = manager.OverdueDays(item, DateTime.Today),
                    Penalty = manager.Penalty(item, DateTime.Today).ToString("N2"),
                    NextReminder = next <= DateTime.Today ? "Due now" : next.ToShortDateString(),
                    Reminders = reminders.Count,
                    LastReminder = reminders.Count == 0 ? "Never" : reminders[0].SentAt.ToString("g")
                };
            }).ToList();
            grid.Columns["NextReminder"].HeaderText = "Next reminder";
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (Convert.ToString(row.Cells["NextReminder"].Value) == "Due now")
                    row.Cells["NextReminder"].Style.ForeColor = System.Drawing.Color.DarkRed;
                if (selected.HasValue && (int)row.Cells["CheckoutId"].Value == selected.Value)
                    grid.CurrentCell = row.Cells[0];
            }
            LoadReminders();
        }

        private int? SelectedId()
        {
            if (grid.SelectedRows.Count == 0 || grid.Columns["CheckoutId"] == null)
                return null;
            return (int)grid.SelectedRows[0].Cells["CheckoutId"].Value;
        }

        private void LoadReminders()
        {
            int? id = SelectedId();
            gridReminders.DataSource = (id.HasValue ? manager.Reminders(id.Value) : new List<ReminderRecord>())
                .Select(item => new
                {
                    Sent = item.SentAt.ToString("g"),
                    By = WorkflowData.Users.GetById(item.UserId)?.FullName ?? "User #" + item.UserId,
                    item.Note
                }).ToList();
        }

        private void RecordReminder(object sender, EventArgs e)
        {
            string error;
            if (!manager.RecordReminder(SelectedId() ?? 0, txtNote.Text, out error))
            {
                MessageBox.Show(error, "Reminder not recorded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            txtNote.Clear();
            LoadOverdue();
        }
    }
}
