using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public static class HelperUtils
{
    public static Dictionary<string, object> LoadConfig()
    {
        string baseDir = AppContext.BaseDirectory;
        string configPath = Path.Combine(baseDir, "..", "config", "config.json");
        configPath = Path.GetFullPath(configPath);

        try
        {
            if (File.Exists(configPath))
            {
                string json = File.ReadAllText(configPath);
                return JsonSerializer.Deserialize<Dictionary<string, object>>(json);
            }
        }
        catch
        {
            //hide
        }

        return new Dictionary<string, object>
        {
            { "default", "config1111111" }
        };
    }

    public static string ProcessData(object data)
    {
        if (data is Dictionary<string, object> dict)
        {
            return $"Processed {dict.Count} items";
        }

        return "No data to process";
    }

    public static string FormatOutput(string text)
    {
        return text.ToUpper();
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var config = HelperUtils.LoadConfig();
        Console.WriteLine("Config loaded:");
        foreach (var kv in config)
        {
            Console.WriteLine($"{kv.Key} = {kv.Value}");
        }

        var result = HelperUtils.ProcessData(new Dictionary<string, object>
        {
            { "a", 1 },
            { "b", 2 }
        });
        Console.WriteLine(result);

        Console.WriteLine(HelperUtils.FormatOutput("hello world"));
    }
}
