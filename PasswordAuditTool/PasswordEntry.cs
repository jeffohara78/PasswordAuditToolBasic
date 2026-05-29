namespace PasswordAuditTool
{
    // Represents one password record being evaluated.
    public class PasswordEntry
    {
        public string AccountName { get; set; }

        public string Password { get; set; }

        public string StrengthRating { get; set; }

        public PasswordEntry(string accountName, string password)
        {
            AccountName = accountName;
            Password = password;

            // Default value until analyzed.
            StrengthRating = "Not Analyzed";
        }
    }
}