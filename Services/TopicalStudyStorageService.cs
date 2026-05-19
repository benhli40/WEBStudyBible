using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class TopicalStudyStorageService
    {
        private static readonly string appFolder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WEBStudyBible"
            );

        private static readonly string filePath =
            Path.Combine(appFolder, "topical_studies.json");

        public static void SaveEntries(List<TopicalStudyEntry> entries)
        {
            Directory.CreateDirectory(appFolder);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(entries, options);
            File.WriteAllText(filePath, json);
        }

        public static List<TopicalStudyEntry> LoadEntries()
        {
            try
            {
                if (!File.Exists(filePath))
                    return new List<TopicalStudyEntry>();

                string json = File.ReadAllText(filePath);

                List<TopicalStudyEntry>? entries =
                    JsonSerializer.Deserialize<List<TopicalStudyEntry>>(json);

                return entries ?? new List<TopicalStudyEntry>();
            }
            catch
            {
                return new List<TopicalStudyEntry>();
            }
        }

        public static string GetStoragePath()
        {
            return filePath;
        }
    }
}
