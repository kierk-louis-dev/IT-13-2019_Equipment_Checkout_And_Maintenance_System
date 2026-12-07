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
            LoadSampleDashboardData();
            FormNavigation.Wire(this);
        }

        public DashboardForm(string username, string role)
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            FormNavigation.SetCurrentUser(username, role);
            ApplyRoleView(role);
            LoadSampleDashboardData();
            FormNavigation.Wire(this);
        }

        private void LoadSampleDashboardData()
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
            dgvDue.Rows.Add("LAP-014", "Morgan Santos", "Dell Latitude Laptop", "Overdue");
            dgvDue.Rows.Add("CAM-001", "Jamie Rivera", "Canon EOS Camera", "Due in 2 days");
            chipAlert0.Text = reportManager.OverdueCheckoutCount() + " overdue checkout" + (reportManager.OverdueCheckoutCount() == 1 ? "" : "s");
            chipAlert1.Text = reportManager.PendingReservationCount() + " pending reservation" + (reportManager.PendingReservationCount() == 1 ? "" : "s");
            chipAlert2.Text = "1 maintenance item scheduled";
            chipAlert3.Text = "Review borrower standing";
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
                BackColor = System.Drawing.ColorTranslator.FromHtml("#0F766E"),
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
