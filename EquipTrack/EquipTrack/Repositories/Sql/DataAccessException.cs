using System;
using Microsoft.Data.SqlClient;

namespace EquipTrack.Repositories
{
    /// <summary>A database failure with a message that is safe to show to the user.</summary>
    public sealed class DataAccessException : Exception
    {
        public DataAccessException(string message, Exception inner = null) : base(message, inner)
        {
        }

        public static DataAccessException From(SqlException ex)
        {
            return new DataAccessException(Describe(ex), ex);
        }

        private static string Describe(SqlException ex)
        {
            switch (ex.Number)
            {
                case 2601:
                case 2627:
                    if (ex.Message.Contains("UQ_Users_Username")) return "That username is already in use.";
                    if (ex.Message.Contains("UQ_Equipment_AssetTag")) return "That asset tag is already in use.";
                    if (ex.Message.Contains("UQ_Borrowers_Code")) return "That borrower code is already in use.";
                    if (ex.Message.Contains("UQ_ReturnRecord_Checkout")) return "This checkout has already been returned.";
                    return "A record with the same name or number already exists.";
                case 547:
                    return "The data breaks a database rule. Check the selected records, dates, amounts and status.";
                case 515:
                    return "A required value is missing.";
                case 2628:
                case 8152:
                    return "One of the text values is too long.";
                case 1205:
                    return "The database was busy. Please try again.";
                default:
                    return "The database could not complete the request. Check the connection and try again.";
            }
        }
    }
}
