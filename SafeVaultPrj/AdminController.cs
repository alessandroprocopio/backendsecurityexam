namespace SafeVaultPrj
{
    // Example usage: Protect Admin Dashboard
    public class AdminController
    {
        public void AccessAdminDashboard(string userRole)
        {
            if (!AuthorizationService.IsAuthorized(userRole, "admin"))
            {
                throw new UnauthorizedAccessException("Access denied. Admins only.");
            }

            Console.WriteLine("Welcome to the Admin Dashboard!");
        }
    }

}
