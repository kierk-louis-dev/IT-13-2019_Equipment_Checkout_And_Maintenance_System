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
            LoadDepartments();
            LoadEntries();
            Edit(null);
            FormNavigation.Wire(this);
        }

        private void LoadDepartments()
        {
            cboDepartment.BeginUpdate();
            cboDepartment.Items.Clear();
            foreach (Department item in departments.GetAll())
                cboDepartment.Items.Add(item);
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
            txtNewDepartment.Clear();
            LoadDepartments();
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
            Finish(manager.Save(item, out error), error);
        }

        private void ToggleActive(object sender, EventArgs e)
        {
            if (selected == null)
                return;
            string error;
            bool saved = manager.SetActive(selected.EquipmentCategoryId, !selected.IsActive, out error);
            Finish(saved, error);
        }

        private void Finish(bool saved, string error)
        {
            if (!saved)
            {
                MessageBox.Show(error, "Category not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadEntries();
            Edit(null);
        }
    }
}
