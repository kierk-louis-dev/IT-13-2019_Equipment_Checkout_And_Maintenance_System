using System.Collections.Generic;

namespace EquipTrack.Repositories
{
    public interface IRepository<T>
    {
        IList<T> GetAll();
        /// <summary>Returns null when no record has this id.</summary>
        T GetById(int id);
        /// <summary>Saves a new record and assigns its Id.</summary>
        void Add(T item);
        void Update(T item);
    }
}
