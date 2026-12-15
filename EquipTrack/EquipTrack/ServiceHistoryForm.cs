using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class ServiceHistoryForm : Form
    {
        private readonly MaintenanceManager manager = new MaintenanceManager();
        private IList<Equipment> equipment;

        public ServiceHistoryForm()
        {
            InitializeComponent();
            if (!FormNavigation.IsDesignTime(this)) FormNavigation.EnableFind(this);
        }

        public ServiceHistoryForm(int? equipmentId) : this()
        {
            Dialogs.StyleGrid(dgvOrders);
            Dialogs.StyleGrid(dgvRecords);
            foreach (string header in new[] { "Order #", "Reported", "Issue", "Status", "Scheduled", "Technician" })
                dgvOrders.Columns.Add(header, header);
            foreach (string header in new[] { "Completed", "Order #", "Technician", "Vendor", "Cost", "Work performed" })
                dgvRecords.Columns.Add(header, header);
            dgvOrders.Columns["Issue"].FillWeight = 220;
            dgvRecords.Columns["Work performed"].FillWeight = 220;

            equipment = new EquipmentManager().GetAll().OrderBy(item => item.AssetTag).ToList();
            foreach (Equipment item in equipment)
                cmbEquipment.Items.Add(item.AssetTag + " - " + item.Name);
            cmbEquipment.SelectedIndexChanged += (sender, args) => ShowAsset();
            btnClose.Click += (sender, args) => Close();
            CancelButton = btnClose;

            for (int i = 0; i < equipment.Count; i++)
                if (equipment[i].EquipmentId == equipmentId)
                    cmbEquipment.SelectedIndex = i;
            if (cmbEquipment.SelectedIndex < 0 && equipment.Count > 0)
                cmbEquipment.SelectedIndex = 0;
        }

        private void ShowAsset()
        {
            if (cmbEquipment.SelectedIndex < 0)
                return;
            int id = equipment[cmbEquipment.SelectedIndex].EquipmentId;

            dgvOrders.Rows.Clear();
            foreach (MaintenanceRequest request in manager.GetAll().Where(item => item.EquipmentId == id))
                dgvOrders.Rows.Add(request.MaintenanceRequestId, request.ReportedAt.ToShortDateString(), UnitTracking.Labels(equipment[cmbEquipment.SelectedIndex].AssetTag, request.UnitNumbers) + " • " + request.IssueDescription,
                    ReportManager.SpaceOut(request.Status.ToString()), request.ScheduledDate?.ToShortDateString() ?? "-", request.AssignedTechnician);

            IList<MaintenanceRecord> records = manager.RecordsFor(id);
            dgvRecords.Rows.Clear();
            foreach (MaintenanceRecord record in records)
                dgvRecords.Rows.Add(record.CompletedDate.ToShortDateString(), record.MaintenanceRequestId, record.Technician,
                    record.Vendor, record.Cost.ToString("N2"), record.WorkPerformed);
            lblSummary.Text = records.Count + " completed repair(s), total cost " + records.Sum(item => item.Cost).ToString("N2");
        }
    }
}
