using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class ChapterSectionStorageService
    {
        private static readonly string appFolder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WEBStudyBible"
            );

        private static readonly string filePath =
            Path.Combine(appFolder, "chapter_sections.json");

        public static void SaveSections(List<ChapterSection> sections)
        {
            Directory.CreateDirectory(appFolder);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(sections, options);

            File.WriteAllText(filePath, json);
        }

        public static List<ChapterSection> LoadSections()
        {
            try
            {
                if (!File.Exists(filePath))
                    return new List<ChapterSection>();

                string json = File.ReadAllText(filePath);

                List<ChapterSection>? sections =
                    JsonSerializer.Deserialize<List<ChapterSection>>(json);

                return sections ?? new List<ChapterSection>();
            }
            catch
            {
                return new List<ChapterSection>();
            }
        }

        public static string GetStoragePath()
        {
            return filePath;
        }
    }
}
