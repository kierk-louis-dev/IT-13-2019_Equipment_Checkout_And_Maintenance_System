using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class EquipmentHistoryForm : Form
    {
        internal static void LoadHistory(DataGridView grid, int equipmentId)
        {
            Dialogs.StyleGrid(grid);
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            foreach (string header in new[] { "When", "Change", "From", "To", "Reason", "By" })
                grid.Columns.Add(header, header);
            grid.Columns["When"].FillWeight = 95;
            grid.Columns["Reason"].FillWeight = 220;

            var users = new Dictionary<int, string>();
            foreach (User user in Repositories.RepositoryFactory.Users.GetAll())
                users[user.UserId] = user.Username;
            foreach (EquipmentHistory entry in EquipmentHistoryManager.GetByEquipment(equipmentId))
                grid.Rows.Add(entry.ChangedAt.ToString("g"), entry.ChangeType, entry.OldValue, entry.NewValue, entry.Reason,
                    users.ContainsKey(entry.UserId) ? users[entry.UserId] : entry.ChangeType == "Inventory snapshot" ? "System" : "Unknown");
            if (grid.Rows.Count == 0)
                grid.Rows.Add("", "No changes recorded yet", "", "", "", "");
        }

        private static DataGridView Table(TabControl tabs, string title, params string[] columns)
        {
            var page = new TabPage(title);
            var table = new DataGridView { Dock = DockStyle.Fill };
            Dialogs.StyleGrid(table);
            table.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            table.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            foreach (string column in columns) table.Columns.Add(column, column);
            page.Controls.Add(table);
            tabs.TabPages.Add(page);
            return table;
        }

        public EquipmentHistoryForm()
        {
            InitializeComponent();
        }

        private static void LoadUnitActivity(TabControl tabs, Equipment asset, Dictionary<int, string> serials)
        {
            var activity = Table(tabs, "Unit activity", "Date", "Unit ID", "Serial", "Reference", "Borrower", "Event", "Details");
            activity.Name = "dgvUnitActivity";
            activity.Columns["Date"].DefaultCellStyle.Format = "MMM d, yyyy";
            activity.Columns["Details"].FillWeight = 160;
            void Add(DateTime date, int number, string reference, string borrower, string action, string detail)
            {
                serials.TryGetValue(number, out var serial);
                activity.Rows.Add(date, $"{asset.AssetTag}-{number:D3}", serial ?? "—", reference, borrower, action, detail);
            }
            var borrowers = WorkflowData.Borrowers.GetAll().ToDictionary(b => b.BorrowerId, b => b.BorrowerCode + " • " + b.FullName);
            var returns = WorkflowData.Returns.GetAll().ToLookup(r => r.CheckoutId);
            foreach (var loan in WorkflowData.Checkouts.GetAll())
            foreach (var line in loan.Items.Where(i => i.EquipmentId == asset.EquipmentId))
            {
                borrowers.TryGetValue(loan.BorrowerId, out var borrower);
                string reference = "Checkout #" + loan.CheckoutId;
                foreach (int number in line.UnitNumbers)
                    Add(loan.CheckoutDate, number, reference, borrower, "Issued", line.ConditionAtCheckout.ToString());
                foreach (var receipt in returns[loan.CheckoutId])
                foreach (var assessment in receipt.Items.Where(a => a.EquipmentId == asset.EquipmentId))
                foreach (int number in line.StockNumbers(assessment.UnitNumber))
                    Add(receipt.ReturnedAt, number, reference, borrower, assessment.Missing ? "Lost" : "Returned",
                        assessment.ConditionAtReturn + " • Receipt #" + receipt.ReturnRecordId);
            }
            foreach (var order in WorkflowData.Maintenance.GetAll().Where(o => o.EquipmentId == asset.EquipmentId))
            foreach (int number in order.UnitNumbers)
            {
                string reference = "Work order #" + order.MaintenanceRequestId;
                Add(order.ReportedAt, number, reference, "—", "Service request", order.IssueDescription + " • " + ReportManager.SpaceOut(order.Status.ToString()));
                if (order.CompletedDate.HasValue)
                    Add(order.CompletedDate.Value, number, reference, "—", "Serviced", order.WorkPerformed);
            }
            if (activity.Rows.Count > 0)
                activity.Sort(activity.Columns["Date"], System.ComponentModel.ListSortDirection.Descending);
            else
                activity.Rows.Add(null, "No unit activity recorded");
        }

        public EquipmentHistoryForm(int equipmentId) : this()
        {
            LoadHistory(grid, equipmentId);
            Equipment item = new EquipmentManager().GetById(equipmentId);
            lblTitle.Text = item == null ? "Equipment history" : "History - " + item.AssetTag + " " + item.Name;

            var tabs = new TabControl { Bounds = grid.Bounds, Anchor = grid.Anchor };
            var changes = new TabPage("Changes");
            tabs.TabPages.Add(changes);
            grid.Parent = changes;
            grid.Dock = DockStyle.Fill;
            Controls.Add(tabs);
            if (item != null)
            {
                var purchases = Table(tabs, "Acquisitions", "Batch", "Qty", "Purchased", "Warranty ends", "Unit price (₱)", "Total (₱)", "Supplier", "Reference", "Location");
                var units = Table(tabs, "Units", "Unit ID", "Serial number", "Stock state", "Batch", "Purchased", "Warranty ends");
                var serials = new Dictionary<int, string>();
                var issued = WorkflowData.Checkouts.GetActive().SelectMany(c => c.Items)
                    .Where(i => i.EquipmentId == equipmentId).SelectMany(i => i.StockNumbers()).ToHashSet();
                var service = WorkflowData.Maintenance.GetAll().Where(m => m.EquipmentId == equipmentId &&
                    MaintenanceManager.Blocks(m, DateTime.Today)).SelectMany(m => m.UnitNumbers).ToHashSet();
                foreach (var b in AcquisitionManager.History(item))
                {
                    string code = b.OpeningBalance ? "Opening balance" : b.IsCorrection ? "Correction #" + b.AcquisitionId : b.BatchCode;
                    string date = b.PurchaseDate?.ToShortDateString() ?? "Unknown";
                    string warranty = b.WarrantyExpiry?.ToShortDateString() ?? "Unknown";
                    if (!b.IsCorrection) purchases.Rows.Add(code, b.Quantity, date, warranty, b.UnitCost?.ToString("N2") ?? "Unknown",
                        (b.UnitCost * b.Quantity)?.ToString("N2") ?? "Unknown", b.Supplier, b.Receipt, b.ReceivedAt);
                    for (int i = 0; i < b.Quantity; i++)
                    {
                        int n = b.FirstUnit + i;
                        serials[n] = b.Serials[i];
                        string state = b.States[i] != "Active" ? b.States[i] : issued.Contains(n) ? "Borrowed" :
                            service.Contains(n) ? "Maintenance" : "In stock";
                        units.Rows.Add($"{item.AssetTag}-{n:D3}", b.Serials[i] ?? "—", state, code, date, warranty);
                    }
                }
                LoadUnitActivity(tabs, item, serials);
            }
            FormNavigation.EnableFind(this);
            btnService.Click += (sender, args) =>
            {
                using (var viewer = new ServiceHistoryForm(equipmentId))
                    viewer.ShowDialog(this);
            };
            btnClose.Click += (sender, args) => Close();
            CancelButton = btnClose;
        }
    }
}
