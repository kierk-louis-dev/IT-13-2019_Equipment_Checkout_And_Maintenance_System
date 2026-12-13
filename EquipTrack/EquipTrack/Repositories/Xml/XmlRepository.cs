using System;
using System.Collections.Generic;
using System.Linq;

namespace EquipTrack.Repositories
{
    /// <summary>
    /// Returns copies, like a database would: a change is only kept after Add or Update.
    /// </summary>
    internal class XmlRepository<T> : IRepository<T> where T : class
    {
        private readonly Func<List<T>> items;
        private readonly Func<T, int> getId;
        private readonly Action<T, int> setId;

        public XmlRepository(Func<List<T>> items, Func<T, int> getId, Action<T, int> setId)
        {
            this.items = items;
            this.getId = getId;
            this.setId = setId;
        }

        public IList<T> GetAll()
        {
            return items().Select(x => Fill(InMemoryStore.Clone(x))).ToList();
        }

        public T GetById(int id)
        {
            T found = items().FirstOrDefault(x => getId(x) == id);
            return found == null ? null : Fill(InMemoryStore.Clone(found));
        }

        public virtual void Add(T item)
        {
            InMemoryStore.RunInTransaction(() =>
            {
                setId(item, items().Select(getId).DefaultIfEmpty(0).Max() + 1);
                items().Add(InMemoryStore.Clone(item));
            });
        }

        public void Update(T item)
        {
            InMemoryStore.RunInTransaction(() =>
            {
                int index = items().FindIndex(x => getId(x) == getId(item));
                if (index < 0)
                    throw new InvalidOperationException("The record to update no longer exists.");
                items()[index] = InMemoryStore.Clone(item);
            });
        }

        protected virtual T Fill(T item)
        {
            return item;
        }
    }
}
