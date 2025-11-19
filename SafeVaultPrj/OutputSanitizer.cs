namespace SafeVaultPrj
{// Secure output rendering
    using System.Web;

    public class OutputSanitizer
    {
        public static string SanitizeOutput(string input)
        {
            return HttpUtility.HtmlEncode(input);
        }
    }
}
