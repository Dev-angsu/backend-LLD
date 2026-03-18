namespace DesignPatternsAPI.Patterns.Creational.Singleton
{
    // Singleton Pattern: Ensures a class has only one instance, and provide a global point of access to it.
    // Use Case: ConfigurationManager that loads application settings once and shares them across the app.
//     The Singleton Pattern is one of the most famous (and sometimes infamous) design patterns in LLD. You should use it when you need to ensure that a class has exactly one instance and provides a global point of access to that instance.

// Think of it like a government office: there is only one "Office of the Prime Minister." No matter how many people want to talk to the PM, they all have to go through that one specific office.

// When to Use Singleton
// You should reach for this pattern in the following scenarios:

// 1. Managing Shared Resources
// When multiple parts of your application need to access a single shared resource, having multiple instances would cause conflicts or waste memory.

// Database Connection Pools: You don’t want every single class opening its own connection to the database. A Singleton manages a pool of connections that everyone shares.

// File System Access: To prevent two different parts of the code from trying to write to the same log file at the exact same millisecond, a Singleton acts as a "gatekeeper."

// 2. Global Configuration or Settings
// If your app has a set of global settings (like API keys, theme colors, or environment variables), you want a single "Source of Truth."

// Example: A ConfigurationManager class that loads a .json file once and provides those settings to the rest of the app.

// 3. Logging Services
// A logger is a classic Singleton. You want all error messages from across your entire system to flow through one central logger instance so they can be formatted and written to the same destination consistently.

// 4. Hardware Access
// If your software interacts with a specific piece of hardware—like a printer, a camera, or a specialized sensor—you usually only want one object controlling that hardware to avoid "command collisions."

// The "Checklist" for Singleton
// Before implementing it, ask yourself these three questions:

// Is one instance enough? (Will I ever need a second one later?)

// Is global access required? (Does the whole app need to see this?)

// Does it maintain state? (If it doesn't store any data and just has helper functions, you might just need a Static Class instead).

// A Word of Caution: The "Anti-Pattern"
// Many developers consider Singleton an "anti-pattern" if overused. Here is why you should be careful:

// Hard to Test: Since Singletons carry "state" across the whole app, it makes unit testing difficult because one test might change a value that breaks the next test.

// Hidden Dependencies: It makes it unclear which classes depend on the Singleton, as they just "grab" it from the global space instead of having it passed to them.
    public sealed class ConfigurationManager
    {
        // 1. Private static instance, created eagerly or lazily. Here we use Lazy<T> for thread-safe lazy initialization.
        private static readonly Lazy<ConfigurationManager> _instance = 
            new Lazy<ConfigurationManager>(() => new ConfigurationManager());

        // 2. Public static property to get the instance
        public static ConfigurationManager Instance => _instance.Value;

        // Mock configuration data
        public string AppName { get; private set; }
        public string Version { get; private set; }
        public string Environment { get; private set; }

        // 3. Private constructor prevents instantiation from outside
        private ConfigurationManager()
        {
            // Simulate loading from a file or database
            AppName = "Design Patterns Demo App";
            Version = "1.0.0";
            Environment = "Development";
        }

        public string GetConnectionString()
        {
            return "Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;";
        }
    }
}
