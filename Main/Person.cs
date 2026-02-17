namespace BankApp.Main
{
    /// Base domain class representing personal information for users.
    /// Centralizes identity and contact data that can be reused by other
    /// domain types such as User.
    public class Person
    {
        public string FirstName { get; set; } = "";

        public string LastName { get; set; } = "";

        public string Email { get; set; } = "";

        public string PhoneNumber { get; set; } = "";

        public int Age { get; set; }
    }
}
