namespace SafeVaultPrj
{
    public class AuthorizationService
    {
        public static bool IsAuthorized(string role, string requiredRole)
        {
            return role == requiredRole;
        }
    }

}
