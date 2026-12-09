using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class EquipmentForm : Form
    {
        private readonly EquipmentManager equipmentManager = new EquipmentManager();

        public EquipmentForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            txtSearch.TextChanged += FilterChanged;
            cmbCategory.SelectedIndexChanged += FilterChanged;
            cmbLocation.SelectedIndexChanged += FilterChanged;
            cmbStatus.SelectedIndexChanged += FilterChanged;
            dgvEquipment.CellClick += EquipmentSelected;
            LoadEquipment();
            FormNavigation.Wire(this);
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            LoadEquipment();
        }

        private void LoadEquipment()
        {
            string search = txtSearch.Text.Trim();
            string category = cmbCategory.SelectedItem == null ? "All" : cmbCategory.SelectedItem.ToString();
            string location = cmbLocation.SelectedItem == null ? "All" : cmbLocation.SelectedItem.ToString();
            string statusText = cmbStatus.SelectedItem == null ? "All" : cmbStatus.SelectedItem.ToString();

            var items = equipmentManager.GetAll().Where(item =>
                string.IsNullOrWhiteSpace(search) ||
                item.AssetTag.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                item.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);

            if (!category.StartsWith("All", StringComparison.OrdinalIgnoreCase))
                items = items.Where(item => item.Category.Equals(category.TrimEnd('s'), StringComparison.OrdinalIgnoreCase) || item.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            if (!location.StartsWith("All", StringComparison.OrdinalIgnoreCase))
                items = items.Where(item => item.StorageLocation.Equals(location, StringComparison.OrdinalIgnoreCase));
            if (!statusText.StartsWith("All", StringComparison.OrdinalIgnoreCase))
                items = items.Where(item => item.Status.ToString().Equals(statusText, StringComparison.OrdinalIgnoreCase));

            dgvEquipment.Rows.Clear();
            foreach (Equipment item in items)
            {
                int rowIndex = dgvEquipment.Rows.Add(item.AssetTag, item.Name, item.Category, item.StorageLocation, item.Status.ToString());
                DataGridViewCellStyle statusStyle = dgvEquipment.Rows[rowIndex].Cells[4].Style;
                statusStyle.ForeColor = GetStatusColor(item.Status);
                statusStyle.SelectionForeColor = statusStyle.ForeColor;
            }
        }

        private static Color GetStatusColor(EquipmentStatus status)
        {
            switch (status)
            {
                case EquipmentStatus.Available:
                    return Color.FromArgb(6, 95, 70);
                case EquipmentStatus.Reserved:
                    return Color.FromArgb(91, 67, 181);
                case EquipmentStatus.CheckedOut:
                    return Color.FromArgb(30, 64, 175);
                case EquipmentStatus.UnderMaintenance:
                    return Color.FromArgb(146, 64, 14);
                case EquipmentStatus.Lost:
                    return Color.FromArgb(153, 27, 27);
                default:
                    return Color.FromArgb(32, 37, 54);
            }
        }

        private void EquipmentSelected(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvEquipment.Rows.Count)
                return;

            string assetTag = Convert.ToString(dgvEquipment.Rows[e.RowIndex].Cells[0].Value);
            Equipment item = equipmentManager.FindByAssetTag(assetTag);
            if (item == null)
                return;

            lblItemName.Text = item.Name;
            txtDAssettag.Text = item.AssetTag;
            txtDSerialnumber.Text = item.SerialNumber ?? "Not assigned";
            txtDBrandandmodel.Text = string.Format("{0} {1}", item.Brand, item.Model).Trim();
            txtDPurchasedate.Text = item.PurchaseDate.HasValue ? item.PurchaseDate.Value.ToShortDateString() : "Not recorded";
            txtDWarrantyexpiry.Text = item.WarrantyExpiry.HasValue ? item.WarrantyExpiry.Value.ToShortDateString() : "Not recorded";
            txtDStoragelocation.Text = item.StorageLocation;
            txtDCondition.Text = item.Condition.ToString();
        }
    }
}
