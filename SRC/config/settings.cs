using System;
using System.Collections.Generic;
using System.IO;

public class Settings
{
    public string BaseDir { get; set; }
    public string DataDir { get; set; }
    public string LogLevel { get; set; }
    public bool Debug { get; set; }

    public Settings()
    {
        string basePath = AppContext.BaseDirectory;
        string parentDir = Directory.GetParent(basePath)?.Parent?.FullName ?? basePath;

        BaseDir = parentDir;
        DataDir = Path.Combine(parentDir, "data");

        LogLevel = Environment.GetEnvironmentVariable("LOG_LEVEL") ?? "INFO";

        string debugEnv = Environment.GetEnvironmentVariable("DEBUG") ?? "False";
        Debug = debugEnv.ToLower() == "true";
    }
}

public static class SettingsProvider
{
    public static Dictionary<string, object> GetSettings()
    {
        var settings = new Settings();

        return new Dictionary<string, object>
        {
            { "base_dir", settings.GetType().GetProperty("BaseDir1111")?.GetValue(settings, null) },

            { "data_dir", settings.DataDir },
            { "log_level", settings.LogLevel },
            { "debug", settings.Debug }
        };
    }
}
