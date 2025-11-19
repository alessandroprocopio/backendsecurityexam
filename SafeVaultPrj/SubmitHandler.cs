namespace SafeVaultPrj
{
    // InputValidation.cs
    public class SubmitHandler
    {
        public void ProcessForm(string username, string email)
        {
            try
            {
                // Sanitize inputs
                string sanitizedUsername = InputValidator.SanitizeInput(username);
                string sanitizedEmail = InputValidator.SanitizeInput(email);

                // Validate email format
                if (!InputValidator.IsValidEmail(sanitizedEmail))
                {
                    throw new ArgumentException("Invalid email format.");
                }

                // Proceed with database operations (see Step 3)
                Console.WriteLine($"Processed Username: {sanitizedUsername}, Email: {sanitizedEmail}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

}
