namespace SafeVaultTest
{
    // Tests/TestInputValidation.cs
    using NUnit.Framework;
    using SafeVaultPrj;

    // Tests/TestAuthentication.cs
    // Tests/TestAuthorization.cs
    // Tests/TestSQLInjection.cs

    // Tests/TestXSS.cs
    [TestFixture]
    public class TestXSS
    {
        [Test]
        public void TestXSSPrevention()
        {
            string maliciousInput = "<script>alert('XSS');</script>";
            string sanitizedOutput = OutputSanitizer.SanitizeOutput(maliciousInput);

            // Assert that the malicious script is escaped
            Assert.IsFalse(sanitizedOutput.Contains("<script>"), "XSS attack should be prevented.");
            Assert.IsFalse(sanitizedOutput.Contains("</script>"), "XSS attack should be prevented.");
        }
    }

}