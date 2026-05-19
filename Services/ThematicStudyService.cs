using System;
using System.Collections.Generic;
using System.Linq;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class ThematicStudyService
    {
        private static List<ThematicStudyEntry> entries =
            ThematicStudyStorageService.LoadEntries();

        public static List<ThematicStudyEntry> GetAllEntries()
        {
            return entries
                .OrderBy(e => e.Theme)
                .ThenBy(e => e.Reference)
                .ToList();
        }

        public static List<ThematicStudyEntry> GetEntriesForTheme(string theme)
        {
            return entries
                .Where(e =>
                    !string.IsNullOrWhiteSpace(e.Theme) &&
                    e.Theme.Trim().Equals(theme.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Reference)
                .ToList();
        }

        public static List<ThematicStudyEntry> GetEntriesForReference(string reference)
        {
            return entries
                .Where(e =>
                    !string.IsNullOrWhiteSpace(e.Reference) &&
                    e.Reference.Trim().Equals(reference.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Theme)
                .ToList();
        }

        public static void SaveEntry(ThematicStudyEntry entry)
        {
            ThematicStudyEntry? existing =
                entries.FirstOrDefault(e => e.Id == entry.Id);

            if (existing == null)
            {
                entry.CreatedAt = DateTime.Now;
                entry.UpdatedAt = DateTime.Now;
                entries.Add(entry);
            }
            else
            {
                existing.Theme = entry.Theme;
                existing.Reference = entry.Reference;
                existing.Note = entry.Note;
                existing.UpdatedAt = DateTime.Now;
            }

            SaveChanges();
        }

        public static void DeleteEntry(ThematicStudyEntry entry)
        {
            entries.RemoveAll(e => e.Id == entry.Id);
            SaveChanges();
        }

        public static void SaveChanges()
        {
            ThematicStudyStorageService.SaveEntries(entries);
        }

        public static string GetStoragePath()
        {
            return ThematicStudyStorageService.GetStoragePath();
        }
    }
}