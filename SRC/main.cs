using System;

namespace MyApp
{
    using static Utils.Helper;
    using static Config.SettingsProvider;

    /// <summary>
    /// Main application class
    /// </summary>
    public class Application
    {
        public object Config { get; private set; }
        public object Settings { get; private set; }

        /// <summary>
        /// Initialize application
        /// </summary>
        public Application()
        {
            Config = null;
            Settings = null;
        }

        /// <summary>
        /// Initialize application with config and settings
        /// </summary>
        public (object, object) Initialize()
        {
            Config = LoadConfig();
            Settings = GetSettings();
            return (Config, Settings);
        }

        /// <summary>
        /// Run the application
        /// </summary>
        public string Run()
        {
            Console.WriteLine("Starting application...111123567898tr126");
            Initialize();

            // Process data
            string result = ProcessData(Config);

            Console.WriteLine($"Processing complete: {result}");
            Console.WriteLine($"Settings loaded: {System.Text.Json.JsonSerializer.Serialize(Settings)}");

            return result;
        }

        /// <summary>
        /// Shutdown the application
        /// </summary>
        public void Shutdown()
        {
            Console.WriteLine("Shutting down application...");
            Config = null;
            Settings = null;
        }
    }

    public static class ProgramEntry
    {
        /// <summary>
        /// Main function
        /// </summary>
        public static void Main(string[] args)
        {
            var app = new Application();
            app.Run();
        }

        /// <summary>
        /// Start the application
        /// </summary>
        public static string StartApp()
        {
            var app = new Application();
            return app.Run();
        }
    }
}
