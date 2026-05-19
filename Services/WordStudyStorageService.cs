using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class WordStudyStorageService
    {
        private static readonly string appFolder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WEBStudyBible"
            );

        private static readonly string filePath =
            Path.Combine(appFolder, "word_studies.json");

        public static void SaveEntries(List<WordStudyEntry> entries)
        {
            Directory.CreateDirectory(appFolder);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(entries, options);
            File.WriteAllText(filePath, json);
        }

        public static List<WordStudyEntry> LoadEntries()
        {
            try
            {
                if (!File.Exists(filePath))
                    return new List<WordStudyEntry>();

                string json = File.ReadAllText(filePath);

                List<WordStudyEntry>? entries =
                    JsonSerializer.Deserialize<List<WordStudyEntry>>(json);

                return entries ?? new List<WordStudyEntry>();
            }
            catch
            {
                return new List<WordStudyEntry>();
            }
        }

        public static string GetStoragePath()
        {
            return filePath;
        }
    }
}
