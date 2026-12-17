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
        private int? sourceCheckoutId;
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

            dgvChecklist.Columns.Add(new DataGridViewCheckBoxColumn { Name = "StillOut", HeaderText = "Still out?",
                ReadOnly = false, FillWeight = 12, SortMode = DataGridViewColumnSortMode.NotSortable });
            InitializeAssessment();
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
            dtpReturnDate.ValueChanged += (sender, args) => UpdateSummary();
            // Combo and check box cells only report a change once committed.
            dgvChecklist.CurrentCellDirtyStateChanged += CommitChoice;
            dgvAccessories.CurrentCellDirtyStateChanged += CommitChoice;
            dgvChecklist.CellValueChanged += ItemChanged;
            dgvAccessories.CellValueChanged += (sender, args) => UpdateSummary();
            ResetForm();
            InitializeReturnHistory();
            FormNavigation.Wire(this);
        }

        private static void CommitChoice(object sender, EventArgs e)
        {
            var grid = (DataGridView)sender;
            if (grid.IsCurrentCellDirty && !(grid.CurrentCell is DataGridViewTextBoxCell))
                grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void ResetForm()
        {
            ClearAssessment();
            sourceCheckoutId = null;
            LoadOptions();
        }

        private void ClearAssessment()
        {
            ShowPicker(true);
            selectedCheckout = null;
            photoPath = null;
            btnMarkAll.Enabled = false;
            txtAccessory.Clear();
            chipOverdue.BackColor = Color.WhiteSmoke;
            chipOverdue.ForeColor = Color.DimGray;
            txtIssueNotes.Clear();
            txtDifferences.Clear();
            dgvChecklist.Rows.Clear();
            dgvAccessories.Rows.Clear();
            cmbAccessoryItem.DataSource = null;
            btnAddPhoto.Text = "Attach photo";
            btnRecordReturn.Enabled = false;
            btnAddAccessory.Enabled = false;
            lblActiveInfo.Text = "Select an active checkout to begin a return.";
            lblPenalty.Text = string.Empty;
            chipOverdue.Text = "No checkout selected";
            dtpReturnDate.Value = DateTime.Today;
        }

        internal bool LoadCheckout(int checkoutId)
        {
            var option = (options ?? new CheckoutOption[0])
                .FirstOrDefault(item => item.Checkout.CheckoutId == checkoutId);
            if (option == null) return false;
            sourceCheckoutId = checkoutId;
            SelectCheckout(option);
            return true;
        }

        private void ShowCheckout(Checkout checkout)
        {
            if (selectedCheckout?.CheckoutId == checkout.CheckoutId) return;
            ShowPicker(false);
            selectedCheckout = checkout;
            txtAccessory.Clear();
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
                string name = equipment == null ? "Equipment #" + item.EquipmentId : equipment.AssetTag + " - " + equipment.Name;
                choices.Add(new ItemChoice(item.EquipmentId, name));
                var labels = equipment == null ? new Dictionary<int, string>() : UnitTracking.UnitLabels(equipment);

                EquipmentCondition start = item.ConditionAtCheckout == EquipmentCondition.Missing
                    ? EquipmentCondition.Good : item.ConditionAtCheckout;
                foreach (int number in item.OutstandingNumbers ?? Enumerable.Range(1, item.Quantity).ToArray())
                {
                    int physical = item.StockNumbers(number).FirstOrDefault();
                    string label = (labels.TryGetValue(physical, out var identifier) ? identifier : "Unit ID not recorded") + " | " + name;
                    int index = dgvChecklist.Rows.Add(label, 1, item.ConditionAtCheckout, start, false,
                        start == EquipmentCondition.Damaged ? "Under Maintenance" : "Available", false);
                    dgvChecklist.Rows[index].Tag = item;
                    dgvChecklist.Rows[index].Cells[colItem.Index].Tag = number;
                }

                IList<string> issued = checkoutManager.IssuedAccessories(checkout.CheckoutId, item.EquipmentId);
                // Older checkouts have no recorded list, so offer the usual parts as "Not issued".
                foreach (string accessory in issued ?? CheckoutManager.SuggestedAccessories(equipment?.Category))
                    AddAccessoryRow(item.EquipmentId, name, accessory, issued == null ? "Not issued" : null);
            }
            syncing = false;

            cmbAccessoryItem.DisplayMember = "Name";
            cmbAccessoryItem.DataSource = choices;
            Borrower borrower = WorkflowData.Borrowers.GetById(checkout.BorrowerId);
            lblActiveInfo.Text = $"#{checkout.CheckoutId}   {borrower?.BorrowerCode}   {(borrower != null ? BorrowerManager.FormatNameForDisplay(borrower.FullName) : string.Empty)}    |    {borrower?.ContactNumber}" +
                Environment.NewLine + $"{borrower?.DepartmentOrClass}    |    Out {checkout.CheckoutDate:MMM d, yyyy}    |    Due {checkout.DueDate:MMM d, yyyy}";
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

            UpdateSummary();
        }

        private List<ReturnLine> ReadLines()
        {
            var lines = new List<ReturnLine>();
            var assigned = new HashSet<int>(dgvChecklist.Rows.Cast<DataGridViewRow>()
                .Where(row => Convert.ToBoolean(row.Cells["StillOut"].Value))
                .Select(row => ((CheckoutItem)row.Tag).EquipmentId));
            foreach (DataGridViewRow row in dgvChecklist.Rows)
            {
                var item = (CheckoutItem)row.Tag;
                string status = Convert.ToString(row.Cells[colStatus.Index].Value);
                var line = new ReturnLine
                {
                    UnitNumber = (int)row.Cells[colItem.Index].Tag,
                    StillOut = Convert.ToBoolean(row.Cells["StillOut"].Value),
                    EquipmentId = item.EquipmentId,
                    Missing = (bool)row.Cells[colMissing.Index].Value,
                    Condition = (EquipmentCondition)row.Cells[colBack.Index].Value,
                    NewStatus = status == "Lost" ? EquipmentStatus.Lost :
                        status == "Under Maintenance" ? EquipmentStatus.UnderMaintenance : EquipmentStatus.Available
                };
                if (line.Missing && item.UnitNumbers.Length >= line.UnitNumber) line.LostStockNumber = item.UnitNumbers[line.UnitNumber - 1];
                if (!line.StillOut && !line.Missing && assigned.Add(item.EquipmentId))
                foreach (DataGridViewRow accessory in dgvAccessories.Rows)
                {
                    if ((int)accessory.Tag != item.EquipmentId)
                        continue;
                    string result = Convert.ToString(accessory.Cells[colAccResult.Index].Value);
                    line.Accessories.Add(new AccessoryCheck
                    {
                        Name = Convert.ToString(accessory.Cells[colAccName.Index].Value),
                        Result = line.Missing && result != "Not issued" ? AccessoryResult.NotChecked :
                            result == "Returned" ? AccessoryResult.Returned :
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

            RefreshAssessment();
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
            if (!manager.Validate(selectedCheckout, returnedAt, lines, txtIssueNotes.Text.Trim(), out error))
            {
                Warn(error, "Check return details");
                return;
            }
            if (!ConfirmAssessment(returnedAt, lines)) return;
            if (!manager.RecordReturn(selectedCheckout.CheckoutId, returnedAt, lines, txtIssueNotes.Text.Trim(),
                photoPath, out penalty, out error))
            {
                Warn(error, "Return not recorded");
                return;
            }

            int outstanding = lines.Count(l => l.StillOut);
            var message = new List<string> { outstanding == 0 ? "Return recorded and saved." :
                "Partial return saved. " + outstanding + " unit(s) remain on this checkout." };
            if (penalty > 0)
                message.Add("Late penalty: ₱" + penalty.ToString("N2"));
            if (lines.Where(l => !l.StillOut).Any(line => line.Missing || line.Condition == EquipmentCondition.Damaged ||
                line.Accessories.Any(a => a.Result == AccessoryResult.Missing)))
                message.Add("The issues were sent to Damage review.");

            var returned = new HashSet<int>(lines.Select(line => line.EquipmentId));
            List<string> waiting = new ReservationManager().PromotableWaitlist()
                .Where(item => returned.Contains(item.EquipmentId))
                .Select(item => "#" + item.ReservationId).ToList();
            if (waiting.Count > 0)
                message.Add("Waitlisted reservations ready to confirm: " + string.Join(", ", waiting));

            int completedId = selectedCheckout.CheckoutId;
            bool backToCheckout = sourceCheckoutId == selectedCheckout.CheckoutId;
            ResetForm();
            message.Add("Preview the return receipt for printing?");
            if (MessageBox.Show(string.Join(Environment.NewLine, message), "Return complete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                PrintReceipt(WorkflowData.Returns.GetAll().OrderByDescending(r => r.ReturnRecordId).First(r => r.CheckoutId == completedId));
            if (backToCheckout)
                FormNavigation.Navigate(this, "Checkout");
        }

        private static void Warn(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private sealed class CheckoutOption
        {
            public string Person { get; set; }
            public string Assets { get; set; }
            public Checkout Checkout { get; }
            public string Text { get; }

            public override string ToString() => Text;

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
