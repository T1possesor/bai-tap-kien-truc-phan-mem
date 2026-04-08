using MySqlConnector;

namespace DB_WS.db
{
    public class ConnectDB
    {
        private static MySqlConnection connection;

        private static MySqlConnection connect(string server, string dbName, string userName, string password)
        {
            string connectionString =
    $"Server=127.0.0.1;Port=3307;Database=world;User=root;Password=;";

            connection = new MySqlConnection(connectionString);
            return connection;
        }

        private ConnectDB()
        {
        }

        public static MySqlConnection getInstance()
        {
            if (connection == null)
                connection = connect("localhost", "world", "root", "root");

            return connection;
        }
    }
}