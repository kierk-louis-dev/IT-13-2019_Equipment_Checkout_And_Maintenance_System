using System;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class ReturnForm : Form
    {
        private Checkout selectedCheckout;
        private string photoPath;

        public ReturnForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            ConfigureChecklist();
            btnRecordReturn.Enabled = false;
            btnFindCheckout.Click += FindCheckout;
            btnRecordReturn.Click += RecordReturn;
            btnAddPhoto.Click += AddPhoto;
            txtFindCheckout.KeyDown += (sender, args) =>
            {
                if (args.KeyCode == Keys.Enter)
                {
                    args.SuppressKeyPress = true;
                    FindCheckout(sender, EventArgs.Empty);
                }
            };
            FormNavigation.Wire(this);
        }

        private void ConfigureChecklist()
        {
            dgvChecklist.Columns.Clear();
            dgvChecklist.ReadOnly = false;
            dgvChecklist.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Equipment", HeaderText = "Equipment / accessory", ReadOnly = true, FillWeight = 38
            });
            dgvChecklist.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CheckoutCondition", HeaderText = "At checkout", ReadOnly = true, FillWeight = 18
            });
            var returnedCondition = new DataGridViewComboBoxColumn
            {
                Name = "ReturnCondition", HeaderText = "At return", FillWeight = 25,
                DataSource = Enum.GetValues(typeof(EquipmentCondition))
            };
            dgvChecklist.Columns.Add(returnedCondition);
            dgvChecklist.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Missing", HeaderText = "Missing?", FillWeight = 14
            });
            foreach (DataGridViewColumn column in dgvChecklist.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            dgvChecklist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void FindCheckout(object sender, EventArgs e)
        {
            string query = txtFindCheckout.Text.Trim();
            selectedCheckout = null;
            btnRecordReturn.Enabled = false;
            if (int.TryParse(query, out int checkoutId))
                selectedCheckout = InMemoryStore.Checkouts.FirstOrDefault(item => item.CheckoutId == checkoutId && !item.ActualReturnDate.HasValue);

            if (selectedCheckout == null && !string.IsNullOrWhiteSpace(query))
            {
                Borrower borrower = InMemoryStore.Borrowers.FirstOrDefault(item =>
                    string.Equals(item.BorrowerCode, query, StringComparison.OrdinalIgnoreCase));
                if (borrower != null)
                    selectedCheckout = InMemoryStore.Checkouts.FirstOrDefault(item => item.BorrowerId == borrower.UserId && !item.ActualReturnDate.HasValue);
            }

            dgvChecklist.Rows.Clear();
            photoPath = null;
            btnAddPhoto.Text = "Attach photo";
            if (selectedCheckout == null)
            {
                lblActiveInfo.Text = "No active checkout found. Search by checkout ID or borrower ID.";
                chipOverdue.Text = "No checkout selected";
                MessageBox.Show(lblActiveInfo.Text, "Checkout not found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Borrower selectedBorrower = InMemoryStore.Borrowers.FirstOrDefault(item => item.UserId == selectedCheckout.BorrowerId);
            Equipment firstEquipment = selectedCheckout.Items.Select(checkoutItem =>
                InMemoryStore.Equipment.FirstOrDefault(item => item.EquipmentId == checkoutItem.EquipmentId)).FirstOrDefault(item => item != null);
            lblActiveInfo.Text = string.Format("Checkout #{0} | {1} | {2} | Checked out {3:MMM d, yyyy} | Due {4:MMM d, yyyy}",
                selectedCheckout.CheckoutId, selectedBorrower?.FullName ?? "Unknown borrower",
                firstEquipment?.Name ?? "No equipment details", selectedCheckout.CheckoutDate, selectedCheckout.DueDate);
            chipOverdue.Text = selectedCheckout.IsOverdue()
                ? "Overdue by " + selectedCheckout.OverdueDays() + " day(s)"
                : "On time";
            chipOverdue.BackColor = selectedCheckout.IsOverdue()
                ? System.Drawing.ColorTranslator.FromHtml("#FEE2E2")
                : System.Drawing.ColorTranslator.FromHtml("#D1FAE5");
            chipOverdue.ForeColor = selectedCheckout.IsOverdue()
                ? System.Drawing.ColorTranslator.FromHtml("#991B1B")
                : System.Drawing.ColorTranslator.FromHtml("#065F46");
            dtpReturnDate.Value = DateTime.Today < selectedCheckout.CheckoutDate.Date ? selectedCheckout.CheckoutDate.Date : DateTime.Today;

            foreach (CheckoutItem checkoutItem in selectedCheckout.Items)
            {
                Equipment equipment = InMemoryStore.Equipment.FirstOrDefault(item => item.EquipmentId == checkoutItem.EquipmentId);
                int rowIndex = dgvChecklist.Rows.Add(equipment?.Name ?? "Equipment #" + checkoutItem.EquipmentId,
                    checkoutItem.ConditionAtCheckout, checkoutItem.ConditionAtCheckout, false);
                dgvChecklist.Rows[rowIndex].Tag = checkoutItem;
            }

            if (dgvChecklist.Rows.Count == 0)
                MessageBox.Show("This checkout has no equipment items to assess.", "Missing checkout details",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                btnRecordReturn.Enabled = true;
        }

        private void AddPhoto(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog
            {
                Title = "Select a return condition photo",
                Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp|All files|*.*",
                CheckFileExists = true
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                photoPath = dialog.FileName;
                btnAddPhoto.Text = "Photo attached: " + System.IO.Path.GetFileName(photoPath);
            }
        }

        private void RecordReturn(object sender, EventArgs e)
        {
            if (selectedCheckout == null)
            {
                MessageBox.Show("Find an active checkout first.", "No checkout selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvChecklist.EndEdit();
            string requestedStatusText = cmbNewStatus.SelectedItem?.ToString() ?? "Available";
            EquipmentStatus requestedStatus = requestedStatusText == "Under Maintenance" ? EquipmentStatus.UnderMaintenance :
                requestedStatusText == "Lost" ? EquipmentStatus.Lost : EquipmentStatus.Available;
            var assessments = new System.Collections.Generic.List<ReturnItemAssessment>();
            foreach (DataGridViewRow row in dgvChecklist.Rows)
            {
                CheckoutItem checkoutItem = row.Tag as CheckoutItem;
                if (checkoutItem == null)
                    continue;
                bool missing = requestedStatus == EquipmentStatus.Lost ||
                    (row.Cells["Missing"].Value is bool && (bool)row.Cells["Missing"].Value);
                object value = row.Cells["ReturnCondition"].Value;
                EquipmentCondition condition = value is EquipmentCondition ? (EquipmentCondition)value : EquipmentCondition.Good;
                assessments.Add(new ReturnItemAssessment
                {
                    EquipmentId = checkoutItem.EquipmentId,
                    ConditionAtReturn = missing ? EquipmentCondition.Missing : condition,
                    Missing = missing
                });
            }

            string issueType = cmbIssueType.SelectedItem?.ToString() ?? "No issue";
            if (issueType == "No issue" && requestedStatus == EquipmentStatus.Lost)
                issueType = "Loss";
            else if (issueType == "No issue" && assessments.Any(item => item.Missing))
                issueType = "Missing accessory";
            else if (issueType == "No issue" && assessments.Any(item => item.ConditionAtReturn == EquipmentCondition.Damaged))
                issueType = "Damage";

            string error;
            if (!new CheckoutManager().RecordReturn(selectedCheckout, dtpReturnDate.Value.Date, requestedStatus,
                issueType, txtIssueNotes.Text.Trim(), photoPath,
                assessments, out error))
            {
                MessageBox.Show(error, "Return not recorded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Return recorded and saved.", "Return complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            selectedCheckout = null;
            btnRecordReturn.Enabled = false;
            txtFindCheckout.Clear();
            txtIssueNotes.Clear();
            dgvChecklist.Rows.Clear();
            lblActiveInfo.Text = "Find an active checkout to begin a return.";
            chipOverdue.Text = "No checkout selected";
            btnAddPhoto.Text = "Attach photo";
            photoPath = null;
        }
    }
}
