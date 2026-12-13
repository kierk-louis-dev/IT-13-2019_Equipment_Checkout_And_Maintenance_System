using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class ReturnForm : Form
    {
        private readonly ReturnManager manager = new ReturnManager();
        private readonly CheckoutManager checkoutManager = new CheckoutManager();
        private Checkout selectedCheckout;
        private string photoPath;
        private bool syncing;

        public ReturnForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            colBack.DataSource = new[] { EquipmentCondition.Excellent, EquipmentCondition.Good,
                EquipmentCondition.Fair, EquipmentCondition.Damaged };
            colBack.ValueType = typeof(EquipmentCondition);

            btnFindCheckout.Click += FindCheckout;
            btnRecordReturn.Click += RecordReturn;
            btnAddPhoto.Click += AddPhoto;
            btnAddAccessory.Click += AddAccessory;
            btnOverdue.Click += (sender, args) =>
            {
                using (var dialog = new OverdueForm())
                    dialog.ShowDialog(this);
            };
            btnReview.Click += (sender, args) =>
            {
                using (var dialog = new DamageReviewForm())
                    dialog.ShowDialog(this);
            };
            cmbActive.SelectionChangeCommitted += (sender, args) =>
            {
                var option = cmbActive.SelectedItem as CheckoutOption;
                if (option != null)
                    ShowCheckout(option.Checkout);
            };
            dtpReturnDate.ValueChanged += (sender, args) => UpdateSummary();
            // Combo and check box cells only report a change once committed.
            dgvChecklist.CurrentCellDirtyStateChanged += CommitChoice;
            dgvAccessories.CurrentCellDirtyStateChanged += CommitChoice;
            dgvChecklist.CellValueChanged += ItemChanged;
            dgvAccessories.CellValueChanged += (sender, args) => UpdateSummary();
            txtFindCheckout.KeyDown += (sender, args) =>
            {
                if (args.KeyCode == Keys.Enter)
                {
                    args.SuppressKeyPress = true;
                    FindCheckout(sender, EventArgs.Empty);
                }
            };
            VisibleChanged += (sender, args) =>
            {
                if (Visible && selectedCheckout == null)
                {
                    LoadActive(manager.ActiveCheckouts());
                    cmbActive.SelectedIndex = -1;
                }
            };
            // Data binding picks the first entry when the form appears; clear it so any choice loads.
            Shown += (sender, args) =>
            {
                if (selectedCheckout == null)
                    cmbActive.SelectedIndex = -1;
            };

            ResetForm();
            FormNavigation.Wire(this);
        }

        private static void CommitChoice(object sender, EventArgs e)
        {
            var grid = (DataGridView)sender;
            if (grid.IsCurrentCellDirty && !(grid.CurrentCell is DataGridViewTextBoxCell))
                grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void LoadActive(IList<Checkout> checkouts)
        {
            cmbActive.DisplayMember = "Text";
            cmbActive.DataSource = checkouts.Select(item => new CheckoutOption(item, "#" + item.CheckoutId + "  " +
                (WorkflowData.Borrowers.GetById(item.BorrowerId)?.FullName ?? "Unknown borrower") +
                " - due " + item.DueDate.ToString("MMM d, yyyy") +
                (manager.OverdueDays(item, DateTime.Today) > 0 ? " (OVERDUE)" : string.Empty))).ToList();
        }

        private void ResetForm()
        {
            selectedCheckout = null;
            photoPath = null;
            txtFindCheckout.Clear();
            txtIssueNotes.Clear();
            txtDifferences.Clear();
            dgvChecklist.Rows.Clear();
            dgvAccessories.Rows.Clear();
            cmbAccessoryItem.DataSource = null;
            btnAddPhoto.Text = "Attach photo";
            btnRecordReturn.Enabled = false;
            btnAddAccessory.Enabled = false;
            lblActiveInfo.Text = "Find or choose an active checkout to begin a return.";
            lblPenalty.Text = string.Empty;
            chipOverdue.Text = "No checkout selected";
            dtpReturnDate.Value = DateTime.Today;
            LoadActive(manager.ActiveCheckouts());
            cmbActive.SelectedIndex = -1;
        }

        private void FindCheckout(object sender, EventArgs e)
        {
            IList<Checkout> matches = manager.FindActive(txtFindCheckout.Text);
            if (matches.Count == 0)
            {
                MessageBox.Show("No active checkout found. Search by checkout ID, borrower ID, or asset tag.",
                    "Checkout not found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            LoadActive(matches);
            ShowCheckout(matches[0]);
        }

        private void ShowCheckout(Checkout checkout)
        {
            selectedCheckout = checkout;
            photoPath = null;
            btnAddPhoto.Text = "Attach photo";
            txtIssueNotes.Clear();
            syncing = true;
            dgvChecklist.Rows.Clear();
            dgvAccessories.Rows.Clear();

            var choices = new List<ItemChoice>();
            foreach (CheckoutItem item in checkout.Items)
            {
                Equipment equipment = WorkflowData.Equipment.GetById(item.EquipmentId);
                string name = equipment?.Name ?? "Equipment #" + item.EquipmentId;
                choices.Add(new ItemChoice(item.EquipmentId, name));

                EquipmentCondition start = item.ConditionAtCheckout == EquipmentCondition.Missing
                    ? EquipmentCondition.Good : item.ConditionAtCheckout;
                int index = dgvChecklist.Rows.Add(name, item.Quantity, item.ConditionAtCheckout, start, false,
                    start == EquipmentCondition.Damaged ? "Under Maintenance" : "Available");
                dgvChecklist.Rows[index].Tag = item;

                IList<string> issued = checkoutManager.IssuedAccessories(checkout.CheckoutId, item.EquipmentId);
                // Older checkouts have no recorded list, so offer the usual parts as "Not issued".
                foreach (string accessory in issued ?? CheckoutManager.SuggestedAccessories(equipment?.Category))
                    AddAccessoryRow(item.EquipmentId, name, accessory, issued == null ? "Not issued" : null);
            }
            syncing = false;

            cmbAccessoryItem.DisplayMember = "Name";
            cmbAccessoryItem.DataSource = choices;
            Borrower borrower = WorkflowData.Borrowers.GetById(checkout.BorrowerId);
            lblActiveInfo.Text = string.Format("Checkout #{0} | {1} | Out {2:MMM d, yyyy} | Due {3:MMM d, yyyy}",
                checkout.CheckoutId, borrower?.FullName ?? "Unknown borrower", checkout.CheckoutDate, checkout.DueDate);
            dtpReturnDate.Value = DateTime.Today < checkout.CheckoutDate.Date ? checkout.CheckoutDate.Date : DateTime.Today;
            btnRecordReturn.Enabled = dgvChecklist.Rows.Count > 0;
            btnAddAccessory.Enabled = dgvChecklist.Rows.Count > 0;
            UpdateSummary();
        }

        private void AddAccessoryRow(int equipmentId, string itemName, string accessory, string result)
        {
            int index = dgvAccessories.Rows.Add(itemName, accessory, result);
            dgvAccessories.Rows[index].Tag = equipmentId;
        }

        private void AddAccessory(object sender, EventArgs e)
        {
            var item = cmbAccessoryItem.SelectedItem as ItemChoice;
            string name = txtAccessory.Text.Trim();
            if (item == null || name.Length == 0)
            {
                Warn("Choose an item and enter the accessory name.", "Validation");
                return;
            }
            AddAccessoryRow(item.Id, item.Name, name, null);
            txtAccessory.Clear();
            UpdateSummary();
        }

        private void ItemChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (syncing || e.RowIndex < 0)
                return;

            syncing = true;
            DataGridViewRow row = dgvChecklist.Rows[e.RowIndex];
            DataGridViewCell missing = row.Cells[colMissing.Index];
            DataGridViewCell status = row.Cells[colStatus.Index];
            bool damaged = (EquipmentCondition)row.Cells[colBack.Index].Value == EquipmentCondition.Damaged;

            if (e.ColumnIndex == colStatus.Index)
                missing.Value = Convert.ToString(status.Value) == "Lost";
            else if (e.ColumnIndex == colMissing.Index)
                status.Value = (bool)missing.Value ? "Lost" : damaged ? "Under Maintenance" : "Available";
            else if (e.ColumnIndex == colBack.Index && !(bool)missing.Value)
                status.Value = damaged ? "Under Maintenance" : "Available";

            syncing = false;
            UpdateSummary();
        }

        private List<ReturnLine> ReadLines()
        {
            var lines = new List<ReturnLine>();
            foreach (DataGridViewRow row in dgvChecklist.Rows)
            {
                var item = (CheckoutItem)row.Tag;
                string status = Convert.ToString(row.Cells[colStatus.Index].Value);
                var line = new ReturnLine
                {
                    EquipmentId = item.EquipmentId,
                    Missing = (bool)row.Cells[colMissing.Index].Value,
                    Condition = (EquipmentCondition)row.Cells[colBack.Index].Value,
                    NewStatus = status == "Lost" ? EquipmentStatus.Lost :
                        status == "Under Maintenance" ? EquipmentStatus.UnderMaintenance : EquipmentStatus.Available
                };
                foreach (DataGridViewRow accessory in dgvAccessories.Rows)
                {
                    if ((int)accessory.Tag != item.EquipmentId)
                        continue;
                    string result = Convert.ToString(accessory.Cells[colAccResult.Index].Value);
                    line.Accessories.Add(new AccessoryCheck
                    {
                        Name = Convert.ToString(accessory.Cells[colAccName.Index].Value),
                        Result = result == "Returned" ? AccessoryResult.Returned :
                            result == "Missing" ? AccessoryResult.Missing :
                            result == "Not issued" ? AccessoryResult.NotIssued : AccessoryResult.NotChecked
                    });
                }
                lines.Add(line);
            }
            return lines;
        }

        private void UpdateSummary()
        {
            if (selectedCheckout == null || syncing)
                return;

            var text = new List<string>();
            foreach (ReturnLine line in ReadLines())
            {
                DataGridViewRow row = dgvChecklist.Rows.Cast<DataGridViewRow>()
                    .First(entry => ((CheckoutItem)entry.Tag).EquipmentId == line.EquipmentId);
                var item = (CheckoutItem)row.Tag;
                string name = Convert.ToString(row.Cells[colItem.Index].Value);
                bool worse = line.Missing || line.Condition > item.ConditionAtCheckout;
                row.Cells[colBack.Index].Style.BackColor = worse ? ColorTranslator.FromHtml("#FEE2E2") : Color.White;

                string change = line.Missing ? "not returned" :
                    line.Condition == item.ConditionAtCheckout ? "no change (" + line.Condition + ")" :
                    item.ConditionAtCheckout + " -> " + line.Condition;
                text.Add(name + ": " + change);
                if (line.Missing)
                    continue;
                foreach (AccessoryCheck accessory in line.Accessories)
                {
                    if (accessory.Result == AccessoryResult.Missing)
                        text.Add("  Missing: " + accessory.Name);
                    else if (accessory.Result == AccessoryResult.NotChecked)
                        text.Add("  Not checked yet: " + accessory.Name);
                }
            }
            txtDifferences.Text = string.Join(Environment.NewLine, text);

            int days = manager.OverdueDays(selectedCheckout, dtpReturnDate.Value.Date);
            chipOverdue.Text = days > 0 ? "Overdue by " + days + " day(s)" : "On time";
            chipOverdue.BackColor = ColorTranslator.FromHtml(days > 0 ? "#FEE2E2" : "#D1FAE5");
            chipOverdue.ForeColor = ColorTranslator.FromHtml(days > 0 ? "#991B1B" : "#065F46");
            lblPenalty.Text = "Late penalty: " + manager.Penalty(selectedCheckout, dtpReturnDate.Value.Date).ToString("N2");
        }

        private void AddPhoto(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog
            {
                Title = "Select a return condition photo",
                Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp",
                CheckFileExists = true
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                photoPath = dialog.FileName;
                btnAddPhoto.Text = "Photo: " + System.IO.Path.GetFileName(photoPath);
            }
        }

        private void RecordReturn(object sender, EventArgs e)
        {
            if (selectedCheckout == null)
            {
                Warn("Find an active checkout first.", "No checkout selected");
                return;
            }

            dgvChecklist.EndEdit();
            dgvAccessories.EndEdit();
            List<ReturnLine> lines = ReadLines();
            DateTime date = dtpReturnDate.Value.Date;
            DateTime returnedAt = date == DateTime.Today ? DateTime.Now : date;

            decimal penalty;
            string error;
            if (!manager.RecordReturn(selectedCheckout.CheckoutId, returnedAt, lines, txtIssueNotes.Text.Trim(),
                photoPath, out penalty, out error))
            {
                Warn(error, "Return not recorded");
                return;
            }

            var message = new List<string> { "Return recorded and saved." };
            if (penalty > 0)
                message.Add("Late penalty: " + penalty.ToString("N2"));
            if (lines.Any(line => line.Missing || line.Condition == EquipmentCondition.Damaged ||
                line.Accessories.Any(a => a.Result == AccessoryResult.Missing)))
                message.Add("The issues were sent to Damage review.");

            var returned = new HashSet<int>(lines.Select(line => line.EquipmentId));
            List<string> waiting = new ReservationManager().PromotableWaitlist()
                .Where(item => returned.Contains(item.EquipmentId))
                .Select(item => "#" + item.ReservationId).ToList();
            if (waiting.Count > 0)
                message.Add("Waitlisted reservations ready to approve: " + string.Join(", ", waiting));

            ResetForm();
            MessageBox.Show(string.Join(Environment.NewLine, message), "Return complete",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void Warn(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private sealed class CheckoutOption
        {
            public Checkout Checkout { get; }
            public string Text { get; }

            public CheckoutOption(Checkout checkout, string text)
            {
                Checkout = checkout;
                Text = text;
            }
        }

        private sealed class ItemChoice
        {
            public int Id { get; }
            public string Name { get; }

            public ItemChoice(int id, string name)
            {
                Id = id;
                Name = name;
            }
        }
    }
}
