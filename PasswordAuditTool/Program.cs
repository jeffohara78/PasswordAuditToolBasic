/* Jeff O'Hara
 * 4-29-26
 * 
 * A password auditing app that checks basic properties against a user's input for a title and password,
 * and then for that password to be analyzed by basic properties and given a score to the user.
 */


using System;

namespace PasswordAuditTool
{
    class Program
    {
        static void Main(string[] args)
        {
            PasswordAuditManager manager = new PasswordAuditManager();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n================================");
                Console.WriteLine("       PASSWORD AUDIT TOOL");
                Console.WriteLine("================================");

                Console.WriteLine("1. Add Password Record");
                Console.WriteLine("2. View Password Results");
                Console.WriteLine("3. Search Account");
                Console.WriteLine("4. View Summary");
                Console.WriteLine("5. Exit");

                Console.Write("\nChoose an option: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    manager.AddPassword();
                }
                else if (choice == "2")
                {
                    manager.ViewPasswords();
                }
                else if (choice == "3")
                {
                    manager.SearchAccount();
                }
                else if (choice == "4")
                {
                    manager.ViewSummary();
                }
                else if (choice == "5")
                {
                    running = false;

                    Console.WriteLine("Exiting Password Audit Tool.");
                }
                else
                {
                    Console.WriteLine("Invalid option.");
                }
            }
        }
    }
}