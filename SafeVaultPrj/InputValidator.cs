namespace SafeVaultPrj
{
    // InputValidation.cs
    using System.Text.RegularExpressions;

    public static class InputValidator
    {
        // Function to sanitize user input
        public static string SanitizeInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Input cannot be null or empty.");
            }

            // Remove potentially harmful characters
            string sanitizedInput = Regex.Replace(input, @"[<>""'%;()&+]", string.Empty);

            // Trim whitespace
            return sanitizedInput.Trim();
        }

        // Function to validate email format
        public static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
