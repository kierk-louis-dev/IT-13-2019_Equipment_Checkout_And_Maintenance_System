using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public sealed partial class BorrowerForm : Form
    {
        private readonly BorrowerManager manager = new BorrowerManager();
        private int? selectedBorrowerId;
        private readonly TextBox search = new TextBox { Name = "txtSearch", PlaceholderText = "Find borrower by ID, name, department or contact" };
        private readonly Label matches = new Label { TextAlign = System.Drawing.ContentAlignment.MiddleRight };

        public BorrowerForm()
        {
            InitializeComponent();
            cboDepartment.Items.AddRange(BorrowerManager.Departments.ToArray());
            if (FormNavigation.IsDesignTime(this))
                return;

            Dialogs.StyleGrid(grid);
            Dialogs.StyleGrid(dgvHistory);
            foreach (string header in new[] { "Borrower ID", "Full name", "Department / class", "Contact", "Limit", "Standing" })
                grid.Columns.Add(header, header);
            foreach (string header in new[] { "Checkout #", "Equipment", "Checked out", "Due", "Returned" })
                dgvHistory.Columns.Add(header, header);

            btnSave.Click += SaveBorrower;
            btnClear.Click += (sender, e) => ClearInputs();
            btnSuspend.Click += (sender, e) => ChangeEligibility(false);
            btnReinstate.Click += (sender, e) => ChangeEligibility(true);
            search.SetBounds(748, 27, 370, 26);
            matches.SetBounds(1120, 26, 134, 26);
            Controls.AddRange(new Control[] { search, matches });
            search.TextChanged += (s, e) => FilterBorrowers();
            grid.CellClick += SelectBorrower;
            // Tidy what was typed as soon as the person leaves a field, so it looks the same as it will once saved.
            foreach (TextBox nameBox in new[] { txtLastName, txtFirstName, txtMiddleName })
            {
                TextBox box = nameBox;
                box.Leave += (s, e) => box.Text = BorrowerManager.ProperCase(box.Text);
            }
            txtContact.Leave += (s, e) =>
            {
                string formatted, problem;
                if (BorrowerManager.TryFormatContact(txtContact.Text, out formatted, out problem))
                    txtContact.Text = formatted;
            };
            LoadBorrowers();
            ClearInputs();
            FormNavigation.Wire(this);
        }

        private void LoadBorrowers()
        {
            grid.Rows.Clear();
            foreach (Borrower borrower in manager.GetAll())
            {
                string standing = !borrower.IsActive ? "Inactive" : borrower.IsEligible ? "Eligible" : "Suspended";
                int effectiveLimit = manager.EffectiveBorrowingLimit(borrower);
                string limit = effectiveLimit == 0 ? "No limit" : effectiveLimit.ToString();
                int index = grid.Rows.Add(borrower.BorrowerCode, BorrowerManager.FormatNameForDisplay(borrower.FullName),
                    borrower.DepartmentOrClass, BorrowerManager.FormatContactForDisplay(borrower.ContactNumber), limit, standing);
                grid.Rows[index].Tag = borrower.BorrowerId;
            }
            FilterBorrowers();
        }

        private void FilterBorrowers()
        {
            var words = search.Text.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            grid.CurrentCell = null;
            int visible = 0;
            foreach (DataGridViewRow row in grid.Rows)
            {
                string text = string.Join(" ", row.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value));
                row.Visible = words.All(w => text.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0);
                if (row.Visible) visible++;
            }
            matches.Text = visible == 0 ? "No matches" : $"{visible} of {grid.Rows.Count} borrowers";
        }

        private void SelectBorrower(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !(grid.Rows[e.RowIndex].Tag is int)) return;
            ShowBorrower((int)grid.Rows[e.RowIndex].Tag);
        }

        private void ShowBorrower(int borrowerId)
        {
            Borrower borrower = manager.GetById(borrowerId);
            if (borrower == null) return;
            selectedBorrowerId = borrower.BorrowerId;
            txtCode.Text = borrower.BorrowerCode;
            string last, first, middle;
            BorrowerManager.SplitName(borrower.FullName, out last, out first, out middle);
            txtLastName.Text = BorrowerManager.ProperCase(last);
            txtFirstName.Text = BorrowerManager.ProperCase(first);
            txtMiddleName.Text = BorrowerManager.ProperCase(middle);
            cboDepartment.SelectedIndex = cboDepartment.Items.IndexOf(borrower.DepartmentOrClass ?? string.Empty);
            txtContact.Text = BorrowerManager.FormatContactForDisplay(borrower.ContactNumber);
            SetBorrowingLimitRange(new PolicyManager().Get().DefaultBorrowingLimit, borrower.BorrowingLimit);
            numLimit.Enabled = true;
            chkActive.Checked = borrower.IsActive;
            btnSuspend.Enabled = borrower.IsEligible;
            btnReinstate.Enabled = !borrower.IsEligible;
            ShowHistory(borrower);
            ShowStanding(borrower);
        }

        private void ShowHistory(Borrower borrower)
        {
            Dictionary<int, string> names = EquipmentNames();
            dgvHistory.Rows.Clear();
            foreach (Checkout checkout in manager.CheckoutHistory(borrower.BorrowerId))
                dgvHistory.Rows.Add(checkout.CheckoutId, string.Join(", ", checkout.Items.Select(line => EquipmentName(names, line.EquipmentId))),
                    checkout.CheckoutDate.ToShortDateString(), checkout.DueDate.ToShortDateString(),
                    checkout.ActualReturnDate?.ToShortDateString() ?? (checkout.IsOverdue() ? "Overdue" : "Not yet"));
        }

        private void ShowStanding(Borrower borrower)
        {
            Dictionary<int, string> names = EquipmentNames();
            var lines = new List<string>();
            lines.Add(BorrowerManager.FormatNameForDisplay(borrower.FullName) + " (" + borrower.BorrowerCode + ")");
            lines.Add(!borrower.IsActive ? "INACTIVE" : borrower.IsEligible ? "Eligible" : "SUSPENDED" +
                (borrower.SuspendedAt.HasValue ? " since " + borrower.SuspendedAt.Value.ToShortDateString() : string.Empty));
            int effectiveLimit = manager.EffectiveBorrowingLimit(borrower);
            string limit = effectiveLimit == 0 ? "No limit" : effectiveLimit.ToString();
            lines.Add("Active checkouts: " + manager.ActiveCheckoutCount(borrower.BorrowerId) + " of " + limit);
            lines.Add("Can check out now: " + (manager.IsEligibleForCheckout(borrower) ? "Yes" : "No"));

            Section(lines, "Overdue items", new ReturnManager().OverdueCheckouts().Where(item => item.BorrowerId == borrower.BorrowerId)
                .SelectMany(item => item.Items.Select(line => line.Quantity + " × " + EquipmentName(names, line.EquipmentId) + " - " + item.OverdueDays() + " day(s) late")));
            Section(lines, "Unresolved damage", manager.UnresolvedDamage(borrower.BorrowerId)
                .Select(item => EquipmentName(names, item.EquipmentId) + " - " + item.Description + " (" + item.Status + ")"));
            Section(lines, "Active reservations", manager.ActiveReservations(borrower.BorrowerId)
                .Select(item => EquipmentName(names, item.EquipmentId) + " - " + item.PickupDate.ToShortDateString() + " (" + item.Status + ")"));
            Section(lines, "Suspension log", manager.StandingHistory(borrower));
            txtStanding.Text = string.Join(Environment.NewLine, lines);
        }

        private static void Section(List<string> lines, string heading, IEnumerable<string> entries)
        {
            lines.Add(string.Empty);
            lines.Add(heading.ToUpperInvariant());
            int before = lines.Count;
            lines.AddRange(entries);
            if (lines.Count == before)
                lines.Add("None");
        }

        private static Dictionary<int, string> EquipmentNames()
        {
            return new EquipmentManager().GetAll().ToDictionary(item => item.EquipmentId, item => item.Name);
        }

        private static string EquipmentName(Dictionary<int, string> names, int id)
        {
            string name;
            return names.TryGetValue(id, out name) ? name : "Equipment #" + id;
        }

        private void SaveBorrower(object sender, EventArgs e)
        {
            string fullName, nameError;
            if (!BorrowerManager.TryComposeName(txtLastName.Text, txtFirstName.Text, txtMiddleName.Text, out fullName, out nameError))
            {
                MessageBox.Show(nameError, "Borrower not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (string.IsNullOrWhiteSpace(txtLastName.Text) ? txtLastName : txtFirstName).Focus();
                return;
            }

            if (!selectedBorrowerId.HasValue)
                txtCode.Text = manager.NextBorrowerCode(); // IDs are handed out automatically

            var borrower = new Borrower
            {
                BorrowerId = selectedBorrowerId ?? 0,
                BorrowerCode = txtCode.Text,
                FullName = fullName,
                DepartmentOrClass = cboDepartment.SelectedItem as string,
                ContactNumber = txtContact.Text,
                BorrowingLimit = (int)numLimit.Value,
                IsActive = chkActive.Checked
            };
            string error;
            if (!manager.Save(borrower, out error))
            {
                MessageBox.Show(error, "Borrower not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadBorrowers();
            ShowBorrower(borrower.BorrowerId);
            lblMessage.Text = "Borrower saved.";
            lblMessage.ForeColor = System.Drawing.Color.DarkGreen;
        }

        private void ChangeEligibility(bool reinstate)
        {
            if (!selectedBorrowerId.HasValue)
                return;
            int id = selectedBorrowerId.Value;
            var reason = Dialogs.MultilineInput();
            string action = reinstate ? "Reinstate" : "Suspend";
            if (!Dialogs.Show(this, action + " borrower", action, () =>
                {
                    string error;
                    bool done = reinstate ? manager.Reinstate(id, reason.Text, out error) : manager.Suspend(id, reason.Text, out error);
                    return done ? null : error;
                },
                new Dialogs.Field("Reason (required)", reason)))
                return;
            LoadBorrowers();
            ShowBorrower(id);
        }

        private void SetBorrowingLimitRange(int policyMaximum, int currentLimit)
        {
            int displayedLimit = policyMaximum == 0
                ? currentLimit
                : Math.Min(policyMaximum, currentLimit == 0 ? policyMaximum : currentLimit);
            numLimit.Minimum = 0;
            numLimit.Maximum = int.MaxValue;
            numLimit.Value = 0;
            numLimit.Minimum = policyMaximum == 0 ? 0 : 1;
            numLimit.Maximum = policyMaximum == 0 ? int.MaxValue : policyMaximum;
            numLimit.Value = displayedLimit;
        }

        private void ClearInputs()
        {
            selectedBorrowerId = null;
            txtCode.Text = manager.NextBorrowerCode();
            txtLastName.Clear(); txtFirstName.Clear(); txtMiddleName.Clear();
            cboDepartment.SelectedIndex = -1; txtContact.Clear();
            int policyMaximum = new PolicyManager().Get().DefaultBorrowingLimit;
            SetBorrowingLimitRange(policyMaximum, policyMaximum);
            numLimit.Enabled = true;
            chkActive.Checked = true;
            btnSuspend.Enabled = btnReinstate.Enabled = false;
            lblMessage.Text = string.Empty;
            dgvHistory.Rows.Clear();
            txtStanding.Text = "Select a borrower to see their standing.";
            grid.ClearSelection();
        }
    }
}
