using EquipTrack.Models;

namespace EquipTrack.Repositories
{
    public interface IPolicyRepository
    {
        Policy Get();
        void Save(Policy p);
    }
}
