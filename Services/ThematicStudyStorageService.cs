using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class ThematicStudyStorageService
    {
        private static readonly string appFolder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WEBStudyBible"
            );

        private static readonly string filePath =
            Path.Combine(appFolder, "thematic_studies.json");

        public static void SaveEntries(List<ThematicStudyEntry> entries)
        {
            Directory.CreateDirectory(appFolder);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(entries, options);
            File.WriteAllText(filePath, json);
        }

        public static List<ThematicStudyEntry> LoadEntries()
        {
            try
            {
                if (!File.Exists(filePath))
                    return new List<ThematicStudyEntry>();

                string json = File.ReadAllText(filePath);

                List<ThematicStudyEntry>? entries =
                    JsonSerializer.Deserialize<List<ThematicStudyEntry>>(json);

                return entries ?? new List<ThematicStudyEntry>();
            }
            catch
            {
                return new List<ThematicStudyEntry>();
            }
        }

        public static string GetStoragePath()
        {
            return filePath;
        }
    }
}
