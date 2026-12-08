using MySql.Data.MySqlClient;

namespace CRUDVEICULOS.Configs
{
    public static class DAOHelper
    {
        public static string GetString(MySqlDataReader reader, string column_name)
        {
            string text = string.Empty;
            if (!reader.IsDBNull(reader.GetOrdinal(column_name)))
                text = reader.GetString(column_name);
            return text;
        }
        public static int GetInt32(MySqlDataReader reader, string column_name)
        {
            int value = 0;
            if (!reader.IsDBNull(reader.GetOrdinal(column_name)))
                value = reader.GetInt32(column_name);
            return value;
        }

        public static decimal GetDecimal(MySqlDataReader reader, string column_name)
        {
            decimal value = 0m;
            if (!reader.IsDBNull(reader.GetOrdinal(column_name)))
                value = reader.GetDecimal(column_name);
            return value;
        }
        public static double GetDouble(MySqlDataReader reader, string column_name)
        {
            double value = 0.0;
            if (!reader.IsDBNull(reader.GetOrdinal(column_name)))
                value = reader.GetDouble(column_name);
            return value;
        }
        public static DateTime? GetDateTime(MySqlDataReader reader, string column_name)
        {
            DateTime? value = null;
            if (!reader.IsDBNull(reader.GetOrdinal(column_name)))
                value = reader.GetDateTime(column_name);
            return value;
        }
        public static DateOnly? GetDateOnly(MySqlDataReader reader, string column_name)
        {
            DateOnly? value = null;
            if (!reader.IsDBNull(reader.GetOrdinal(column_name)))
                value = DateOnly.FromDateTime(reader.GetDateTime(column_name));
            return value;
        }
        public static bool IsNull(MySqlDataReader reader, string column_name)
        {
            return reader.IsDBNull(reader.GetOrdinal(column_name));
        }
    }
}
