using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace EquipTrack
{
    public partial class LoginForm : Form
    {
        // Temporary demo accounts. Replace these with database-backed accounts
        // before using this app with real users.
        private readonly List<DemoUser> demoUsers = new List<DemoUser>
        {
            new DemoUser("admin", "admin123", "Admin / Equipment Manager"),
            new DemoUser("staff", "staff123", "Staff"),
            new DemoUser("borrower", "borrower123", "Borrower")
        };

        public LoginForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            btnSignIn.Click += btnSignIn_Click;
            AcceptButton = btnSignIn;
        }

        internal void ReturnToLogin()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = 0;
            Show();
            Activate();
            txtUsername.Focus();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string selectedRole = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter your username.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your password.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            DemoUser user = demoUsers.FirstOrDefault(account =>
                string.Equals(account.Username, username, StringComparison.OrdinalIgnoreCase) &&
                account.Password == password &&
                account.Role == selectedRole);

            if (user == null)
            {
                MessageBox.Show("Incorrect username, password, or role.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            FormNavigation.SetCurrentUser(user.Username, user.Role);
            var dashboard = new DashboardForm(user.Username, user.Role);
            dashboard.FormClosed += (s, args) =>
            {
                if (!FormNavigation.IsLoggingOut)
                    Close();
            };
            dashboard.Show();
            Hide();
        }

        private sealed class DemoUser
        {
            public string Username { get; }
            public string Password { get; }
            public string Role { get; }

            public DemoUser(string username, string password, string role)
            {
                Username = username;
                Password = password;
                Role = role;
            }
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
