using EquipTrack.Models;

namespace EquipTrack.Repositories
{
    public interface IDepartmentRepository : IRepository<Department>
    {
        /// <summary>Removes the department. Does nothing when the id no longer exists.</summary>
        void Delete(int id);
    }
}
