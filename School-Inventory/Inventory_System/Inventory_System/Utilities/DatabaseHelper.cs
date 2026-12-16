using MySql.Data.MySqlClient;

namespace SchoolInventorySystem.Utilities
{
    public static class DatabaseHelper
    {
        public static MySqlConnection GetConnection()
        {
            string connectionString =
                "server=localhost;database=school_inventory_db;uid=root;pwd=;";

            return new MySqlConnection(connectionString);
        }
    }
}
