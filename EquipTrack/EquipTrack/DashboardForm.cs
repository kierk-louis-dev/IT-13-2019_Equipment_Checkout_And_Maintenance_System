using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Repositories;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class DashboardForm : Form
    {
        private readonly ToolTip alertTips = new ToolTip();

        public DashboardForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            WireAlert(chipAlert0, "Returns");
            WireAlert(chipAlert1, "Reservations");
            WireAlert(chipAlert2, "Maintenance");
            WireAlert(chipAlert3, "Maintenance");
            VisibleChanged += (sender, args) => { if (Visible) LoadDashboardData(); };
            LoadDashboardData();
            FormNavigation.Wire(this);
        }

        private void WireAlert(Control chip, string page)
        {
            chip.Cursor = Cursors.Hand;
            chip.Click += (sender, args) => FormNavigation.Navigate(this, page);
        }

        private void LoadDashboardData()
        {
            var reportManager = new ReportManager();
            lblStatNum0.Text = reportManager.CountByStatus(EquipmentStatus.Available).ToString();
            lblStatCap0.Text = "Available equipment";
            lblStatNum1.Text = reportManager.CountByStatus(EquipmentStatus.CheckedOut).ToString();
            lblStatCap1.Text = "Checked out";
            lblStatNum2.Text = reportManager.OverdueCheckouts().Count.ToString();
            lblStatCap2.Text = "Overdue returns";
            lblStatNum3.Text = reportManager.CountByStatus(EquipmentStatus.UnderMaintenance).ToString();
            lblStatCap3.Text = "Under maintenance";

            var equipment = new EquipmentManager().GetAll().ToDictionary(item => item.EquipmentId, item => item.Name);
            var borrowers = new BorrowerManager().GetAll().ToDictionary(item => item.BorrowerId, item => item.FullName);
            Func<int, string> equipmentName = id => equipment.ContainsKey(id) ? equipment[id] : "Unknown equipment";

            dgvDue.Rows.Clear();
            var overdueLines = new List<string>();
            foreach (Checkout checkout in RepositoryFactory.Checkouts.GetActive().OrderBy(item => item.DueDate))
            {
                string borrower = borrowers.ContainsKey(checkout.BorrowerId) ? borrowers[checkout.BorrowerId] : "Unknown borrower";
                string status = checkout.IsOverdue()
                    ? "Overdue by " + checkout.OverdueDays() + " day(s)"
                    : "Due " + checkout.DueDate.ToShortDateString();
                foreach (CheckoutItem line in checkout.Items)
                {
                    dgvDue.Rows.Add(equipmentName(line.EquipmentId), borrower, checkout.DueDate.ToShortDateString(), status);
                    if (checkout.IsOverdue())
                        overdueLines.Add(equipmentName(line.EquipmentId) + " - " + borrower + " (" + status + ")");
                }
            }
            if (dgvDue.Rows.Count == 0)
                dgvDue.Rows.Add("No active checkouts", "", "", "");

            int pending = reportManager.PendingReservationCount();
            var scheduled = reportManager.ScheduledMaintenance();
            int dueSoon = scheduled.Count(item => item.ScheduledDate.HasValue && item.ScheduledDate.Value.Date <= DateTime.Today.AddDays(7));
            int openOrders = new MaintenanceManager().GetAll().Count(item => MaintenanceManager.IsOpen(item.Status));

            chipAlert0.Text = overdueLines.Count + " overdue item" + (overdueLines.Count == 1 ? "" : "s");
            chipAlert1.Text = pending + " pending request" + (pending == 1 ? "" : "s");
            chipAlert2.Text = scheduled.Count + " scheduled maintenance (" + dueSoon + " due in 7 days)";
            chipAlert3.Text = openOrders + " open maintenance work order(s)";
            alertTips.SetToolTip(chipAlert0, string.Join(Environment.NewLine, overdueLines));
            alertTips.SetToolTip(chipAlert2, string.Join(Environment.NewLine, scheduled.Select(item =>
                equipmentName(item.EquipmentId) + " - " + item.ScheduledDate?.ToShortDateString())));
        }
    }
}
