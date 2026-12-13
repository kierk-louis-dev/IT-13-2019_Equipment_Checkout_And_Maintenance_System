using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    /// <summary>Runs parameterized commands and holds the transaction shared by all SQL repositories.</summary>
    internal static class SqlDb
    {
        [ThreadStatic] private static SqlConnection sharedConnection;
        [ThreadStatic] private static SqlTransaction sharedTransaction;
        [ThreadStatic] private static bool rollbackOnly;

        public static void RunInTransaction(Action work)
        {
            if (work == null)
                throw new ArgumentNullException(nameof(work));

            // A nested call joins the outer transaction. If it fails, the whole transaction must roll back,
            // even when the outer code catches the exception.
            if (sharedTransaction != null)
            {
                try
                {
                    work();
                }
                catch
                {
                    rollbackOnly = true;
                    throw;
                }
                return;
            }

            try
            {
                using (SqlConnection connection = SqlConnectionFactory.Open())
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    sharedConnection = connection;
                    sharedTransaction = transaction;
                    rollbackOnly = false;
                    try
                    {
                        work();
                        if (rollbackOnly)
                            throw new DataAccessException("Part of the operation failed, so no changes were saved.");
                        transaction.Commit();
                    }
                    catch
                    {
                        TryRollback(transaction);
                        throw;
                    }
                    finally
                    {
                        sharedConnection = null;
                        sharedTransaction = null;
                        rollbackOnly = false;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw DataAccessException.From(ex);
            }
        }

        private static void TryRollback(SqlTransaction transaction)
        {
            try
            {
                transaction.Rollback();
            }
            catch (Exception)
            {
                // The server may already have rolled back. Keep the original error.
            }
        }

        public static SqlParameter P(string name, object value)
        {
            var parameter = new SqlParameter { ParameterName = name, Value = value ?? DBNull.Value };
            if (value is string)
            {
                parameter.SqlDbType = SqlDbType.NVarChar;
                parameter.Size = -1;
            }
            else if (value is DateTime)
            {
                parameter.SqlDbType = SqlDbType.DateTime2;
            }
            else if (value is decimal)
            {
                parameter.SqlDbType = SqlDbType.Decimal;
                parameter.Precision = 18;
                parameter.Scale = 2;
            }
            return parameter;
        }

        /// <summary>Stores an unset user or record id (null or 0) as NULL.</summary>
        public static object Ref(int? id)
        {
            return id.HasValue && id.Value > 0 ? (object)id.Value : null;
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            return Run(sql, parameters, command => command.ExecuteNonQuery());
        }

        /// <summary>Runs an INSERT that uses OUTPUT INSERTED.[id] and returns the new id.</summary>
        public static int Insert(string sql, params SqlParameter[] parameters)
        {
            return Run(sql, parameters, command => Convert.ToInt32(command.ExecuteScalar()));
        }

        public static List<T> Query<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
        {
            return Run(sql, parameters, command =>
            {
                var results = new List<T>();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        results.Add(map(reader));
                }
                return results;
            });
        }

        private static TResult Run<TResult>(string sql, SqlParameter[] parameters, Func<SqlCommand, TResult> action)
        {
            try
            {
                if (sharedTransaction != null)
                    return Run(sharedConnection, sharedTransaction, sql, parameters, action);
                using (SqlConnection connection = SqlConnectionFactory.Open())
                    return Run(connection, null, sql, parameters, action);
            }
            catch (SqlException ex)
            {
                throw DataAccessException.From(ex);
            }
        }

        private static TResult Run<TResult>(SqlConnection connection, SqlTransaction transaction, string sql,
            SqlParameter[] parameters, Func<SqlCommand, TResult> action)
        {
            using (var command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddRange(parameters);
                return action(command);
            }
        }
    }
}
