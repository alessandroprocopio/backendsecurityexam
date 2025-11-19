namespace SafeVaultTest
{
    // Tests/TestInputValidation.cs
    using NUnit.Framework;

    // Tests/TestAuthentication.cs
    // Tests/TestAuthorization.cs
    // Tests/TestSQLInjection.cs
    using SafeVaultPrj;

    [TestFixture]
    public class TestSQLInjection
    {
        [Test]
        public void TestSQLInjectionPrevention()
        {
            string maliciousInput = "'; DROP TABLE Users; --";
            string password = "password123";

            LoginService loginService = new LoginService();
            bool result = loginService.AuthenticateUser(maliciousInput, password);

            // Assert that the malicious input does not bypass authentication
            Assert.IsFalse(result, "SQL Injection attempt should fail.");
        }
    }

}