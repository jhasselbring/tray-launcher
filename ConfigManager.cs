using System;
using System.IO;
using System.Text.Json;
using Runner.Models;

namespace Runner
{
    public class ConfigManager
    {
        private const string ConfigFileName = "runner.json";

        public static AppConfig Load()
        {
            var configPath = Path.Combine(AppContext.BaseDirectory, ConfigFileName);

            if (!File.Exists(configPath))
            {
                throw new FileNotFoundException(
                    $"Configuration file not found: {configPath}\n\n" +
                    $"Please create a runner.json file in the same directory as Runner.exe"
                );
            }

            try
            {
                var json = File.ReadAllText(configPath);
                var config = JsonSerializer.Deserialize<AppConfig>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                });

                if (config == null)
                {
                    throw new InvalidOperationException("Failed to deserialize configuration");
                }

                Validate(config);
                return config;
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException(
                    $"Invalid JSON in config.json:\n{ex.Message}",
                    ex
                );
            }
        }

        private static void Validate(AppConfig config)
        {
            if (string.IsNullOrWhiteSpace(config.Name))
            {
                throw new InvalidOperationException("Configuration 'name' is required");
            }

            if (config.Menu?.Items == null || config.Menu.Items.Count == 0)
            {
                throw new InvalidOperationException("Configuration must have at least one menu item");
            }

            foreach (var item in config.Menu.Items)
            {
                if (string.IsNullOrWhiteSpace(item.Label))
                {
                    throw new InvalidOperationException("Menu item 'label' is required");
                }

                if (item.Label != "separator" &&
                    string.IsNullOrWhiteSpace(item.Command) &&
                    string.IsNullOrWhiteSpace(item.Action))
                {
                    throw new InvalidOperationException(
                        $"Menu item '{item.Label}' must have either 'command' or 'action'"
                    );
                }
            }
        }
    }
}
