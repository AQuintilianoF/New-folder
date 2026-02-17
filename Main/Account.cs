using System.Text.Json.Serialization;

namespace BankApp.Main
{
    /// <summary>
    /// Domain entity representing a bank account.
    /// Encapsulates balance, account status and all rules related to
    /// deposits, withdrawals and availability of funds.
    /// </summary>
    public class Account
    {
        // Public-facing account identifier (for display and selection).
        public string AccountNumber { get; set; } = "";

        // Current account balance, only modifiable through methods below.
        public decimal Balance { get; private set; } = 0;

         // Used when registering new accounts
        public Account()
        {
        }

        // Used when loading accounts from the JSON file
        [JsonConstructor]
        public Account(string accountNumber, decimal balance, bool isActive)
        {
            AccountNumber = accountNumber;
            Balance = balance;
            IsActive = isActive;
        }

        // Indicates if the account is active and allowed to operate.
        public bool IsActive { get; private set; } = true;
        /// Returns whether a withdrawal is allowed given the amount and state.
        /// Valid only when the account is active, amount is positive and
        /// sufficient funds are available.
        public bool CanWithdraw(decimal amount) =>
            IsActive && amount > 0 && Balance >= amount;
        /// Deposits a valid amount into the account if it is active.
        /// Prevents invalid or negative amounts from affecting the balance.
        public bool Deposit(decimal amount)
        {
            if (amount <= 0 || !IsActive)
                return false;

            Balance += amount;
            return true;
        }
        /// Withdraws money from the account using the centralized validation.
        public bool Withdraw(decimal amount)
        {
            if (!CanWithdraw(amount))
                return false;

            Balance -= amount;
            return true;
        }
        /// Closes the account, preventing further operations.
        public void Close() => IsActive = false;
    }
}
