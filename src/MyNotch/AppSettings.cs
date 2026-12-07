using System;
using System.IO;
using System.Text.Json;

namespace MyNotch
{
    public static class AppSettings
    {
        public static int CollapseDelayMs { get; set; } = 700;
        public static int ExpandMs { get; set; } = 150;
        public static double CollapsedWidth { get; set; } = 220;
        public static double CollapsedHeight { get; set; } = 32;
        public static double ExpandedWidth { get; set; } = 520;
        public static double ExpandedHeight { get; set; } = 180;

        private static string FilePath
        {
            get
            {
                var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MyNotch");
                return Path.Combine(dir, "settings.json");
            }
        }

        public static void Load()
        {
            var dir = Path.GetDirectoryName(FilePath)!;
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            if (!File.Exists(FilePath))
            {
                Save();
                return;
            }
            try
            {
                var json = File.ReadAllText(FilePath);
                var data = JsonSerializer.Deserialize<SettingsData>(json);
                if (data != null)
                {
                    CollapseDelayMs = data.CollapseDelayMs;
                    ExpandMs = data.ExpandMs;
                    CollapsedWidth = data.CollapsedWidth;
                    CollapsedHeight = data.CollapsedHeight;
                    ExpandedWidth = data.ExpandedWidth;
                    ExpandedHeight = data.ExpandedHeight;
                }
            }
            catch
            {
                CollapseDelayMs = 700;
                ExpandMs = 150;
                CollapsedWidth = 220;
                CollapsedHeight = 32;
                ExpandedWidth = 520;
                ExpandedHeight = 180;
                Save();
            }
        }

        public static void Save()
        {
            var dir = Path.GetDirectoryName(FilePath)!;
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            var data = new SettingsData
            {
                CollapseDelayMs = CollapseDelayMs,
                ExpandMs = ExpandMs,
                CollapsedWidth = CollapsedWidth,
                CollapsedHeight = CollapsedHeight,
                ExpandedWidth = ExpandedWidth,
                ExpandedHeight = ExpandedHeight
            };
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        private class SettingsData
        {
            public int CollapseDelayMs { get; set; } = 700;
            public int ExpandMs { get; set; } = 150;
            public double CollapsedWidth { get; set; } = 220;
            public double CollapsedHeight { get; set; } = 32;
            public double ExpandedWidth { get; set; } = 520;
            public double ExpandedHeight { get; set; } = 180;
        }
    }
}
