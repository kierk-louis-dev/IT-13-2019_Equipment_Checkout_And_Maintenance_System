using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class DamageReviewForm : Form
    {
        private readonly ReturnManager manager = new ReturnManager();

        public DamageReviewForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            chkResolved.CheckedChanged += (sender, args) => LoadReports();
            grid.SelectionChanged += (sender, args) => ShowSelected();
            btnStartReview.Click += StartReview;
            btnResolve.Click += Resolve;
            // Rows can only be selected once the grid is on screen.
            Shown += (sender, args) => LoadReports();
            FormClosed += (sender, args) => SetPhoto(null);
            FormNavigation.Wire(this);
        }

        private void LoadReports()
        {
            int? selected = SelectedId();
            Dictionary<int, string> equipment = WorkflowData.Equipment.GetAll().ToDictionary(item => item.EquipmentId, item => item.Name);
            grid.DataSource = manager.DamageReports(chkResolved.Checked).Select(item => new
            {
                item.DamageReportId,
                Equipment = equipment.ContainsKey(item.EquipmentId) ? equipment[item.EquipmentId] : "Unknown",
                Checkout = item.CheckoutId,
                Reported = item.ReportedAt.ToShortDateString(),
                item.Status,
                item.Charge
            }).ToList();
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (selected.HasValue && (int)row.Cells["DamageReportId"].Value == selected.Value)
                    grid.CurrentCell = row.Cells[0];
            }
            ShowSelected();
        }

        private int? SelectedId()
        {
            if (grid.SelectedRows.Count == 0 || grid.Columns["DamageReportId"] == null)
                return null;
            return (int)grid.SelectedRows[0].Cells["DamageReportId"].Value;
        }

        private void ShowSelected()
        {
            int? id = SelectedId();
            DamageReport report = id.HasValue ? WorkflowData.DamageReports.GetById(id.Value) : null;
            txtDescription.Text = report?.Description ?? string.Empty;
            txtResolution.Text = report?.ResolutionNotes ?? string.Empty;
            numCharge.Value = Math.Min(numCharge.Maximum, Math.Max(0, report?.Charge ?? 0));
            btnStartReview.Enabled = report != null && report.Status == ReturnManager.Open;
            btnResolve.Enabled = report != null && report.Status == ReturnManager.UnderReview;
            txtResolution.ReadOnly = numCharge.ReadOnly = !btnResolve.Enabled;
            numCharge.Enabled = btnResolve.Enabled;

            ReturnRecord record = report?.CheckoutId == null ? null : WorkflowData.Returns.GetAll()
                .Where(item => item.CheckoutId == report.CheckoutId && (item.Items.Count == 0 || item.Items.Any(a => a.EquipmentId == report.EquipmentId)))
                .OrderBy(item => Math.Abs((item.ReturnedAt - report.ReportedAt).TotalSeconds)).FirstOrDefault();
            SetPhoto(record?.PhotoPath);
        }

        private void SetPhoto(string path)
        {
            Image old = picPhoto.Image;
            picPhoto.Image = null;
            old?.Dispose();
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                return;
            try
            {
                using (Image source = Image.FromFile(path))
                    picPhoto.Image = new Bitmap(source);
            }
            catch (Exception ex) when (ex is OutOfMemoryException || ex is ArgumentException || ex is IOException)
            {
                // GDI+ reports an unreadable image this way; show no preview.
            }
        }

        private void StartReview(object sender, EventArgs e)
        {
            int? id = SelectedId();
            string error;
            if (!manager.StartReview(id ?? 0, out error))
            {
                MessageBox.Show(error, "Review not started", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadReports();
        }

        private void Resolve(object sender, EventArgs e)
        {
            int? id = SelectedId();
            string error;
            if (!manager.Resolve(id ?? 0, txtResolution.Text, numCharge.Value, out error))
            {
                MessageBox.Show(error, "Report not resolved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadReports();
            MessageBox.Show("Report resolved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
