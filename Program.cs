using BankApp.UInterface;

namespace BankApp
{
    
    /// Application entry point.
    /// Responsible only for initializing the console UI and
    /// delegating control to the ConsoleMenu. Contains no business logic.
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creates and starts the console-based UI controller.
            var menu = new ConsoleMenu();
            menu.Run();
        }
    }
}