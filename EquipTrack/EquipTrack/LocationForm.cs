using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class LocationForm : Form
    {
        private readonly LocationManager manager = new LocationManager();
        private Location selected;

        public LocationForm()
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
                    Edit(grid.Rows[e.RowIndex].Tag as Location);
            };
            btnSave.Click += SaveEntry;
            btnNew.Click += (sender, e) => Edit(null);
            btnToggleActive.Click += ToggleActive;
            LoadEntries();
            Edit(null);
            FormNavigation.Wire(this);
        }

        private void LoadEntries()
        {
            grid.Rows.Clear();
            foreach (Location item in manager.GetAll())
            {
                int index = grid.Rows.Add(item.Name, item.Description, item.IsActive ? "Active" : "Inactive");
                grid.Rows[index].Tag = item;
            }
        }

        private void Edit(Location item)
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
            var item = new Location
            {
                LocationId = selected?.LocationId ?? 0,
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
            bool saved = manager.SetActive(selected.LocationId, !selected.IsActive, out error);
            Finish(saved, error);
        }

        private void Finish(bool saved, string error)
        {
            if (!saved)
            {
                MessageBox.Show(error, "Location not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadEntries();
            Edit(null);
        }
    }
}
