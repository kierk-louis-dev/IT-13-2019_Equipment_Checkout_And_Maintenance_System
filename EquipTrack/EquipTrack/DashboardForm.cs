using System;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            ApplyRoleView(FormNavigation.CurrentRole);
            LoadDashboardData();
            FormNavigation.Wire(this);
        }

        public DashboardForm(string username, string role)
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            FormNavigation.SetCurrentUser(username, role);
            ApplyRoleView(role);
            LoadDashboardData();
            FormNavigation.Wire(this);
        }

        private void LoadDashboardData()
        {
            var reportManager = new ReportManager();
            lblStatNum0.Text = reportManager.CountByStatus(EquipmentStatus.Available).ToString();
            lblStatCap0.Text = "Available equipment";
            lblStatNum1.Text = reportManager.CountByStatus(EquipmentStatus.CheckedOut).ToString();
            lblStatCap1.Text = "Checked out";
            lblStatNum2.Text = reportManager.OverdueCheckoutCount().ToString();
            lblStatCap2.Text = "Overdue returns";
            lblStatNum3.Text = reportManager.CountByStatus(EquipmentStatus.UnderMaintenance).ToString();
            lblStatCap3.Text = "Under maintenance";

            dgvDue.Rows.Clear();
            bool borrowerRole = string.Equals(FormNavigation.CurrentRole, "Borrower", StringComparison.OrdinalIgnoreCase);
            int? borrowerId = borrowerRole
                ? FormNavigation.CurrentBorrowerId
                : (int?)null;

            var dueCheckouts = InMemoryStore.Checkouts
                .Where(item => !item.ActualReturnDate.HasValue && (!borrowerRole || (borrowerId.HasValue && item.BorrowerId == borrowerId.Value)))
                .OrderBy(item => item.DueDate)
                .ToList();
            if (borrowerRole)
            {
                lblStatNum1.Text = dueCheckouts.Sum(item => item.Items.Count).ToString();
                lblStatNum2.Text = dueCheckouts.Count(item => item.IsOverdue()).ToString();
            }
            foreach (Checkout checkout in dueCheckouts)
            {
                Borrower borrower = InMemoryStore.Borrowers.FirstOrDefault(item => item.UserId == checkout.BorrowerId);
                string status = checkout.IsOverdue()
                    ? "Overdue by " + checkout.OverdueDays() + " day(s)"
                    : "Due " + checkout.DueDate.ToShortDateString();
                foreach (CheckoutItem checkoutItem in checkout.Items)
                {
                    Equipment equipment = InMemoryStore.Equipment.FirstOrDefault(item => item.EquipmentId == checkoutItem.EquipmentId);
                    if (equipment != null)
                        dgvDue.Rows.Add(equipment.Name, borrower?.FullName ?? "Unknown borrower", checkout.DueDate.ToShortDateString(), status);
                }
            }

            if (dgvDue.Rows.Count == 0)
                dgvDue.Rows.Add("No active checkouts", "", "", "");
            int overdueCount = borrowerRole ? dueCheckouts.Count(item => item.IsOverdue()) : reportManager.OverdueCheckoutCount();
            int pendingReservations = borrowerRole && borrowerId.HasValue
                ? InMemoryStore.Reservations.Count(item => item.BorrowerId == borrowerId.Value && item.Status == ReservationStatus.Pending)
                : reportManager.PendingReservationCount();
            chipAlert0.Text = overdueCount + " overdue checkout" + (overdueCount == 1 ? "" : "s");
            chipAlert1.Text = pendingReservations + " pending reservation" + (pendingReservations == 1 ? "" : "s");
            int maintenanceDue = InMemoryStore.MaintenanceRequests.Count(item => item.Status == MaintenanceStatus.Scheduled && item.ScheduledDate.HasValue && item.ScheduledDate.Value.Date <= DateTime.Today.AddDays(7));
            int openWorkOrders = InMemoryStore.MaintenanceRequests.Count(item => item.Status != MaintenanceStatus.Completed && item.Status != MaintenanceStatus.Cancelled);
            chipAlert2.Text = maintenanceDue + " maintenance item(s) due this week";
            chipAlert3.Text = openWorkOrders + " open maintenance work order(s)";
        }

        private void ApplyRoleView(string role)
        {
            bool borrower = string.Equals(role, "Borrower", System.StringComparison.OrdinalIgnoreCase);
            if (!borrower)
                return;

            lblTitle.Text = "Borrower Dashboard";
            var browseButton = new System.Windows.Forms.Button
            {
                Name = "btnBrowseEquipment",
                Text = "Browse equipment",
                Location = new System.Drawing.Point(1114, 18),
                Size = new System.Drawing.Size(140, 34),
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                BackColor = System.Drawing.ColorTranslator.FromHtml("#5B43B5"),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                UseVisualStyleBackColor = false,
                Cursor = System.Windows.Forms.Cursors.Hand
            };
            browseButton.FlatAppearance.BorderSize = 0;
            Controls.Add(browseButton);
        }
    }
}
