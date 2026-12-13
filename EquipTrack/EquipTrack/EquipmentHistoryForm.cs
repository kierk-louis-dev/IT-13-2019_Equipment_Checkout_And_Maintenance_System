using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Models;
using EquipTrack.Services;

namespace EquipTrack
{
    public partial class EquipmentHistoryForm : Form
    {
        public EquipmentHistoryForm()
        {
            InitializeComponent();
        }

        public EquipmentHistoryForm(int equipmentId) : this()
        {
            Dialogs.StyleGrid(grid);
            foreach (string header in new[] { "When", "Change", "From", "To", "Reason", "By" })
                grid.Columns.Add(header, header);
            grid.Columns["When"].FillWeight = 95;
            grid.Columns["Reason"].FillWeight = 220;

            Equipment item = new EquipmentManager().GetById(equipmentId);
            lblTitle.Text = item == null ? "Equipment history" : "History - " + item.AssetTag + " " + item.Name;

            var users = new Dictionary<int, string>();
            foreach (User user in Repositories.RepositoryFactory.Users.GetAll())
                users[user.UserId] = user.Username;
            foreach (EquipmentHistory entry in EquipmentHistoryManager.GetByEquipment(equipmentId))
                grid.Rows.Add(entry.ChangedAt.ToString("g"), entry.ChangeType, entry.OldValue, entry.NewValue, entry.Reason,
                    users.ContainsKey(entry.UserId) ? users[entry.UserId] : "-");
            if (grid.Rows.Count == 0)
                grid.Rows.Add("", "No changes recorded yet", "", "", "", "");

            btnService.Click += (sender, args) =>
            {
                using (var viewer = new ServiceHistoryForm(equipmentId))
                    viewer.ShowDialog(this);
            };
            btnClose.Click += (sender, args) => Close();
            CancelButton = btnClose;
        }
    }
}
