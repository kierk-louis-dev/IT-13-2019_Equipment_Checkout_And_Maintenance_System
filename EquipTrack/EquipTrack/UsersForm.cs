using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class UsersForm : Form
    {
        private readonly UserManager manager = new UserManager();
        private readonly PolicyManager policyManager = new PolicyManager();
        private User selected;
        private readonly NumericUpDown interval = new NumericUpDown { Name = "numReminderInterval", Minimum = 1, Maximum = 365, Width = 112, Left = 720, Top = 70 };

        public UsersForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            lblGrace.Width = numGrace.Width = 88;
            pnlPolicy.Controls.Add(new Label { Text = "Remind every (days)", Left = 720, Top = 48, AutoSize = true });
            pnlPolicy.Controls.Add(interval);
            Dialogs.StyleGrid(grid);
            grid.Columns.Add("Username", "Username");
            grid.Columns.Add("FullName", "Full name");
            grid.Columns.Add("State", "State");
            grid.CellClick += (sender, e) =>
            {
                if (e.RowIndex >= 0)
                    EditAccount(grid.Rows[e.RowIndex].Tag as User);
            };
            btnSave.Click += SaveAccount;
            btnNew.Click += (sender, e) => EditAccount(null);
            btnToggleActive.Click += ToggleActive;
            btnResetPassword.Click += ResetPassword;
            btnSavePolicy.Click += SavePolicy;
            LoadUsers();
            EditAccount(null);
            LoadPolicy();
            FormNavigation.Wire(this);
        }

        private void LoadUsers()
        {
            grid.Rows.Clear();
            foreach (User user in manager.GetStaff())
            {
                int index = grid.Rows.Add(user.Username, user.FullName, user.IsActive ? "Active" : "Deactivated");
                grid.Rows[index].Tag = user;
            }
        }

        private void EditAccount(User user)
        {
            selected = user;
            txtUsername.Text = user?.Username ?? string.Empty;
            string last, first, middle;
            BorrowerManager.SplitName(user?.FullName, out last, out first, out middle);
            txtLastName.Text = last;
            txtFirstName.Text = first;
            txtMiddleName.Text = middle;
            txtPassword.Clear();
            txtPassword.Enabled = user == null;
            btnToggleActive.Enabled = btnResetPassword.Enabled = user != null;
            btnToggleActive.Text = user != null && !user.IsActive ? "Reactivate" : "Deactivate";
            if (user == null)
                grid.ClearSelection();
        }

        private void SaveAccount(object sender, EventArgs e)
        {
            string fullName, error;
            if (!BorrowerManager.TryComposeName(txtLastName.Text, txtFirstName.Text, txtMiddleName.Text, out fullName, out error))
            {
                MessageBox.Show(error, "Account not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (string.IsNullOrWhiteSpace(txtLastName.Text) ? txtLastName : txtFirstName).Focus();
                return;
            }

            bool saved = selected == null
                ? manager.AddStaff(txtUsername.Text, fullName, txtPassword.Text, out error)
                : manager.UpdateStaff(selected.UserId, txtUsername.Text, fullName, out error);
            Finish(saved, error);
        }

        private void ToggleActive(object sender, EventArgs e)
        {
            if (selected == null)
                return;
            if (selected.IsActive && MessageBox.Show("Deactivate " + selected.Username + "? They will not be able to sign in.",
                "Deactivate account", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            string error;
            bool saved = manager.SetActive(selected.UserId, !selected.IsActive, out error);
            Finish(saved, error);
        }

        private void ResetPassword(object sender, EventArgs e)
        {
            if (selected == null)
                return;
            var password = Dialogs.TextInput();
            var confirm = Dialogs.TextInput();
            password.UseSystemPasswordChar = confirm.UseSystemPasswordChar = true;
            if (Dialogs.Show(this, "Reset password - " + selected.Username, "Reset", () =>
                {
                    if (password.Text != confirm.Text)
                        return "The two passwords do not match.";
                    string error;
                    return manager.ResetPassword(selected.UserId, password.Text, out error) ? null : error;
                },
                new Dialogs.Field("New password", password),
                new Dialogs.Field("Confirm password", confirm)))
                MessageBox.Show("Password reset.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Finish(bool saved, string error)
        {
            if (!saved)
            {
                MessageBox.Show(error, "Account not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadUsers();
            EditAccount(null);
        }

        private void LoadPolicy()
        {
            Policy policy = policyManager.Get();
            numLimit.Value = Math.Max(numLimit.Minimum, Math.Min(numLimit.Maximum, policy.DefaultBorrowingLimit));
            numLoanDays.Value = Math.Max(numLoanDays.Minimum, Math.Min(numLoanDays.Maximum, policy.DefaultLoanDays));
            numPenalty.Value = Math.Max(numPenalty.Minimum, Math.Min(numPenalty.Maximum, policy.PenaltyPerDay));
            interval.Value = policy.ReminderIntervalDays;
            numGrace.Value = Math.Max(numGrace.Minimum, Math.Min(numGrace.Maximum, policy.GraceDays));
        }

        private void SavePolicy(object sender, EventArgs e)
        {
            Policy policy = policyManager.Get();
            policy.DefaultBorrowingLimit = (int)numLimit.Value;
            policy.DefaultLoanDays = (int)numLoanDays.Value;
            policy.PenaltyPerDay = numPenalty.Value;
            policy.ReminderIntervalDays = (int)interval.Value;
            policy.GraceDays = (int)numGrace.Value;
            string error;
            if (!policyManager.Save(policy, out error))
                MessageBox.Show(error, "Policy not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                MessageBox.Show("Policy saved.", "Policy", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
