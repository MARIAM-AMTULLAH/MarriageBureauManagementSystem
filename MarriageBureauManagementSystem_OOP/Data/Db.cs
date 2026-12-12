using System;
using System.Configuration;
using System.Data.SqlClient;

namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// Opens connections to SQL Server using the connection string in App.config.
    /// All queries use parameters (never string concatenation) to prevent SQL injection.
    /// </summary>
    public static class Db
    {
        public static SqlConnection Open()
        {
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["MarriageBureauDB"];
            if (setting == null)
                throw new InvalidOperationException("Connection string 'MarriageBureauDB' is missing in App.config.");

            SqlConnection connection = new SqlConnection(setting.ConnectionString);
            connection.Open();
            return connection;
        }

        public static SqlCommand Command(SqlConnection connection, string sql)
        {
            return new SqlCommand(sql, connection);
        }

        /// <summary>Converts empty text or null to a database NULL.</summary>
        public static object NullIfEmpty(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return DBNull.Value;
            return value.Trim();
        }

        public static string ReadString(SqlDataReader reader, string column)
        {
            object value = reader[column];
            return value == DBNull.Value ? null : Convert.ToString(value);
        }

        public static int? ReadNullableInt(SqlDataReader reader, string column)
        {
            object value = reader[column];
            return value == DBNull.Value ? (int?)null : Convert.ToInt32(value);
        }
    }
}
