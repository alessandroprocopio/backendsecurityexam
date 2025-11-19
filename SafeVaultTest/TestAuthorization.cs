namespace SafeVaultTest
{
    // Tests/TestInputValidation.cs
    using NUnit.Framework;
    using SafeVaultPrj;

    // Tests/TestAuthentication.cs
    // Tests/TestAuthorization.cs
    [TestFixture]
    public class TestAuthorization
    {
        [Test]
        public void TestAdminAccess()
        {
            string userRole = "admin";
            bool isAuthorized = AuthorizationService.IsAuthorized(userRole, "admin");

            Assert.IsTrue(isAuthorized, "Admin should have access.");
        }

        [Test]
        public void TestUserAccessToAdminFeature()
        {
            string userRole = "user";
            bool isAuthorized = AuthorizationService.IsAuthorized(userRole, "admin");

            Assert.IsFalse(isAuthorized, "User should not have access to admin features.");
        }
    }

}