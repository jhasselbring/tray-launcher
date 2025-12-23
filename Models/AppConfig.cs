using System.Collections.Generic;

namespace Runner.Models
{
    public class AppConfig
    {
        public string Name { get; set; } = "Runner";
        public string TrayTitle { get; set; } = "Runner";
        public IconConfig? Icon { get; set; }
        public MenuConfig Menu { get; set; } = new MenuConfig();
        public LoggingConfig? Logging { get; set; }
    }

    public class IconConfig
    {
        public string? Path { get; set; }
        public int[]? Color { get; set; }
        public string? Text { get; set; }
        public int[]? TextColor { get; set; }
    }

    public class MenuConfig
    {
        public List<MenuItemConfig> Items { get; set; } = new List<MenuItemConfig>();
    }

    public class MenuItemConfig
    {
        public string Label { get; set; } = "";
        public string? Command { get; set; }
        public string? Action { get; set; }
        public string? WorkingDir { get; set; }
        public bool LongRunning { get; set; }
        public bool Default { get; set; }
        public string EnabledWhen { get; set; } = "always";
        public string ShowWhen { get; set; } = "always";
    }

    public class LoggingConfig
    {
        public bool Enabled { get; set; } = true;
        public string Level { get; set; } = "info";
        public int MaxLines { get; set; } = 10000;
    }
}
