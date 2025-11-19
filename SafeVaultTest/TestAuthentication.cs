namespace SafeVaultTest
{
    // Tests/TestInputValidation.cs
    using NUnit.Framework;
    using SafeVaultPrj;

    // Tests/TestAuthentication.cs
    [TestFixture]
    public class TestAuthentication
    {
        [Test]
        public void TestValidLogin()
        {
            string password = "SecurePassword123!";
            string hashedPassword = AuthenticationService.HashPassword(password);

            bool isValid = AuthenticationService.VerifyPassword(password, hashedPassword);

            Assert.IsTrue(isValid, "The password should be valid.");
        }

        [Test]
        public void TestInvalidLogin()
        {
            string password = "SecurePassword123!";
            string hashedPassword = AuthenticationService.HashPassword(password);

            bool isValid = AuthenticationService.VerifyPassword("WrongPassword", hashedPassword);

            Assert.IsFalse(isValid, "The password should be invalid.");
        }
    }

}