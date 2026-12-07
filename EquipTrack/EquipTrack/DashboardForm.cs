using System.Windows.Forms;

namespace EquipTrack
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            ApplyRoleView(FormNavigation.CurrentRole);
            FormNavigation.Wire(this);
        }

        public DashboardForm(string username, string role)
        {
            InitializeComponent();
            FormNavigation.SetCurrentUser(username, role);
            ApplyRoleView(role);
            FormNavigation.Wire(this);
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
