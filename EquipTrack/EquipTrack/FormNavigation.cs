using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EquipTrack
{
    internal static class FormNavigation
    {
        public static bool IsLoggingOut { get; private set; }
        public static string CurrentRole => currentRole;
        public static int? CurrentBorrowerId { get; private set; }
        private static string currentUsername;
        private static string currentRole;

        private static readonly Dictionary<string, Type> Pages = new Dictionary<string, Type>
        {
            ["Dashboard"] = typeof(DashboardForm),
            ["Equipment"] = typeof(EquipmentForm),
            ["Borrowers"] = typeof(BorrowerForm),
            ["Reservations"] = typeof(ReservationForm),
            ["Checkout"] = typeof(CheckoutForm),
            ["Returns"] = typeof(ReturnForm),
            ["Maintenance"] = typeof(MaintenanceForm),
            ["Reports"] = typeof(ReportsForm)
        };

        public static void SetCurrentUser(string username, string role)
        {
            bool sameUser = string.Equals(currentUsername, username, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(currentRole, role, StringComparison.OrdinalIgnoreCase);
            currentUsername = username;
            currentRole = role;
            if (!sameUser)
                CurrentBorrowerId = null;
        }

        public static void SetCurrentBorrower(int? borrowerId)
        {
            CurrentBorrowerId = borrowerId;
        }

        public static bool IsDesignTime(Component component)
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
                (component != null && component.Site != null && component.Site.DesignMode);
        }

        public static void Wire(Form form)
        {
            if (IsDesignTime(form))
                return;

            AddLogoutButton(form);

            Control[] userLabels = form.Controls.Find("lblUser", true);
            if (userLabels.Length > 0 && !string.IsNullOrWhiteSpace(currentUsername))
                userLabels[0].Text = $"Signed in: {currentUsername} ({currentRole})";

            if (form is EquipmentForm &&
                !string.Equals(currentRole, "Admin / Equipment Manager", StringComparison.OrdinalIgnoreCase))
            {
                foreach (string actionName in new[] { "btnAddEquipment", "btnStockAdjust", "btnEditItem", "btnRetire" })
                {
                    Control[] actions = form.Controls.Find(actionName, true);
                    if (actions.Length > 0)
                        actions[0].Visible = false;
                }
            }

            foreach (Button button in FindButtons(form))
            {
                if (button.FlatStyle == FlatStyle.Flat)
                {
                    bool primary = button.BackColor.ToArgb() == ColorTranslator.FromHtml("#5B43B5").ToArgb();
                    button.FlatAppearance.MouseOverBackColor = primary
                        ? ColorTranslator.FromHtml("#493596")
                        : ColorTranslator.FromHtml("#E9E5F7");
                    button.FlatAppearance.MouseDownBackColor = primary
                        ? ColorTranslator.FromHtml("#392977")
                        : ColorTranslator.FromHtml("#D8D1F0");
                }
                if (string.IsNullOrWhiteSpace(button.AccessibleName))
                    button.AccessibleName = button.Text;

                if (button.Name == "btnLogout")
                {
                    button.Click += (sender, args) => Logout();
                    continue;
                }

                if (!button.Name.StartsWith("btnNav", StringComparison.Ordinal) &&
                    button.Name != "btnNewCheckout" && button.Name != "btnNewReservation" &&
                    button.Name != "btnBrowseEquipment")
                    continue;

                string pageName = GetPageName(button);
                // Show only pages that exist and that the current role may open.
                string mappedPage = pageName == "New reservation" ? "Reservations" : pageName;
                bool canOpenPage = HasAccess(pageName) && Pages.ContainsKey(mappedPage);
                button.Visible = canOpenPage;
                button.Enabled = canOpenPage;
                button.Cursor = Cursors.Hand;
                if (canOpenPage)
                {
                    Color normalColor = button.BackColor;
                    button.MouseEnter += (sender, args) => button.BackColor = ColorTranslator.FromHtml("#394056");
                    button.MouseLeave += (sender, args) => button.BackColor = normalColor;
                }
                if (canOpenPage)
                    button.Click += (sender, args) => Navigate(form, pageName);
            }

            EnableResponsiveLayout(form);
        }

        internal static void EnableResponsiveLayout(Form form)
        {
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;
            form.MinimumSize = new Size(960, 620);

            var originalBounds = new Dictionary<Control, Rectangle>();
            var originalParentSizes = new Dictionary<Control, Size>();
            CaptureLayout(form, originalBounds, originalParentSizes);
            form.Resize += (sender, args) =>
            {
                if (form.WindowState != FormWindowState.Minimized)
                    ScaleChildren(form, originalBounds, originalParentSizes);
            };
        }

        private static void CaptureLayout(Control parent, IDictionary<Control, Rectangle> bounds, IDictionary<Control, Size> parentSizes)
        {
            foreach (Control child in parent.Controls)
            {
                bounds[child] = child.Bounds;
                parentSizes[child] = parent.ClientSize;
                CaptureLayout(child, bounds, parentSizes);
            }
        }

        private static void ScaleChildren(Control parent, IDictionary<Control, Rectangle> originalBounds, IDictionary<Control, Size> originalParentSizes)
        {
            foreach (Control child in parent.Controls)
            {
                Rectangle original = originalBounds[child];
                Size originalParent = originalParentSizes[child];
                if (originalParent.Width <= 0 || originalParent.Height <= 0)
                    continue;

                float scaleX = (float)parent.ClientSize.Width / originalParent.Width;
                float scaleY = (float)parent.ClientSize.Height / originalParent.Height;
                child.SetBounds(
                    (int)Math.Round(original.X * scaleX),
                    (int)Math.Round(original.Y * scaleY),
                    Math.Max(1, (int)Math.Round(original.Width * scaleX)),
                    Math.Max(1, (int)Math.Round(original.Height * scaleY)));
                ScaleChildren(child, originalBounds, originalParentSizes);
            }
        }

        public static bool HasAccess(string pageName)
        {
            if (string.IsNullOrWhiteSpace(currentRole) ||
                string.Equals(currentRole, "Admin / Equipment Manager", StringComparison.OrdinalIgnoreCase))
                return true;

            if (string.Equals(currentRole, "Staff", StringComparison.OrdinalIgnoreCase))
            {
                return pageName == "Dashboard" || pageName == "Equipment" ||
                    pageName == "Borrowers" || pageName == "Reservations" ||
                    pageName == "Checkout" || pageName == "Returns" ||
                    pageName == "Maintenance" || pageName == "Reports" || pageName == "New reservation";
            }

            if (string.Equals(currentRole, "Borrower", StringComparison.OrdinalIgnoreCase))
                return pageName == "Dashboard" || pageName == "Equipment" ||
                    pageName == "Reservations" || pageName == "New reservation";

            return false;
        }

        private static string GetPageName(Button button)
        {
            if (button.Name == "btnNewCheckout") return "Checkout";
            if (button.Name == "btnNewReservation") return "New reservation";
            if (button.Name == "btnBrowseEquipment") return "Equipment";
            return button.Text.Trim();
        }

        private static IEnumerable<Button> FindButtons(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button button)
                    yield return button;

                foreach (Button childButton in FindButtons(control))
                    yield return childButton;
            }
        }

        private static void Navigate(Form currentForm, string pageName)
        {
            if (!HasAccess(pageName))
            {
                MessageBox.Show("Your account does not have access to this page.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (pageName == "New reservation")
                pageName = "Reservations";

            if (!Pages.TryGetValue(pageName, out Type pageType))
            {
                MessageBox.Show($"The {pageName} page has not been built yet.",
                    "Page Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (currentForm.GetType() == pageType)
                return;

            var nextForm = (Form)Activator.CreateInstance(pageType);
            nextForm.StartPosition = FormStartPosition.CenterScreen;
            nextForm.FormClosed += (sender, args) =>
            {
                if (!IsLoggingOut && !currentForm.IsDisposed)
                    currentForm.Show();
            };

            currentForm.Hide();
            nextForm.Show();
            nextForm.BringToFront();
            nextForm.Activate();
        }

        private static void AddLogoutButton(Form form)
        {
            Control[] sidebars = form.Controls.Find("pnlSidebar", true);
            if (sidebars.Length == 0 || sidebars[0].Controls.ContainsKey("btnLogout"))
                return;

            var button = new Button
            {
                Name = "btnLogout",
                Text = "Log out",
                Location = new System.Drawing.Point(12, 680),
                Size = new System.Drawing.Size(186, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = System.Drawing.ColorTranslator.FromHtml("#202334"),
                ForeColor = System.Drawing.ColorTranslator.FromHtml("#CBD5E1"),
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = 0;
            sidebars[0].Controls.Add(button);
        }

        private static void Logout()
        {
            LoginForm loginForm = Application.OpenForms.OfType<LoginForm>().FirstOrDefault();
            if (loginForm == null)
            {
                MessageBox.Show("The login window could not be found.", "Log out",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            IsLoggingOut = true;
            foreach (Form openForm in Application.OpenForms.Cast<Form>().ToArray())
            {
                if (openForm != loginForm)
                    openForm.Close();
            }
            loginForm.ReturnToLogin();
            SetCurrentUser(null, null);
            IsLoggingOut = false;
        }
    }
}
