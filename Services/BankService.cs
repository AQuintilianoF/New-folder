using BankApp.Main;
using BankApp.PersistJson;
using System.Net.Mail;

namespace BankApp.Services
{
    /// Core business service responsible for coordinating all banking rules.
    /// Encapsulates registration, authentication, deposits, withdrawals,
    /// phone formatting, email validation, and account creation logic.
    public class BankService
    {
        /// Repository dependency that persists user data to JSON.
        private readonly JsonUserRep _repo;

        public BankService(JsonUserRep repo)
        {
            _repo = repo;   // Constructor injection (low coupling).
        }
        /// Registers a new user after validating name, email, phone, age, password,
        /// and initial deposit. Returns the created User or null if validation fails.
        public User? Register(string firstName, string lastName, string email,
                              string phone, int age, string password,
                              decimal initialDeposit, out string error)
        {
            error = "";

            // Normalizes input to enforce consistency across the system.
            firstName = CapitalizeName(firstName);
            lastName = CapitalizeName(lastName);
            email = email.Trim().ToLowerInvariant();

            // Email must be syntactically correct.
            if (!IsValidEmail(email))
            {
                error = "Invalid email format.";
                return null;
            }

            // Enforces password strength rules.
            if (!IsPasswordStrong(password))
            {
                error = "Password must be at least 8 characters and contain a letter, a number, and a special character.";
                return null;
            }

            // Phone number must be numeric, 10 digits, and start with zero.
            var normalizedPhone = NormalizePhone(phone);
            if (normalizedPhone == null)
            {
                error = "Phone number must contain exactly 10 digits, start with 0, and contain digits only.";
                return null;
            }
            phone = normalizedPhone;

            // Age restriction rule for account creation.
            if (age < 18 || age > 100)
            {
                error = "Age must be between 18 and 100.";
                return null;
            }

            // Creates the user aggregate, including a new bank account.
            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phone,
                Age = age,
                Password = password,
                Account = new Account
                {
                    // Each new account receives a system-generated sequential number.
                    AccountNumber = _repo.GetNextAccountNumber()
                }
            };

            // Applies initial balance using domain logic.
            if (initialDeposit > 0)
                user.Account.Deposit(initialDeposit);

            _repo.Add(user); // Persists user.
            return user;
        }
        /// Validates password strength: minimum length, presence of letters,
        /// digits and at least one special character.
        private bool IsPasswordStrong(string password)
        {
            if (password.Length < 8) return false;

            bool hasLetter  = password.Any(char.IsLetter);
            bool hasDigit   = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(ch => !char.IsLetterOrDigit(ch));

            return hasLetter && hasDigit && hasSpecial;
        }
        /// Capitalizes a name by lowering all characters and uppercasing the first one.
        /// Ensures consistent formatting for user records.
        private string CapitalizeName(string name)
        {
            name = (name ?? "").Trim().ToLower();
            if (name.Length == 0) return "";
            return char.ToUpper(name[0]) + name[1..];
        }
        /// Validates email syntax using System.Net.Mail. Does not check domain existence.
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        /// Validates and formats a phone number.
        /// Ensures 10 digits, starting with zero, and outputs formatted value (XXXX-XXX-XXX).
        /// Returns null when validation fails.
        private string? NormalizePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return null;

            phone = phone.Trim();

            if (phone.Length != 10 || phone[0] != '0' || !phone.All(char.IsDigit))
                return null;

            string part1 = phone.Substring(0, 4);
            string part2 = phone.Substring(4, 3);
            string part3 = phone.Substring(7, 3);

            return $"{part1}-{part2}-{part3}";
        }
        /// Attempts to authenticate a user using normalized email and password.
        /// Returns the matching User or null on failure.
        public User? Login(string email, string password)
        {
            email = (email ?? "").Trim().ToLowerInvariant();

            var user = _repo.GetByEmail(email);
            if (user is null)
                return null;

            if (!user.VerifyPassword(password))
                return null;

            return user;
        }
        /// Performs a deposit using domain rules, persists updates, and returns
        /// success or failure along with an error message.
        public bool Deposit(User user, decimal amount, out string error)
        {
            error = "";

            if (!user.Account.Deposit(amount))
            {
                error = "Invalid amount or account inactive.";
                return false;
            }

            _repo.Update(user);
            return true;
        }
        /// Validates withdrawal rules, applies the withdrawal, and persists changes.
        public bool Withdraw(User user, decimal amount, out string error)
        {
            error = "";

            if (!user.Account.CanWithdraw(amount))
            {
                error = "Insufficient balance or invalid amount.";
                return false;
            }

            user.Account.Withdraw(amount);
            _repo.Update(user);
            return true;
        }
        /* Executes a fund transfer by applying withdrawal and deposit logic,
        /// then persisting both affected accounts.
        public bool Transfer(User from, User to, decimal amount, out string error)
        {
            error = "";

            if (!from.Account.CanWithdraw(amount))
            {
                error = "Insufficient balance.";
                return false;
            }

            from.Account.Withdraw(amount);
            to.Account.Deposit(amount);

            _repo.Update(from);
            _repo.Update(to);
            return true;
        }*/
    }
}
