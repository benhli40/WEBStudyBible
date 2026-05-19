using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class CurriculumStorageService
    {
        private static readonly string appFolder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WEBStudyBible"
            );

        private static readonly string filePath =
            Path.Combine(appFolder, "curriculum_lessons.json");

        public static void SaveLessons(List<CurriculumLesson> lessons)
        {
            Directory.CreateDirectory(appFolder);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(lessons, options);
            File.WriteAllText(filePath, json);
        }

        public static List<CurriculumLesson> LoadLessons()
        {
            try
            {
                if (!File.Exists(filePath))
                    return new List<CurriculumLesson>();

                string json = File.ReadAllText(filePath);

                List<CurriculumLesson>? lessons =
                    JsonSerializer.Deserialize<List<CurriculumLesson>>(json);

                return lessons ?? new List<CurriculumLesson>();
            }
            catch
            {
                return new List<CurriculumLesson>();
            }
        }

        public static string GetStoragePath()
        {
            return filePath;
        }
    }
}
