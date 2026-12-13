using System;
using System.Collections.Generic;
using System.Linq;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    public static class EquipmentHistoryManager
    {
        public static void Log(int equipmentId, string changeType, string oldValue, string newValue, string reason)
        {
            RepositoryFactory.EquipmentHistory.Add(new EquipmentHistory
            {
                EquipmentId = equipmentId,
                ChangeType = changeType,
                OldValue = oldValue ?? string.Empty,
                NewValue = newValue ?? string.Empty,
                Reason = reason ?? string.Empty,
                UserId = Session.CurrentUserId,
                ChangedAt = DateTime.Now
            });
        }

        public static IList<EquipmentHistory> GetByEquipment(int equipmentId)
        {
            return RepositoryFactory.EquipmentHistory.GetByEquipment(equipmentId);
        }
    }
}
