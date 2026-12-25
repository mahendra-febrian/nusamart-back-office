using Microsoft.Data.SqlClient;

namespace NusaMartBackOfice.Helpers
{
    public static class DatabaseConfig
    {
        public static string ConnectionString = "Server=localhost;Database=nusamart;Trusted_Connection=true;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}