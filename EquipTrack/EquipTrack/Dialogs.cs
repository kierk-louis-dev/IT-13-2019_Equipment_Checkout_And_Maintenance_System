using System;
using System.Drawing;
using System.Windows.Forms;

namespace EquipTrack
{
    /// <summary>Small modal input dialogs in the application's style.</summary>
    internal static class Dialogs
    {
        internal struct Field
        {
            public string Label;
            public Control Input;

            public Field(string label, Control input)
            {
                Label = label;
                Input = input;
            }
        }

        public static TextBox TextInput(string value = null, int maxLength = 100)
        {
            return new TextBox { Text = value ?? string.Empty, MaxLength = maxLength, Height = 28 };
        }

        public static TextBox MultilineInput(string value = null)
        {
            return new TextBox { Text = value ?? string.Empty, Multiline = true, MaxLength = 500, Height = 56, ScrollBars = ScrollBars.Vertical };
        }

        /// <summary>
        /// Shows labelled inputs. apply returns null on success, or an error message which is
        /// shown while the dialog stays open. Returns true when apply succeeded.
        /// </summary>
        public static bool Show(IWin32Window owner, string title, string okText, Func<string> apply, params Field[] fields)
        {
            using (var dialog = new Form
            {
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                Font = new Font("Segoe UI", 9F),
                BackColor = ColorTranslator.FromHtml("#F5F6FA")
            })
            {
                int y = 14;
                foreach (Field field in fields)
                {
                    dialog.Controls.Add(new Label { Text = field.Label, Location = new Point(20, y), Size = new Size(420, 20) });
                    field.Input.Location = new Point(20, y + 22);
                    field.Input.Width = 420;
                    dialog.Controls.Add(field.Input);
                    y += 22 + field.Input.Height + 12;
                }

                var cancel = new Button { Text = "Cancel", Location = new Point(220, y + 6), Size = new Size(90, 34), DialogResult = DialogResult.Cancel };
                var ok = new Button
                {
                    Text = okText,
                    Location = new Point(320, y + 6),
                    Size = new Size(120, 34),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = ColorTranslator.FromHtml("#5B43B5"),
                    ForeColor = Color.White,
                    UseVisualStyleBackColor = false
                };
                ok.Click += (sender, args) =>
                {
                    string error;
                    try
                    {
                        error = apply();
                    }
                    catch (Exception ex)
                    {
                        error = ex.Message;
                    }
                    if (error != null)
                    {
                        MessageBox.Show(error, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    dialog.DialogResult = DialogResult.OK;
                };
                dialog.Controls.Add(cancel);
                dialog.Controls.Add(ok);
                dialog.CancelButton = cancel;
                dialog.ClientSize = new Size(460, y + 54);
                return dialog.ShowDialog(owner) == DialogResult.OK;
            }
        }

        /// <summary>Applies the shared grid look to a grid.</summary>
        public static void StyleGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.GridColor = ColorTranslator.FromHtml("#DDE1EB");
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#EFEBFA");
            grid.ColumnHeadersDefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#202536");
            grid.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#EFEBFA");
            grid.DefaultCellStyle.SelectionForeColor = ColorTranslator.FromHtml("#202536");
        }
    }
}
