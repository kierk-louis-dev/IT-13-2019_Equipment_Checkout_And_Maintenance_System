using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    /// <summary>Marks SQL implementations so RepositoryFactory can tell them from the XML ones.</summary>
    public abstract class SqlRepositoryBase
    {
    }

    public abstract class SqlRepository<T> : SqlRepositoryBase, IRepository<T> where T : class
    {
        /// <summary>SELECT and FROM clauses, without WHERE or ORDER BY.</summary>
        protected abstract string SelectSql { get; }

        protected abstract string IdColumn { get; }

        protected abstract T Map(SqlDataReader reader);

        public abstract void Add(T item);

        public abstract void Update(T item);

        public IList<T> GetAll()
        {
            return Select(string.Empty);
        }

        public T GetById(int id)
        {
            return Select("WHERE " + IdColumn + " = @Id", SqlDb.P("@Id", id)).FirstOrDefault();
        }

        /// <param name="where">A constant WHERE clause. Values go in parameters, never in the text.</param>
        protected List<T> Select(string where, params SqlParameter[] parameters)
        {
            List<T> items = SqlDb.Query(SelectSql + " " + where + " ORDER BY " + IdColumn, Map, parameters);
            LoadChildren(items);
            return items;
        }

        protected virtual void LoadChildren(List<T> items)
        {
        }

        protected static void ExecuteUpdate(string sql, params SqlParameter[] parameters)
        {
            if (SqlDb.Execute(sql, parameters) == 0)
                throw new DataAccessException("The record to update no longer exists.");
        }
    }
}
