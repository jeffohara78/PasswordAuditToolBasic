using System;
using System.Collections.Generic;

namespace PasswordAuditTool
{
    // Handles all password auditing operations.
    public class PasswordAuditManager
    {
        private List<PasswordEntry> passwords = new List<PasswordEntry>();

        public void AddPassword()
        {
            Console.WriteLine("\n=== Add Password Record ===");

            Console.Write("Account Name: ");
            string accountName = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            PasswordEntry entry = new PasswordEntry(accountName, password);

            entry.StrengthRating = AnalyzePassword(password);

            passwords.Add(entry);

            Console.WriteLine("Password record added successfully.");
        }

        public void ViewPasswords()
        {
            Console.WriteLine("\n=== Password Audit Results ===");

            if (passwords.Count == 0)
            {
                Console.WriteLine("No password records found.");
                return;
            }

            foreach (PasswordEntry entry in passwords)
            {
                Console.WriteLine($"\nAccount: {entry.AccountName}");
                Console.WriteLine($"Password: {MaskPassword(entry.Password)}");
                Console.WriteLine($"Strength: {entry.StrengthRating}");

                if (entry.StrengthRating == "Weak")
                {
                    Console.WriteLine("Recommendation: Use at least 12 characters with uppercase, lowercase, numbers, and symbols.");
                }
                else if (entry.StrengthRating == "Moderate")
                {
                    Console.WriteLine("Recommendation: Add more length or another character type to strengthen it.");
                }
                else
                {
                    Console.WriteLine("Recommendation: This password meets the current strength rules.");
                }
            }
        }

        public void SearchAccount()
        {
            Console.Write("\nEnter account name to search: ");

            string searchTerm = Console.ReadLine().ToLower();

            bool found = false;

            foreach (PasswordEntry entry in passwords)
            {
                if (entry.AccountName.ToLower().Contains(searchTerm))
                {
                    Console.WriteLine($"\nAccount: {entry.AccountName}");
                    Console.WriteLine($"Strength: {entry.StrengthRating}");

                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No matching account found.");
            }
        }

        public void ViewSummary()
        {
            Console.WriteLine("\n=== Password Summary ===");

            int weak = 0;
            int moderate = 0;
            int strong = 0;

            foreach (PasswordEntry entry in passwords)
            {
                if (entry.StrengthRating == "Weak")
                {
                    weak++;
                }
                else if (entry.StrengthRating == "Moderate")
                {
                    moderate++;
                }
                else if (entry.StrengthRating == "Strong")
                {
                    strong++;
                }
            }

            Console.WriteLine($"Weak Passwords: {weak}");
            Console.WriteLine($"Moderate Passwords: {moderate}");
            Console.WriteLine($"Strong Passwords: {strong}");
        }

        // Evaluates password strength using simple rules.
        private string AnalyzePassword(string password)
        {
            int score = 0;

            if (password.Length >= 12)
            {
                score += 2;
            }
            else if (password.Length >= 8)
            {
                score += 1;
            }

            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSpecial = false;

            foreach (char character in password)
            {
                if (char.IsUpper(character))
                {
                    hasUpper = true;
                }
                else if (char.IsLower(character))
                {
                    hasLower = true;
                }
                else if (char.IsDigit(character))
                {
                    hasDigit = true;
                }
                else
                {
                    hasSpecial = true;
                }
            }

            if (hasUpper) score++;
            if (hasLower) score++;
            if (hasDigit) score++;
            if (hasSpecial) score++;

            if (score >= 6)
            {
                return "Strong";
            }

            if (score >= 4)
            {
                return "Moderate";
            }

            return "Weak";
        }

        // Masks a password so the real password is not displayed back to the user.
        private string MaskPassword(string password)
        {
            return new string('*', password.Length);
        }
    }
}