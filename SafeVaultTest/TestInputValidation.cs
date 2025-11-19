namespace SafeVaultTest
{
    // Tests/TestInputValidation.cs
    using NUnit.Framework;
    using SafeVaultPrj;


    [TestFixture]
    public class TestInputValidation
    {
        [Test]
        public void TestForSQLInjection()
        {
            string maliciousInput = "test'; DROP TABLE Users; --";
            string sanitizedInput = InputValidator.SanitizeInput(maliciousInput);

            // Assert that malicious characters are removed
            Assert.IsFalse(sanitizedInput.Contains("'"));
            Assert.IsFalse(sanitizedInput.Contains(";"));
            Assert.IsFalse(sanitizedInput.Contains("--"));
        }

        [Test]
        public void TestForXSS()
        {
            string maliciousInput = "<script>alert('XSS');</script>";
            string sanitizedInput = InputValidator.SanitizeInput(maliciousInput);

            // Assert that script tags are removed
            Assert.IsFalse(sanitizedInput.Contains("<"));
            Assert.IsFalse(sanitizedInput.Contains(">"));
            Assert.IsFalse(sanitizedInput.Contains("script"));
        }
    }

}