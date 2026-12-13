using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class ReportsForm : Form
    {
        private readonly ReportManager reportManager = new ReportManager();
        private ReportTable current;
        private Font boldFont;
        private int printRowIndex;
        private int printPageNumber;
        private bool loadingFilters;

        public ReportsForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            cmbReport.Items.AddRange(ReportManager.ReportNames);
            cmbReport.SelectedIndexChanged += (sender, args) => { LoadFilterOptions(); ShowReport(); };
            foreach (ComboBox box in new[] { cmbCategory, cmbLocation, cmbStatus })
                box.SelectedIndexChanged += FilterChanged;
            dtpFrom.ValueChanged += FilterChanged;
            dtpTo.ValueChanged += FilterChanged;
            btnClearFilters.Click += (sender, args) => { LoadFilterOptions(); ShowReport(); };
            btnExport.Click += ExportCsv;
            btnPrint.Click += PrintReport;
            cmbReport.SelectedIndex = 0;
            FormNavigation.Wire(this);
        }

        // ------------------------------------------------------------------ filters

        private sealed class Option
        {
            public int? Id;
            public string Value;
            public string Text;

            public override string ToString()
            {
                return Text;
            }
        }

        private void LoadFilterOptions()
        {
            loadingFilters = true;
            int report = cmbReport.SelectedIndex;

            Fill(cmbCategory, "All categories", new EquipmentCategoryManager().GetAll()
                .Select(item => new Option { Id = item.EquipmentCategoryId, Text = item.Name }));
            Fill(cmbLocation, "All locations", new LocationManager().GetAll()
                .Select(item => new Option { Id = item.LocationId, Text = item.Name }));
            Fill(cmbStatus, "All statuses", ReportManager.StatusOptions(report)
                .Select(item => new Option { Value = item, Text = ReportManager.SpaceOut(item) }));

            dtpFrom.Value = DateTime.Today.AddDays(-29);
            dtpTo.Value = DateTime.Today;
            dtpFrom.Checked = false;
            dtpTo.Checked = false;
            dtpFrom.Enabled = dtpTo.Enabled = ReportManager.SupportsDates(report);
            loadingFilters = false;
        }

        private static void Fill(ComboBox box, string allText, IEnumerable<Option> options)
        {
            box.Items.Clear();
            box.Items.Add(new Option { Text = allText });
            foreach (Option option in options)
                box.Items.Add(option);
            box.SelectedIndex = 0;
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (!loadingFilters)
                ShowReport();
        }

        private ReportFilter ReadFilter()
        {
            bool dates = ReportManager.SupportsDates(cmbReport.SelectedIndex);
            return new ReportFilter
            {
                From = dates && dtpFrom.Checked ? dtpFrom.Value.Date : (DateTime?)null,
                To = dates && dtpTo.Checked ? dtpTo.Value.Date : (DateTime?)null,
                CategoryId = (cmbCategory.SelectedItem as Option)?.Id,
                LocationId = (cmbLocation.SelectedItem as Option)?.Id,
                Status = (cmbStatus.SelectedItem as Option)?.Value
            };
        }

        /// <summary>Added to the summary so printed pages say what they were filtered by.</summary>
        private string DescribeFilter(ReportFilter filter)
        {
            var parts = new List<string>();
            if (filter.From.HasValue) parts.Add("from " + filter.From.Value.ToShortDateString());
            if (filter.To.HasValue) parts.Add("to " + filter.To.Value.ToShortDateString());
            if (filter.CategoryId.HasValue) parts.Add(cmbCategory.Text);
            if (filter.LocationId.HasValue) parts.Add(cmbLocation.Text);
            if (filter.Status != null) parts.Add(cmbStatus.Text);
            return parts.Count == 0 ? string.Empty : "  |  Filter: " + string.Join(", ", parts);
        }

        // ------------------------------------------------------------------ display

        private void ShowReport()
        {
            ReportFilter filter = ReadFilter();
            if (!filter.ValidDates)
            {
                current = null;
                dgvReport.Rows.Clear();
                dgvReport.Columns.Clear();
                lblSummary.ForeColor = Color.DarkRed;
                lblSummary.Text = "The From date must be on or before the To date.";
                return;
            }
            try
            {
                current = reportManager.Build(cmbReport.SelectedIndex, filter);
            }
            catch (Exception ex)
            {
                current = null;
                dgvReport.Rows.Clear();
                MessageBox.Show("The report could not be built: " + ex.Message, "Report failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            current.Summary += DescribeFilter(filter);

            dgvReport.SuspendLayout();
            dgvReport.Columns.Clear();
            dgvReport.Rows.Clear();
            for (int i = 0; i < current.Headers.Length; i++)
            {
                var column = new DataGridViewTextBoxColumn
                {
                    HeaderText = current.Headers[i],
                    Name = "reportCol" + i,
                    FillWeight = current.Weights[i],
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                if (current.NumericColumns.Contains(i))
                {
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                dgvReport.Columns.Add(column);
            }

            if (current.Rows.Count == 0)
            {
                var message = new object[current.Headers.Length];
                message[0] = current.EmptyMessage;
                for (int i = 1; i < message.Length; i++)
                    message[i] = string.Empty;
                dgvReport.Rows.Add(message);
            }
            else
            {
                if (boldFont == null)
                    boldFont = new Font(dgvReport.Font, FontStyle.Bold);
                foreach (string[] row in current.Rows)
                {
                    int index = dgvReport.Rows.Add(row.Cast<object>().ToArray());
                    DataGridViewRow gridRow = dgvReport.Rows[index];
                    if (row[0] == "Total")
                    {
                        gridRow.DefaultCellStyle.Font = boldFont;
                        gridRow.DefaultCellStyle.BackColor = Color.FromArgb(239, 235, 250);
                    }
                    foreach (DataGridViewCell cell in gridRow.Cells)
                    {
                        string text = Convert.ToString(cell.Value);
                        if (text.StartsWith("Overdue", StringComparison.Ordinal) || text.StartsWith("Past due", StringComparison.Ordinal))
                        {
                            cell.Style.ForeColor = Color.FromArgb(153, 27, 27);
                            cell.Style.SelectionForeColor = cell.Style.ForeColor;
                        }
                    }
                }
            }

            dgvReport.ClearSelection();
            dgvReport.ResumeLayout();
            lblSummary.ForeColor = Color.FromArgb(32, 37, 54);
            lblSummary.Text = current.Summary;
        }

        // ------------------------------------------------------------------ export

        private static string CsvCell(string value)
        {
            value = value ?? string.Empty;
            // Stop spreadsheet programs from running text that starts like a formula.
            if (value.Length > 0 && (value[0] == '=' || value[0] == '+' || value[0] == '@'))
                value = "'" + value;
            bool quote = value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0;
            value = value.Replace("\"", "\"\"");
            return quote ? "\"" + value + "\"" : value;
        }

        private static string FileSafe(string value)
        {
            foreach (char invalid in Path.GetInvalidFileNameChars())
                value = value.Replace(invalid, '_');
            return value.Replace(' ', '_');
        }

        private bool HasReportData()
        {
            if (current != null && current.Rows.Count > 0)
                return true;
            MessageBox.Show("This report has no data yet.", "Nothing to export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        internal static void SaveCsv(ReportTable table, string path)
        {
            var builder = new StringBuilder();
            builder.AppendLine(string.Join(",", table.Headers.Select(CsvCell)));
            foreach (string[] row in table.Rows)
                builder.AppendLine(string.Join(",", row.Select(CsvCell)));
            File.WriteAllText(path, builder.ToString(), new UTF8Encoding(true));
        }

        private void ExportCsv(object sender, EventArgs e)
        {
            if (!HasReportData())
                return;

            using (var dialog = new SaveFileDialog
            {
                Title = "Export report",
                Filter = "CSV file (*.csv)|*.csv",
                FileName = FileSafe(current.Title) + "_" + DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".csv"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    SaveCsv(current, dialog.FileName);
                    MessageBox.Show("Report exported to:\n" + dialog.FileName, "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("The report could not be exported: " + ex.Message, "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ------------------------------------------------------------------ print

        private void PrintReport(object sender, EventArgs e)
        {
            if (!HasReportData())
                return;

            try
            {
                using (var document = new PrintDocument())
                using (var preview = new PrintPreviewDialog())
                {
                    document.DocumentName = "EquipTrack - " + current.Title;
                    document.DefaultPageSettings.Landscape = true;
                    document.BeginPrint += (s, args) => { printRowIndex = 0; printPageNumber = 0; };
                    document.PrintPage += PrintPage;
                    preview.Document = document;
                    preview.StartPosition = FormStartPosition.CenterParent;
                    preview.Size = new Size(1000, 720);
                    preview.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("The report could not be printed: " + ex.Message, "Print failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle area = e.MarginBounds;
            printPageNumber++;

            using (var titleFont = new Font("Segoe UI", 15F, FontStyle.Bold))
            using (var smallFont = new Font("Segoe UI", 8.5F))
            using (var headFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (var cellFont = new Font("Segoe UI", 8.5F))
            using (var left = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center })
            using (var right = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Far })
            using (var linePen = new Pen(Color.FromArgb(200, 205, 220)))
            using (var headBrush = new SolidBrush(Color.FromArgb(239, 235, 250)))
            {
                int y = area.Top;
                g.DrawString("EquipTrack - " + current.Title, titleFont, Brushes.Black, area.Left, y);
                y += (int)titleFont.GetHeight(g) + 2;
                g.DrawString("Generated " + DateTime.Now.ToString("g", CultureInfo.CurrentCulture) + "   |   " + current.Summary, smallFont, Brushes.DimGray, area.Left, y);
                y += (int)smallFont.GetHeight(g) + 12;

                float totalWeight = current.Weights.Sum();
                int count = current.Headers.Length;
                var widths = new int[count];
                for (int i = 0; i < count; i++)
                    widths[i] = (int)(area.Width * current.Weights[i] / totalWeight);

                const int rowHeight = 24;
                int x = area.Left;
                g.FillRectangle(headBrush, area.Left, y, area.Width, rowHeight);
                for (int i = 0; i < count; i++)
                {
                    var cell = new Rectangle(x + 4, y, widths[i] - 8, rowHeight);
                    g.DrawString(current.Headers[i], headFont, Brushes.Black, cell, current.NumericColumns.Contains(i) ? right : left);
                    x += widths[i];
                }
                y += rowHeight;
                g.DrawLine(linePen, area.Left, y, area.Right, y);

                while (printRowIndex < current.Rows.Count && y + rowHeight <= area.Bottom - 24)
                {
                    string[] row = current.Rows[printRowIndex];
                    Font font = row[0] == "Total" ? headFont : cellFont;
                    x = area.Left;
                    for (int i = 0; i < count; i++)
                    {
                        var cell = new Rectangle(x + 4, y, widths[i] - 8, rowHeight);
                        g.DrawString(row[i], font, Brushes.Black, cell, current.NumericColumns.Contains(i) ? right : left);
                        x += widths[i];
                    }
                    y += rowHeight;
                    g.DrawLine(linePen, area.Left, y, area.Right, y);
                    printRowIndex++;
                }

                g.DrawString("Page " + printPageNumber, smallFont, Brushes.DimGray, area.Right - 50, area.Bottom);
            }

            e.HasMorePages = printRowIndex < current.Rows.Count;
        }
    }
}
