using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class ReferenceStorageService
    {
        private static readonly string appFolder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WEBStudyBible"
            );

        private static readonly string filePath =
            Path.Combine(appFolder, "references.json");

        public static void SaveReferences(List<ReferenceEntry> references)
        {
            Directory.CreateDirectory(appFolder);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(references, options);
            File.WriteAllText(filePath, json);
        }

        public static List<ReferenceEntry> LoadReferences()
        {
            try
            {
                if (!File.Exists(filePath))
                    return new List<ReferenceEntry>();

                string json = File.ReadAllText(filePath);

                List<ReferenceEntry>? references =
                    JsonSerializer.Deserialize<List<ReferenceEntry>>(json);

                return references ?? new List<ReferenceEntry>();
            }
            catch
            {
                return new List<ReferenceEntry>();
            }
        }

        public static string GetStoragePath()
        {
            return filePath;
        }
    }
}
