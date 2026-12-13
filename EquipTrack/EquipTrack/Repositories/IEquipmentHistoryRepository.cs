using System.Collections.Generic;
using EquipTrack.Models;

namespace EquipTrack.Repositories
{
    public interface IEquipmentHistoryRepository : IRepository<EquipmentHistory>
    {
        IList<EquipmentHistory> GetByEquipment(int equipmentId);
    }
}
