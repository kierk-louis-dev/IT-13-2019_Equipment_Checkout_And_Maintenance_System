using System.Collections.Generic;
using EquipTrack.Models;

namespace EquipTrack.Repositories
{
    public interface IEquipmentRepository : IRepository<Equipment>
    {
        Equipment FindByAssetTag(string assetTag);
    }
}
