namespace SafeVaultPrj
{
    using MySql.Data.MySqlClient;
    using System.Data;


    // InputValidation.cs
    public class DatabaseHandler
    {
        private readonly string connectionString = "server=localhost;database=safevault;user=root;password=yourpassword;";

        public void AddUser(string username, string email)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = "INSERT INTO Users (Username, Email) VALUES (@Username, @Email)";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    // Use parameterized queries to prevent SQL injection
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Email", email);

                    command.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetUserByUsername(string username)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Users WHERE Username = @Username";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    // Use parameterized queries to prevent SQL injection
                    command.Parameters.AddWithValue("@Username", username);

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        DataTable result = new DataTable();
                        adapter.Fill(result);
                        return result;
                    }
                }
            }
        }
    }

}
