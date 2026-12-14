using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class CategoryForm : Form
    {
        private readonly EquipmentCategoryManager manager = new EquipmentCategoryManager();
        private readonly DepartmentManager departments = new DepartmentManager();
        private readonly DataGridView departmentGrid = new DataGridView();
        private EquipmentCategory selected;

        public CategoryForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            Dialogs.StyleGrid(grid);
            grid.Columns.Add("EntryName", "Name");
            grid.Columns.Add("Description", "Description");
            grid.Columns.Add("State", "State");
            grid.CellClick += (sender, e) =>
            {
                if (e.RowIndex >= 0)
                    Edit(grid.Rows[e.RowIndex].Tag as EquipmentCategory);
            };
            btnSave.Click += SaveEntry;
            btnNew.Click += (sender, e) => Edit(null);
            btnToggleActive.Click += ToggleActive;
            btnAddDepartment.Click += AddDepartment;
            btnRemoveDepartment.Click += RemoveDepartment;
            txtNewDepartment.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    AddDepartment(sender, e);
                }
            };
            AddDepartmentTable();
            LoadDepartments();
            LoadEntries();
            Edit(null);
            FormNavigation.Wire(this);
        }

        // Splits the left side: categories on top, departments / classes below.
        // Must run before FormNavigation.Wire so that resizing also scales these controls.
        private void AddDepartmentTable()
        {
            int bottom = grid.Bottom;
            grid.Height = grid.Height / 2 - 6;

            var title = new Label
            {
                Text = "Departments / classes",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                Bounds = new System.Drawing.Rectangle(grid.Left, grid.Bottom + 12, grid.Width, 26)
            };
            departmentGrid.Bounds = new System.Drawing.Rectangle(grid.Left, title.Bottom + 6,
                grid.Width, bottom - title.Bottom - 6);
            Dialogs.StyleGrid(departmentGrid);
            departmentGrid.Columns.Add("DepartmentName", "Name");
            Controls.Add(title);
            Controls.Add(departmentGrid);
        }

        private static void Highlight(DataGridView table, string name)
        {
            foreach (DataGridViewRow row in table.Rows)
            {
                if (!string.Equals(Convert.ToString(row.Cells[0].Value), name, StringComparison.OrdinalIgnoreCase))
                    continue;
                table.CurrentCell = row.Cells[0]; // also scrolls to the row
                row.Selected = true;
                return;
            }
        }

        private static void ShowSuccess(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadDepartments()
        {
            cboDepartment.BeginUpdate();
            cboDepartment.Items.Clear();
            departmentGrid.Rows.Clear();
            foreach (Department item in departments.GetAll())
            {
                cboDepartment.Items.Add(item);
                departmentGrid.Rows.Add(item.Name);
            }
            cboDepartment.DisplayMember = nameof(Department.Name);
            cboDepartment.EndUpdate();
            cboDepartment.SelectedIndex = -1;
            btnRemoveDepartment.Enabled = cboDepartment.Items.Count > 0;
        }

        private void AddDepartment(object sender, EventArgs e)
        {
            string error;
            if (!departments.Add(txtNewDepartment.Text, out error))
            {
                MessageBox.Show(error, "Department not added", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Same spacing clean-up the service applies before saving.
            string name = string.Join(" ", txtNewDepartment.Text.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
            txtNewDepartment.Clear();
            LoadDepartments();
            Highlight(departmentGrid, name);
            ShowSuccess("\"" + name + "\" was added to departments / classes.");
        }

        private void RemoveDepartment(object sender, EventArgs e)
        {
            var item = cboDepartment.SelectedItem as Department;
            if (item == null)
            {
                MessageBox.Show("Select a department or class to remove.", "Nothing selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Remove \"" + item.Name + "\" from the department / class list?", "Remove department",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string error;
            if (!departments.Remove(item.DepartmentId, out error))
            {
                MessageBox.Show(error, "Department not removed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadDepartments();
            ShowSuccess("\"" + item.Name + "\" was removed from departments / classes.");
        }

        private void LoadEntries()
        {
            grid.Rows.Clear();
            foreach (EquipmentCategory item in manager.GetAll())
            {
                int index = grid.Rows.Add(item.Name, item.Description, item.IsActive ? "Active" : "Inactive");
                grid.Rows[index].Tag = item;
            }
        }

        private void Edit(EquipmentCategory item)
        {
            selected = item;
            txtName.Text = item?.Name ?? string.Empty;
            txtDescription.Text = item?.Description ?? string.Empty;
            btnToggleActive.Enabled = item != null;
            btnToggleActive.Text = item != null && !item.IsActive ? "Reactivate" : "Deactivate";
            if (item == null)
                grid.ClearSelection();
        }

        private void SaveEntry(object sender, EventArgs e)
        {
            var item = new EquipmentCategory
            {
                EquipmentCategoryId = selected?.EquipmentCategoryId ?? 0,
                IsActive = selected?.IsActive ?? true,
                Name = txtName.Text,
                Description = txtDescription.Text
            };
            string error;
            string action = selected == null ? "added" : "updated";
            bool saved = manager.Save(item, out error); // also trims item.Name
            Finish(saved, error, item.Name, action);
        }

        private void ToggleActive(object sender, EventArgs e)
        {
            if (selected == null)
                return;
            string error;
            string name = selected.Name;
            string action = selected.IsActive ? "deactivated" : "reactivated";
            bool saved = manager.SetActive(selected.EquipmentCategoryId, !selected.IsActive, out error);
            Finish(saved, error, name, action);
        }

        private void Finish(bool saved, string error, string name, string action)
        {
            if (!saved)
            {
                MessageBox.Show(error, "Category not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadEntries();
            Edit(null);
            Highlight(grid, name);
            ShowSuccess("Category \"" + name + "\" was " + action + ".");
        }
    }
}
