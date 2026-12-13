using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EquipTrack
{
    /// <summary>Small modal "type to search, pick a row" dialog used by the checkout screen.</summary>
    internal static class SearchPicker
    {
        internal sealed class Column<T>
        {
            public string Header;
            public Func<T, string> Value;
            public int Width;

            public Column(string header, int width, Func<T, string> value)
            {
                Header = header;
                Width = width;
                Value = value;
            }
        }

        /// <summary>
        /// Shows every item whose searchable text contains what the user types (case-insensitive,
        /// all words must match). Returns the chosen item, or null when cancelled.
        /// </summary>
        public static T Pick<T>(IWin32Window owner, string title, string prompt, IList<T> items,
            Func<T, string> searchText, string initialText, params Column<T>[] columns) where T : class
        {
            int totalWidth = columns.Sum(column => column.Width) + 40;
            using (var dialog = new Form
            {
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                Font = new Font("Segoe UI", 9F),
                BackColor = ColorTranslator.FromHtml("#F5F6FA"),
                ClientSize = new Size(Math.Max(560, totalWidth), 420)
            })
            {
                var lblPrompt = new Label { Text = prompt, Location = new Point(16, 14), Size = new Size(dialog.ClientSize.Width - 32, 20) };
                var txtSearch = new TextBox { Location = new Point(16, 38), Width = dialog.ClientSize.Width - 32, Text = initialText ?? string.Empty };
                var grid = new DataGridView
                {
                    Location = new Point(16, 72),
                    Size = new Size(dialog.ClientSize.Width - 32, 284),
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    RowHeadersVisible = false,
                    MultiSelect = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };
                foreach (Column<T> column in columns)
                    grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = column.Header, Width = column.Width });

                var lblCount = new Label { Location = new Point(16, 364), Size = new Size(260, 20), ForeColor = Color.FromArgb(71, 85, 105) };
                var cancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(dialog.ClientSize.Width - 216, 372),
                    Size = new Size(90, 34),
                    DialogResult = DialogResult.Cancel
                };
                var select = new Button
                {
                    Text = "Select",
                    Location = new Point(dialog.ClientSize.Width - 116, 372),
                    Size = new Size(100, 34),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = ColorTranslator.FromHtml("#5B43B5"),
                    ForeColor = Color.White,
                    UseVisualStyleBackColor = false
                };
                select.FlatAppearance.BorderSize = 0;
                dialog.Controls.AddRange(new Control[] { lblPrompt, txtSearch, grid, lblCount, cancel, select });
                dialog.CancelButton = cancel;

                Action refresh = () =>
                {
                    string[] words = txtSearch.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    List<T> matches = items.Where(item =>
                    {
                        string haystack = searchText(item) ?? string.Empty;
                        return words.All(word => haystack.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0);
                    }).ToList();

                    grid.Rows.Clear();
                    foreach (T match in matches)
                    {
                        int index = grid.Rows.Add(columns.Select(column => (object)(column.Value(match) ?? string.Empty)).ToArray());
                        grid.Rows[index].Tag = match;
                    }
                    lblCount.Text = matches.Count + (matches.Count == 1 ? " match" : " matches");
                    if (grid.Rows.Count > 0)
                        grid.CurrentCell = grid.Rows[0].Cells[0];
                };

                T chosen = null;
                Func<bool> choose = () =>
                {
                    if (grid.CurrentRow == null || grid.CurrentRow.Tag == null)
                        return false;
                    chosen = (T)grid.CurrentRow.Tag;
                    dialog.DialogResult = DialogResult.OK;
                    return true;
                };

                txtSearch.TextChanged += (sender, args) => refresh();
                txtSearch.KeyDown += (sender, args) =>
                {
                    if (args.KeyCode == Keys.Enter)
                    {
                        args.SuppressKeyPress = true;
                        choose();
                    }
                    else if (args.KeyCode == Keys.Down && grid.Rows.Count > 0)
                    {
                        args.SuppressKeyPress = true;
                        grid.Focus();
                    }
                };
                grid.KeyDown += (sender, args) =>
                {
                    if (args.KeyCode == Keys.Enter)
                    {
                        args.SuppressKeyPress = true;
                        choose();
                    }
                };
                grid.CellDoubleClick += (sender, args) =>
                {
                    if (args.RowIndex >= 0)
                        choose();
                };
                select.Click += (sender, args) =>
                {
                    if (!choose())
                        MessageBox.Show(dialog, "Select a row first.", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                };

                dialog.Shown += (sender, args) =>
                {
                    txtSearch.Focus();
                    txtSearch.SelectionStart = txtSearch.TextLength;
                };
                refresh();
                return dialog.ShowDialog(owner) == DialogResult.OK ? chosen : null;
            }
        }
    }
}
