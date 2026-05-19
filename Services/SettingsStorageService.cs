using System;
using System.IO;
using System.Text.Json;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class SettingsStorageService
    {
        private static readonly string appFolder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WEBStudyBible"
            );

        private static readonly string filePath =
            Path.Combine(appFolder, "settings.json");

        public static void SaveSettings(AppSettings settings)
        {
            Directory.CreateDirectory(appFolder);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(settings, options);
            File.WriteAllText(filePath, json);
        }

        public static AppSettings LoadSettings()
        {
            try
            {
                if (!File.Exists(filePath))
                    return new AppSettings();

                string json = File.ReadAllText(filePath);

                return JsonSerializer.Deserialize<AppSettings>(json)
                    ?? new AppSettings();
            }
            catch
            {
                return new AppSettings();
            }
        }

        public static string GetStoragePath()
        {
            return filePath;
        }
    }
}
