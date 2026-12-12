
using MySql.Data.MySqlClient;

namespace SuiviJudiciaire.Data
{
    public static class DatabaseConnection
    {
        private static string GetConnectionString()
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server = Environment.GetEnvironmentVariable("SUIVI_DB_SERVER") ?? "localhost",
                Port = uint.TryParse(
                    Environment.GetEnvironmentVariable("SUIVI_DB_PORT"),
                    out uint port) ? port : 3306,
                Database = Environment.GetEnvironmentVariable("SUIVI_DB_NAME")
                    ?? "suivi_judiciaire",
                UserID = Environment.GetEnvironmentVariable("SUIVI_DB_USER")
                    ?? "root",
                Password = Environment.GetEnvironmentVariable("SUIVI_DB_PASSWORD")
                    ?? "",
                CharacterSet = "utf8mb4",
                SslMode = MySqlSslMode.Preferred,
                ConnectionTimeout = 15
            };

            return builder.ConnectionString;
        }

        public static MySqlConnection CreateConnection()
        {
            return new MySqlConnection(GetConnectionString());
        }

        public static MySqlConnection OpenConnection()
        {
            var connection = CreateConnection();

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
