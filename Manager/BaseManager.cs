using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace rental
{
    public abstract class BaseManager
    {
        
        protected MySqlParameter P(string name, object value)
        {
            return new MySqlParameter(name, value ?? DBNull.Value);
        }

        protected DataTable GetTable(string sql, params MySqlParameter[] values)
        {
            using (var conn = MySQL.GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(values);
                var table = new DataTable();
                new MySqlDataAdapter(cmd).Fill(table);
                return table;
            }
        }

        protected int Run(string sql, params MySqlParameter[] values)
        {
            using (var conn = MySQL.GetConnection())
            {
                conn.Open();
                return Run(conn, null, sql, values);
            }
        }

        protected int Run(MySqlConnection conn, MySqlTransaction tx,
            string sql, params MySqlParameter[] values)
        {
            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddRange(values);
                cmd.ExecuteNonQuery();
                return (int)cmd.LastInsertedId;
            }
        }
    }
}