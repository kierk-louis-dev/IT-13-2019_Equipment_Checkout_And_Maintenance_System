using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    public sealed class EquipmentCategoryManager
    {
        public IList<EquipmentCategory> GetAll()
        {
            return RepositoryFactory.EquipmentCategories.GetAll().OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <summary>Active entries, plus the one an item already uses so editing it stays possible.</summary>
        public IList<EquipmentCategory> GetSelectable(int currentId = 0)
        {
            return GetAll().Where(item => item.IsActive || item.EquipmentCategoryId == currentId).ToList();
        }

        public bool Save(EquipmentCategory item, out string error)
        {
            if (!ServiceGuard.RequireAdmin(out error))
                return false;
            if (item == null || string.IsNullOrWhiteSpace(item.Name))
            {
                error = "A category name is required.";
                return false;
            }
            item.Name = item.Name.Trim();
            item.Description = (item.Description ?? string.Empty).Trim();
            if (GetAll().Any(other => other.EquipmentCategoryId != item.EquipmentCategoryId &&
                string.Equals(other.Name, item.Name, StringComparison.OrdinalIgnoreCase)))
            {
                error = "That category name already exists.";
                return false;
            }
            return ServiceGuard.Save(() =>
            {
                if (item.EquipmentCategoryId == 0)
                    RepositoryFactory.EquipmentCategories.Add(item);
                else
                    RepositoryFactory.EquipmentCategories.Update(item);
            }, "The category", out error);
        }

        public bool SetActive(int id, bool active, out string error)
        {
            if (!ServiceGuard.RequireAdmin(out error))
                return false;
            EquipmentCategory item = RepositoryFactory.EquipmentCategories.GetById(id);
            if (item == null)
            {
                error = "Select a category first.";
                return false;
            }
            item.IsActive = active;
            return ServiceGuard.Save(() => RepositoryFactory.EquipmentCategories.Update(item), "The category", out error);
        }
    }
}
