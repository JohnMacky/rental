using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace rental
{
    public static class Users
    {
        private const string ConnectionString =
            "server=localhost;database=vehiclerentaldb;uid=root;pwd=;";

        public static string Login(string username, string password, string role)
        {
            const string sql =
                "SELECT Password, FullName FROM users " +
                "WHERE Username = @username AND Role = @role AND IsActive = 1";

            using (var conn = new MySqlConnection(ConnectionString))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@role", role);
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    if (reader.GetString("Password") != password) return null;

                    return reader.GetString("FullName");
                }
            }
        }
    }
}
