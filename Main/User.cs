


namespace BankApp.Main
{
    /// Domain entity representing a system user/customer.
    /// Inherits core personal data from Person and associates
    /// authentication credentials and a bank Account instance.
    public class User : Person
    {
        // Plain-text password used for this assignment.
        // In a real system this would be hashed and salted.
        public string Password { get; set; } = "";

        // Bank account owned by this user, used for transactions.
        public Account Account { get; set; } = new Account();
        /// Verifies if the provided password matches the stored one.
        /// Keeps the password comparison logic inside the User entity.
        public bool VerifyPassword(string password)
        {
            return Password == password;
        }
    }
}
