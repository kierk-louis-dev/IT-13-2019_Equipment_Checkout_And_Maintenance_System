using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class CheckoutForm
    {
        private readonly TextBox activeSearch = new TextBox();
        private readonly ComboBox activeStatus = new ComboBox();
        private readonly DataGridView activeGrid = new DataGridView();
        private readonly Button printSelected = new Button();
        private readonly Button returnSelected = new Button();
        private readonly Label activeTitle = new Label();
        private readonly List<ActiveRow> activeRows = new List<ActiveRow>();

        private sealed class ActiveRow
        {
            public int Id;
            public string Borrower;
            public string Equipment;
            public DateTime Issued;
            public DateTime Due;
            public bool Overdue;
        }

        private int? SelectedActiveId => activeGrid.CurrentRow?.Tag as int?;

        private void InitializeActiveCheckouts()
        {
            var panel = new Panel { Name = "pnlActive", BackColor = Color.White,
                Bounds = new Rectangle(236, 530, 1018, 222) };
            Controls.Add(panel);
            activeTitle.SetBounds(20, 15, 188, 26);
            activeTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            activeSearch.Name = "txtActiveSearch";
            activeSearch.SetBounds(212, 13, 294, 24);
            activeSearch.PlaceholderText = "Borrower, ID, equipment or asset tag";
            activeSearch.AccessibleName = "Search active checkouts";
            activeStatus.Name = "cmbActiveStatus";
            activeStatus.AccessibleName = "Checkout status";
            activeStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            activeStatus.SetBounds(516, 13, 120, 24);
            activeStatus.Items.AddRange(new object[] { "All", "Active", "Overdue" });
            activeStatus.SelectedIndex = 0;

            printSelected.Name = "btnPrintSelected";
            printSelected.Text = "Print Checkout Slip";
            printSelected.SetBounds(648, 10, 170, 30);
            printSelected.BackColor = Color.White;
            printSelected.ForeColor = btnPrintSlip.ForeColor;
            printSelected.FlatStyle = FlatStyle.Flat;
            printSelected.FlatAppearance.BorderColor = dgvItems.GridColor;
            returnSelected.Name = "btnProceedReturn";
            returnSelected.Text = "Proceed to Return";
            returnSelected.SetBounds(828, 10, 170, 30);
            returnSelected.BackColor = btnConfirm.BackColor;
            returnSelected.ForeColor = Color.White;
            returnSelected.FlatStyle = FlatStyle.Flat;
            returnSelected.FlatAppearance.BorderSize = 0;

            activeGrid.Name = "dgvActiveCheckouts";
            activeGrid.SetBounds(20, 50, 978, 158);
            activeGrid.ReadOnly = true;
            activeGrid.AllowUserToAddRows = activeGrid.AllowUserToDeleteRows = false;
            activeGrid.MultiSelect = activeGrid.RowHeadersVisible = false;
            activeGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            activeGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            activeGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            activeGrid.BackgroundColor = Color.White;
            activeGrid.GridColor = dgvItems.GridColor;
            activeGrid.EnableHeadersVisualStyles = false;
            activeGrid.ColumnHeadersDefaultCellStyle = dgvItems.ColumnHeadersDefaultCellStyle.Clone();
            activeGrid.DefaultCellStyle = dgvItems.DefaultCellStyle.Clone();
            activeGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            string[] headers = { "ID", "Borrower", "Equipment and quantity", "Issued", "Due", "Status" };
            int[] weights = { 52, 220, 315, 105, 105, 90 };
            for (int i = 0; i < headers.Length; i++)
                activeGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = headers[i],
                    FillWeight = weights[i], SortMode = DataGridViewColumnSortMode.NotSortable });
            panel.Controls.AddRange(new Control[] { activeTitle, activeSearch, activeStatus,
                printSelected, returnSelected, activeGrid });

            activeSearch.TextChanged += (s, e) => FilterActive(SelectedActiveId);
            activeStatus.SelectedIndexChanged += (s, e) => FilterActive(SelectedActiveId);
            printSelected.Click += (s, e) => ShowSlip(SelectedActiveId);
            returnSelected.Click += ProceedToReturn;
            Activated += (s, e) => RefreshActiveCheckouts(SelectedActiveId);
        }

        private void RefreshActiveCheckouts(int? selectedId)
        {
            var borrowers = WorkflowData.Borrowers.GetAll().ToDictionary(b => b.BorrowerId);
            var equipment = WorkflowData.Equipment.GetAll().ToDictionary(item => item.EquipmentId);
            activeRows.Clear();
            foreach (var checkout in WorkflowData.Checkouts.GetActive().OrderByDescending(c => c.CheckoutId))
            {
                borrowers.TryGetValue(checkout.BorrowerId, out var borrower);
                var items = checkout.Items.Select(line =>
                {
                    string label = equipment.TryGetValue(line.EquipmentId, out var item)
                        ? item.AssetTag + " - " + item.Name : "Equipment #" + line.EquipmentId;
                    return label + " × " + line.Quantity + "  •  " + UnitTracking.Labels(item?.AssetTag, line.StockNumbers());
                });
                activeRows.Add(new ActiveRow {
                    Id = checkout.CheckoutId,
                    Borrower = borrower == null ? "Borrower #" + checkout.BorrowerId
                        : borrower.BorrowerCode + " - " + BorrowerManager.FormatNameForDisplay(borrower.FullName),
                    Equipment = string.Join(Environment.NewLine, items),
                    Issued = checkout.CheckoutDate, Due = checkout.DueDate, Overdue = checkout.IsOverdue()
                });
            }
            FilterActive(selectedId);
        }

        private void FilterActive(int? selectedId)
        {
            var terms = activeSearch.Text.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            activeGrid.Rows.Clear();
            foreach (var row in activeRows)
            {
                if (activeStatus.SelectedIndex == 1 && row.Overdue ||
                    activeStatus.SelectedIndex == 2 && !row.Overdue) continue;
                string text = "#" + row.Id + " " + row.Borrower + " " + row.Equipment;
                if (!terms.All(term => text.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)) continue;
                int index = activeGrid.Rows.Add(row.Id, row.Borrower, row.Equipment,
                    row.Issued.ToString("MMM d, yyyy"), row.Due.ToString("MMM d, yyyy"),
                    row.Overdue ? "Overdue" : "Active");
                var gridRow = activeGrid.Rows[index];
                gridRow.Tag = row.Id;
                gridRow.Cells[5].Style.ForeColor = row.Overdue ? Color.Firebrick : Color.DarkGreen;
                if (row.Id == selectedId) activeGrid.CurrentCell = gridRow.Cells[0];
            }
            activeTitle.Text = "Active Checkouts (" + activeGrid.Rows.Count + ")";
            printSelected.Enabled = returnSelected.Enabled = activeGrid.Rows.Count > 0;
        }

        private void ProceedToReturn(object sender, EventArgs e)
        {
            int? id = SelectedActiveId;
            if (!id.HasValue) return;
            if (dgvItems.Rows.Count > 0 && MessageBox.Show(
                "Going to Returns will discard the unfinished checkout above. Continue?",
                "Unfinished checkout", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            FormNavigation.Navigate(this, "Returns", checkoutId: id);
        }
    }
}
