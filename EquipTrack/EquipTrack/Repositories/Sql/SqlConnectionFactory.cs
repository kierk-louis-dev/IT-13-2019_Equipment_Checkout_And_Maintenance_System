using System;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    public static class SqlConnectionFactory
    {
        public const string ConnectionName = "EquipTrackDb";

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionName];
                if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                    throw new InvalidOperationException("The '" + ConnectionName + "' connection string is missing from App.config.");
                return settings.ConnectionString;
            }
        }

        /// <summary>Returns a new, open connection. The caller disposes it.</summary>
        public static SqlConnection Open()
        {
            var connection = new SqlConnection(ConnectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }
    }
}
