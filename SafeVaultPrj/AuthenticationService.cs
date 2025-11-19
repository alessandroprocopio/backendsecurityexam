namespace SafeVaultPrj
{
    using BCrypt.Net;

    public class AuthenticationService
    {
        // Hash a password
        public static string HashPassword(string password)
        {
            return BCrypt.HashPassword(password);
        }

        // Verify a password
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Verify(password, hashedPassword);
        }
    }

}
