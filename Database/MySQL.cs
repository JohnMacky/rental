using MySql.Data.MySqlClient;  

namespace rental
{
    public static class MySQL
    {
        private const string ConnectionString =
            "server=localhost;database=vehiclerentaldb;uid=root;pwd=;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}