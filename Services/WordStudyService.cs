using System;
using System.Collections.Generic;
using System.Linq;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class WordStudyService
    {
        private static List<WordStudyEntry> entries =
            WordStudyStorageService.LoadEntries();

        public static List<WordStudyEntry> GetAllEntries()
        {
            return entries
                .OrderBy(e => e.Word)
                .ThenBy(e => e.Reference)
                .ToList();
        }

        public static List<WordStudyEntry> GetEntriesForWord(string word)
        {
            return entries
                .Where(e =>
                    !string.IsNullOrWhiteSpace(e.Word) &&
                    e.Word.Trim().Equals(word.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Reference)
                .ToList();
        }

        public static List<WordStudyEntry> GetEntriesForReference(string reference)
        {
            return entries
                .Where(e =>
                    !string.IsNullOrWhiteSpace(e.Reference) &&
                    e.Reference.Trim().Equals(reference.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Word)
                .ToList();
        }

        public static void SaveEntry(WordStudyEntry entry)
        {
            WordStudyEntry? existing =
                entries.FirstOrDefault(e => e.Id == entry.Id);

            if (existing == null)
            {
                entry.CreatedAt = DateTime.Now;
                entry.UpdatedAt = DateTime.Now;
                entries.Add(entry);
            }
            else
            {
                existing.Word = entry.Word;
                existing.Reference = entry.Reference;
                existing.Definition = entry.Definition;
                existing.Notes = entry.Notes;
                existing.UpdatedAt = DateTime.Now;
            }

            SaveChanges();
        }

        public static void DeleteEntry(WordStudyEntry entry)
        {
            entries.RemoveAll(e => e.Id == entry.Id);
            SaveChanges();
        }

        public static void SaveChanges()
        {
            WordStudyStorageService.SaveEntries(entries);
        }

        public static string GetStoragePath()
        {
            return WordStudyStorageService.GetStoragePath();
        }
    }
}
