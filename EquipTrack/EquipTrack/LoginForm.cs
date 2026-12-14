using System;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class LoginForm : Form
    {
        private readonly UserManager userManager = new UserManager();

        public LoginForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            FormNavigation.EnableResponsiveLayout(this);
            btnSignIn.FlatAppearance.MouseOverBackColor = System.Drawing.ColorTranslator.FromHtml("#493596");
            btnSignIn.FlatAppearance.MouseDownBackColor = System.Drawing.ColorTranslator.FromHtml("#392977");
            btnSignIn.AccessibleName = "Sign in";
            btnSignIn.Click += btnSignIn_Click;
            AcceptButton = btnSignIn;
            txtUsername.PlaceholderText = "Enter username";
            txtPassword.PlaceholderText = "Enter password";
            Shown += (s, e) => txtUsername.Focus();
        }

        internal void ClearCredentials()
        {
            txtUsername.Clear();
            txtPassword.Clear();
        }

        internal void ReturnToLogin()
        {
            ClearCredentials();
            Show();
            Activate();
            txtUsername.Focus();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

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

            User user;
            try
            {
                user = userManager.Authenticate(username, password);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sign-in is unavailable: " + ex.Message, "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (user == null)
            {
                MessageBox.Show("Incorrect username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            Session.SignIn(user);
            FormNavigation.ShowDashboard();
            Hide();
        }
    }
}
