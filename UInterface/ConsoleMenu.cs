using BankApp.Main; 
using BankApp.PersistJson; 
using BankApp.Services;

namespace BankApp.UInterface
{
    /// Responsible for the entire console user interface of the banking system.
    /// Displays all menus, collects input, handles navigation between screens,
    /// and delegates business logic to BankService. Contains no business rules,
    /// ensuring a clean separation between UI and application logic.
    public class ConsoleMenu
    {
        private readonly BankService B_service;
        public ConsoleMenu()
        {
            // Basic dependency wiring for this project.
            var repo = new JsonUserRep();
            B_service = new BankService(repo);
        }
        // Main application loop: displays the root menu and routes user choices.
        public void Run()
        {
            while (true)
            {
                Console.Clear();
                WriteHeader("QUINTILIANO BANK");
                
                Console.WriteLine("\t1 - Open account");
                Console.WriteLine("\t2 - Login");
                Console.WriteLine("\t0 - Exit");
                Console.Write("\n\tChoose an option: ");

                var input = Console.ReadLine();
                if (!int.TryParse(input, out int option))
                {
                    ShowError("Invalid option. Use numbers only.");
                    continue;
                }

                switch (option)
                {
                    case 1:
                        RegisterScreen();
                        break;
                    case 2:
                        LoginScreen();
                        break;
                    case 0:
                        return;    // Ends program execution
                    default:
                        ShowError("Invalid option.");
                        break;
                }
            }
        }
        /// Handles the registration UI by collecting user input and ensuring
        /// that no field is left empty before sending the data to the service layer.
        private void RegisterScreen()
        {
            Console.Clear();
            WriteHeader("OPEN ACCOUNT");

            // First name
            Console.Write("\tFirst name: ");
            string firstName = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(firstName))
            {
                ShowError("First name cannot be empty.");
                return;
            }

            // Last name
            Console.Write("\tLast name: ");
            string lastName = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(lastName))
            {
                ShowError("Last name cannot be empty.");
                return;
            }

            // Email
            Console.Write("\tEmail: ");
            string email = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(email))
            {
                ShowError("Email cannot be empty.");
                return;
            }

            // Phone
            Console.WriteLine("\nPhone number must contain exactly 10 digits, start with 0, and contain digits only.");
            Console.Write("\tPhone number: ");
            string phone = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(phone))
            {
                ShowError("Phone number cannot be empty.");
                return;
            }

            // Age
            Console.Write("\tAge: ");
            if (!int.TryParse(Console.ReadLine(), out int age))
            {
                ShowError("Age cannot be empty or non-numeric.");
                return;
            }

            // Password
            Console.WriteLine("\nPassword must be at least 8 characters and contain a letter, a number, and a special character.");
            Console.Write("\tPassword: ");
            string password = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Password cannot be empty.");
                return;
            }

            // Initial deposit
            Console.Write("\tInitial deposit: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal initialDeposit))
            {
                ShowError("Initial deposit cannot be empty or non-numeric.");
                return;
            }

            // Send everything to the service
            var user = B_service.Register(
                firstName,
                lastName,
                email,
                phone,
                age,
                password,
                initialDeposit,
                out string error
            );

            if (user == null)
            {
                ShowError(error);
                return;
            }

            ShowSuccess($"Account created successfully. Number: {user.Account.AccountNumber}");
        }    
        /// Handles the login workflow, allowing up to three authentication attempts.
        /// If all attempts fail, the application displays a message and terminates.    
        private void LoginScreen()
        {
            int attempts = 0;

            while (attempts < 3)
            {
                Console.Clear();
                WriteHeader("LOGIN");

                Console.Write("\tEmail: ");
                var email = Console.ReadLine() ?? "";

                Console.Write("\tPassword: ");
                var password = Console.ReadLine() ?? "";

                var user = B_service.Login(email, password);

                if (user != null)
                {
                    // Successful login → proceed to account menu
                    LoggedMenu(user);
                    return;
                }

                attempts++;
                ShowError($"Invalid email or password. Attempts left: {3 - attempts}");
            }

            // If all attempts fail, end the program immediately
            ShowError("Too many failed attempts. The system is now closing.");
}
        // Menu available only after authentication
        private void LoggedMenu(User user)
        {
            while (true)
            {
                Console.Clear();
                WriteHeader($"ACCOUNT - {user.FirstName} {user.LastName}");

                Console.WriteLine($"\tAccount: {user.Account.AccountNumber}");
                Console.WriteLine($"\tBalance: {user.Account.Balance:C}");
                Console.WriteLine();

                Console.WriteLine("\t1 - Deposit");
                Console.WriteLine("\t2 - Withdraw");
                Console.WriteLine("\t3 - View Balance");
                Console.WriteLine("\t0 - Logout");
                Console.Write("\n\tChoose an option: ");

                var input = Console.ReadLine();
                if (!int.TryParse(input, out int option))
                {
                    ShowError("Invalid option.");
                    continue;
                }

                switch (option)
                {
                    case 1:
                        DepositScreen(user);
                        break;
                    case 2:
                        WithdrawScreen(user);
                        break;
                    case 3:
                        BalanceView(user);
                        break;
                    case 0:
                        return;
                    default:
                        ShowError("Invalid option.");
                        break;
                }
            }
        }
        /// Handles the deposit workflow by collecting the amount from the user,
        /// validating that it is strictly greater than zero, and delegating the
        /// financial operation to the service layer.
        private void DepositScreen(User user)
        {
            Console.Write("\n\tAmount to deposit: ");
            if (!decimal.TryParse(Console.ReadLine(), out var amount))
            {
                ShowError("Invalid amount. Please enter numeric values only.");
                return;
            }

            // Reject zero and negative values
            if (amount <= 0)
            {
                ShowError("Deposit amount must be greater than zero.");
                return;
            }

            if (B_service.Deposit(user, amount, out var error))
                ShowSuccess("Deposit successful.");
            else
                ShowError(error);
        }
        // UI wrapper for money withdrawal
        private void WithdrawScreen(User user)
        {
            Console.Write("\n\tAmount to withdraw: ");
            if (!decimal.TryParse(Console.ReadLine(), out var amount))
            {
                ShowError("Invalid amount.");
                return;
            }

            if (B_service.Withdraw(user, amount, out var error))
                ShowSuccess("Withdrawal successful.");
            else
                ShowError(error);
        }
        /// Displays the user's current account balance in a formatted way.
        /// This screen provides a read-only view of financial information
        /// without allowing any modifications.
        private void BalanceView(User user)
        {
            Console.Clear();
            WriteHeader("BALANCE");

            Console.WriteLine($"\tAccount Number: {user.Account.AccountNumber}");
            Console.WriteLine($"\tCurrent Balance: {user.Account.Balance:C}");
            
            Console.WriteLine("\n\tPress any key to return...");
            Console.ReadKey();
        }
        // Displays formatted section headers for readability
        private void WriteHeader(string text)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n\t{text}");
            Console.ResetColor();

            Console.WriteLine("\t" + new string('-', text.Length));
        }
        // Centralized error display for consistent UI behavior
        private void ShowError(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n\t{msg}");
            Console.ResetColor();
            Console.WriteLine("\tPress any key to continue...");
            Console.ReadKey();
        }
        // Centralized success display
        private void ShowSuccess(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n\t{msg}");
            Console.ResetColor();
            Console.WriteLine("\tPress any key to continue...");
            Console.ReadKey();
        }
    }
}
