namespace SafeVaultPrj
{
    using System.Data;

    public class LoginService
    {
        private readonly DatabaseHandler _dbHandler;

        public LoginService()
        {
            _dbHandler = new DatabaseHandler();
        }

        public bool AuthenticateUser(string username, string password)
        {
            // Retrieve user data from the database
            DataTable user = _dbHandler.GetUserByUsername(username);

            if (user.Rows.Count == 0)
            {
                Console.WriteLine("Invalid username.");
                return false;
            }

            string storedHashedPassword = user.Rows[0]["Password"].ToString();

            // Verify the password
            if (AuthenticationService.VerifyPassword(password, storedHashedPassword))
            {
                Console.WriteLine("Login successful.");
                return true;
            }
            else
            {
                Console.WriteLine("Invalid password.");
                return false;
            }
        }
    }
}
