using System;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    internal static class SqlReaderExtensions
    {
        private static object Value(this SqlDataReader reader, string column)
        {
            object value = reader[column];
            return value == DBNull.Value ? null : value;
        }

        public static int Int(this SqlDataReader reader, string column) => (int)(reader.Value(column) ?? 0);
        public static int? IntOrNull(this SqlDataReader reader, string column) => (int?)reader.Value(column);
        public static bool Bool(this SqlDataReader reader, string column) => (bool)reader[column];
        public static string Text(this SqlDataReader reader, string column) => (string)reader.Value(column);
        public static decimal Money(this SqlDataReader reader, string column) => (decimal)reader[column];
        public static decimal? MoneyOrNull(this SqlDataReader reader, string column) => (decimal?)reader.Value(column);
        public static DateTime Date(this SqlDataReader reader, string column) => (DateTime)reader[column];
        public static DateTime? DateOrNull(this SqlDataReader reader, string column) => (DateTime?)reader.Value(column);

        public static T Enum<T>(this SqlDataReader reader, string column) where T : struct, System.Enum
        {
            return (T)System.Enum.Parse(typeof(T), (string)reader[column]);
        }
    }
}
