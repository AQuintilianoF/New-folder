using System.Text.Json;
using BankApp.Main;  

namespace BankApp.PersistJson
{
    /// Repository for persisting User entities in a JSON file.
    /// Provides basic load, save, add, update and lookup operations
    /// while hiding file and serialization details from the rest of the app.
    public class JsonUserRep
    {
        // Location of the JSON storage file for users.
        private readonly string _filePath = "BankUsers.json";

        public List<User> GetAll()
        {
            if (!File.Exists(_filePath))
                return new List<User>();

            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<User>>(json)
                   ?? new List<User>();
        }

        public void SaveAll(List<User> users)
        {
            var json = JsonSerializer.Serialize(
                users,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(_filePath, json);
        }

        public string GetNextAccountNumber()
        {
            var users = GetAll();

            if (users.Count == 0)
                return "120000-7";

            // We take only the part before the hyphen (ex: "120000" of "120000-1")
            int last = users
                .Select(u => int.Parse(u.Account.AccountNumber.Split('-')[0]))
                .Max();

            int next = last + 1;

            return $"{next}-7";
        }

        public void Add(User user)
        {
            var users = GetAll();
            users.Add(user);
            SaveAll(users);
        }

        public void Update(User user)
        {
            var users = GetAll();
            var index = users.FindIndex(u => 
            u.Account.AccountNumber == user.Account.AccountNumber);

            if (index >= 0)
            {
                users[index] = user;
                SaveAll(users);
            }
        }
        /// Retrieves a user using their normalized email address.
        /// Since emails are unique in the system, this method returns
        /// the single matching user or null if no account is registered
        /// with the provided email.
        public User? GetByEmail(string email) =>
            GetAll().FirstOrDefault(u => u.Email == email);
    }
}
