using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class BibleLibraryStorageService
    {
        private static readonly string appFolder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WEBStudyBible"
            );

        private static readonly string filePath =
            Path.Combine(appFolder, "bible_library.json");

        public static void SaveLibrary(List<BibleBookData> books)
        {
            Directory.CreateDirectory(appFolder);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(books, options);

            File.WriteAllText(filePath, json);
        }

        public static List<BibleBookData> LoadLibrary()
        {
            try
            {
                if (!File.Exists(filePath))
                    return new List<BibleBookData>();

                string json = File.ReadAllText(filePath);

                return JsonSerializer.Deserialize<List<BibleBookData>>(json)
                    ?? new List<BibleBookData>();
            }
            catch
            {
                return new List<BibleBookData>();
            }
        }

        public static string GetStoragePath()
        {
            return filePath;
        }
    }
}
