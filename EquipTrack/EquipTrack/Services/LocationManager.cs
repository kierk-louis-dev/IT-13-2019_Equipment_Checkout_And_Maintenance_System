using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    public sealed class LocationManager
    {
        public IList<Location> GetAll()
        {
            return RepositoryFactory.Locations.GetAll().OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <summary>Active entries, plus the one an item already uses so editing it stays possible.</summary>
        public IList<Location> GetSelectable(int currentId = 0)
        {
            return GetAll().Where(item => item.IsActive || item.LocationId == currentId).ToList();
        }

        public bool Save(Location item, out string error)
        {
            if (!ServiceGuard.RequireAdmin(out error))
                return false;
            if (item == null || string.IsNullOrWhiteSpace(item.Name))
            {
                error = "A location name is required.";
                return false;
            }
            item.Name = item.Name.Trim();
            item.Description = (item.Description ?? string.Empty).Trim();
            if (GetAll().Any(other => other.LocationId != item.LocationId &&
                string.Equals(other.Name, item.Name, StringComparison.OrdinalIgnoreCase)))
            {
                error = "That location name already exists.";
                return false;
            }
            return ServiceGuard.Save(() =>
            {
                if (item.LocationId == 0)
                    RepositoryFactory.Locations.Add(item);
                else
                    RepositoryFactory.Locations.Update(item);
            }, "The location", out error);
        }

        public bool SetActive(int id, bool active, out string error)
        {
            if (!ServiceGuard.RequireAdmin(out error))
                return false;
            Location item = RepositoryFactory.Locations.GetById(id);
            if (item == null)
            {
                error = "Select a location first.";
                return false;
            }
            item.IsActive = active;
            return ServiceGuard.Save(() => RepositoryFactory.Locations.Update(item), "The location", out error);
        }
    }
}
