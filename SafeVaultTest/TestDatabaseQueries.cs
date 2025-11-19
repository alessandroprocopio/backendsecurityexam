namespace SafeVaultTest
{
    // Tests/TestInputValidation.cs
    using NUnit.Framework;
    using SafeVaultPrj;
    using System.Data;

    // Tests/TestAuthentication.cs
    // Tests/TestAuthorization.cs

    [TestFixture]
    public class TestDatabaseQueries
    {
        private DatabaseHandler dbHandler;

        [SetUp]
        public void Setup()
        {
            dbHandler = new DatabaseHandler();
        }

        [Test]
        public void TestParameterizedQueryPreventsSQLInjection()
        {
            string maliciousUsername = "test'; DROP TABLE Users; --";
            DataTable result = dbHandler.GetUserByUsername(maliciousUsername);

            // Assert that no data is returned for malicious input
            Assert.AreEqual(0, result.Rows.Count);
        }
    }

}