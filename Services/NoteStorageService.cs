using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class NoteStorageService
    {
        private static readonly string appFolder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WEBStudyBible"
            );

        private static readonly string filePath =
            Path.Combine(appFolder, "notes.json");

        public static void SaveNotes(List<NoteEntry> notes)
        {
            Directory.CreateDirectory(appFolder);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(notes, options);
            File.WriteAllText(filePath, json);
        }

        public static List<NoteEntry> LoadNotes()
        {
            try
            {
                if (!File.Exists(filePath))
                    return new List<NoteEntry>();

                string json = File.ReadAllText(filePath);

                List<NoteEntry>? notes =
                    JsonSerializer.Deserialize<List<NoteEntry>>(json);

                return notes ?? new List<NoteEntry>();
            }
            catch
            {
                return new List<NoteEntry>();
            }
        }

        public static string GetStoragePath()
        {
            return filePath;
        }
    }
}
