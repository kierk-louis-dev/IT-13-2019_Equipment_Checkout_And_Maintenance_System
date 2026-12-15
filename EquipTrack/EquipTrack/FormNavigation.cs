using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    internal static class FormNavigation
    {
        public static void ShowDashboard()
        {
            var dashboard = new DashboardForm();
            dashboard.FormClosed += ExitSession;
            dashboard.Show();
        }

        // Login owns the message loop. Only closing the active page should end it.
        private static void ExitSession(object sender, FormClosedEventArgs args)
        {
            Application.OpenForms.OfType<LoginForm>().FirstOrDefault()?.Close();
        }

        private static readonly Dictionary<string, Type> Pages = new Dictionary<string, Type>
        {
            ["Dashboard"] = typeof(DashboardForm),
            ["Equipment"] = typeof(EquipmentForm),
            ["Borrowers"] = typeof(BorrowerForm),
            ["Reservations"] = typeof(ReservationForm),
            ["Checkout"] = typeof(CheckoutForm),
            ["Returns"] = typeof(ReturnForm),
            ["Maintenance"] = typeof(MaintenanceForm),
            ["Reports"] = typeof(ReportsForm),
            ["Users"] = typeof(UsersForm),
            ["Categories"] = typeof(CategoryForm),
            ["Locations"] = typeof(LocationForm)
        };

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
            if (userLabels.Length > 0 && Session.IsSignedIn)
                userLabels[0].Text = $"Signed in: {Session.CurrentUserName} ({Session.CurrentRole})";

            if (Session.IsAdmin)
                AddAdminNavigation(form);
            else if (form is EquipmentForm)
            {
                foreach (string actionName in new[] { "btnAddEquipment", "btnMoreActions" })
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
                    button.Name != "btnNewCheckout" && button.Name != "btnNewReservation")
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

            EnableFind(form);
            EnableResponsiveLayout(form);
        }

        // Prefer the current page's live filter. Other lists support Find and Find next.
        internal static void EnableFind(Form form)
        {
            IEnumerable<Control> Children(Control parent)
            {
                foreach (Control child in parent.Controls)
                {
                    yield return child;
                    if (child is DataGridView) continue;
                    foreach (var nested in Children(child)) yield return nested;
                }
            }

            var controls = Children(form).ToArray();
            var tables = controls.OfType<DataGridView>().ToArray();
            foreach (var table in tables)
            {
                table.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                table.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                if (table.ReadOnly && table.AlternatingRowsDefaultCellStyle.BackColor.IsEmpty)
                    table.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252);
            }
            var searches = controls.OfType<TextBox>().Where(t =>
                t.Name == "txtSearch" || t.Name == "txtActiveSearch" || t.Name == "txtHistorySearch").ToArray();
            foreach (var input in searches)
            {
                if (string.IsNullOrEmpty(input.AccessibleName)) input.AccessibleName = input.PlaceholderText;
                input.KeyDown += (s, e) =>
                {
                    if (e.KeyCode != Keys.Escape || input.TextLength == 0) return;
                    input.Clear();
                    e.SuppressKeyPress = true;
                };
            }
            string last = "";
            form.KeyPreview = true;
            form.KeyDown += (s, e) =>
            {
                if (e.KeyData != (Keys.Control | Keys.F) && e.KeyData != Keys.F3) return;
                var input = searches.FirstOrDefault(t => t.Visible && t.Enabled);
                if (input != null)
                {
                    e.SuppressKeyPress = true;
                    input.Focus();
                    input.SelectAll();
                    return;
                }
                var active = controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtActive" && c.Visible && c.Enabled);
                if (active != null)
                {
                    e.SuppressKeyPress = true;
                    active.Focus();
                    active.SelectAll();
                    return;
                }
                var grid = tables.Where(t => t.Visible && t.Enabled && t.ReadOnly)
                    .OrderByDescending(t => t.ContainsFocus).ThenByDescending(t => t.Width * t.Height).FirstOrDefault();
                if (grid == null) return;
                e.SuppressKeyPress = true;
                if (e.KeyCode == Keys.F || last.Length == 0)
                {
                    var query = Dialogs.TextInput(last);
                    if (!Dialogs.Show(form, "Find in table", "Find", () =>
                        string.IsNullOrWhiteSpace(query.Text) ? "Enter a search term." : null,
                        new Dialogs.Field("Text to find (F3 for next match)", query))) return;
                    last = query.Text.Trim();
                }
                int start = grid.CurrentCell?.RowIndex ?? -1;
                for (int n = 1; n <= grid.Rows.Count; n++)
                {
                    var row = grid.Rows[(start + n) % grid.Rows.Count];
                    if (!row.Visible || row.IsNewRow) continue;
                    var match = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(cell => cell.Visible &&
                        Convert.ToString(cell.FormattedValue).IndexOf(last, StringComparison.OrdinalIgnoreCase) >= 0);
                    if (match == null) continue;
                    grid.Focus();
                    grid.CurrentCell = match;
                    match.Selected = true;
                    return;
                }
                MessageBox.Show(form, "No matching rows in this table.", "Find", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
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
                // Controls created after the layout was captured (a grid's cell editor, runtime panels) and
                // the scroll bars inside grids manage their own layout, so they are left alone.
                Rectangle original;
                Size originalParent;
                if (child is ScrollBar ||
                    !originalBounds.TryGetValue(child, out original) ||
                    !originalParentSizes.TryGetValue(child, out originalParent))
                    continue;
                if (originalParent.Width <= 0 || originalParent.Height <= 0)
                    continue;

                float scaleX = (float)parent.ClientSize.Width / originalParent.Width;
                float scaleY = (float)parent.ClientSize.Height / originalParent.Height;
                child.SetBounds(
                    (int)Math.Round(original.X * scaleX),
                    (int)Math.Round(original.Y * scaleY),
                    Math.Max(1, (int)Math.Round(original.Width * scaleX)),
                    Math.Max(1, (int)Math.Round(original.Height * scaleY)));
                if (!(child is DataGridView))
                    ScaleChildren(child, originalBounds, originalParentSizes);
            }
        }

        public static bool HasAccess(string pageName)
        {
            if (!Session.IsSignedIn)
                return false;
            if (Session.CurrentRole == UserRole.Admin)
                return true;

            return pageName == "Dashboard" || pageName == "Equipment" ||
                pageName == "Borrowers" || pageName == "Reservations" ||
                pageName == "Checkout" || pageName == "Returns" ||
                pageName == "Maintenance" || pageName == "Reports" || pageName == "New reservation";
        }

        /// <summary>Administrator-only sidebar entries, added at run time like the Log out button.</summary>
        private static void AddAdminNavigation(Form form)
        {
            Control[] sidebars = form.Controls.Find("pnlSidebar", true);
            if (sidebars.Length == 0 || sidebars[0].Controls.ContainsKey("btnNavUsers"))
                return;

            int y = 406;
            foreach (string page in new[] { "Users", "Categories", "Locations" })
            {
                bool current = Pages[page] == form.GetType();
                var button = new Button
                {
                    Name = "btnNav" + page,
                    Text = page,
                    Location = new Point(12, y),
                    Size = new Size(186, 38),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = ColorTranslator.FromHtml(current ? "#5B43B5" : "#202334"),
                    ForeColor = ColorTranslator.FromHtml(current ? "#FFFFFF" : "#CBD5E1"),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0),
                    UseVisualStyleBackColor = false
                };
                button.FlatAppearance.BorderSize = 0;
                sidebars[0].Controls.Add(button);
                y += 42;
            }
        }

        private static string GetPageName(Button button)
        {
            if (button.Name == "btnNewCheckout") return "Checkout";
            if (button.Name == "btnNewReservation") return "New reservation";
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

        internal static void Navigate(Form currentForm, string pageName, int? reservationId = null, int? checkoutId = null)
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
            if (checkoutId.HasValue && nextForm is ReturnForm returns && !returns.LoadCheckout(checkoutId.Value))
            {
                nextForm.Dispose();
                MessageBox.Show("This checkout is no longer active.", "Return", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (reservationId.HasValue && nextForm is CheckoutForm checkout &&
                !checkout.LoadReservation(reservationId.Value))
            {
                nextForm.Dispose();
                return;
            }
            nextForm.StartPosition = FormStartPosition.Manual;
            nextForm.Bounds = currentForm.WindowState == FormWindowState.Normal
                ? currentForm.Bounds : currentForm.RestoreBounds;
            nextForm.WindowState = currentForm.WindowState;
            nextForm.Show();
            nextForm.FormClosed += ExitSession;
            currentForm.FormClosed -= ExitSession;
            currentForm.Close();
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

            foreach (Form openForm in Application.OpenForms.Cast<Form>().ToArray())
            {
                if (openForm != loginForm)
                {
                    openForm.FormClosed -= ExitSession;
                    openForm.Close();
                }
            }
            Session.Clear();
            loginForm.ReturnToLogin();
        }
    }
}
