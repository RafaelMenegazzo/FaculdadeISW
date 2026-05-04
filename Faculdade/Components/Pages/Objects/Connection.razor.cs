using MySql.Data.MySqlClient;

namespace Faculdade.Components.Pages.Objects
{
    public class Connection
    {
        private string _connectionString = "server=localhost;database=isw;uid=root;pwd=1234;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}