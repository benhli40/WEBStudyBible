using System;
using System.Collections.Generic;
using System.Linq;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class TopicalStudyService
    {
        private static List<TopicalStudyEntry> entries =
            TopicalStudyStorageService.LoadEntries();

        public static List<TopicalStudyEntry> GetAllEntries()
        {
            return entries
                .OrderBy(e => e.Topic)
                .ThenBy(e => e.Reference)
                .ToList();
        }

        public static List<TopicalStudyEntry> GetEntriesForTopic(string topic)
        {
            return entries
                .Where(e =>
                    !string.IsNullOrWhiteSpace(e.Topic) &&
                    e.Topic.Trim().Equals(topic.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Reference)
                .ToList();
        }

        public static List<TopicalStudyEntry> GetEntriesForReference(string reference)
        {
            return entries
                .Where(e =>
                    !string.IsNullOrWhiteSpace(e.Reference) &&
                    e.Reference.Trim().Equals(reference.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Topic)
                .ToList();
        }

        public static void SaveEntry(TopicalStudyEntry entry)
        {
            TopicalStudyEntry? existing =
                entries.FirstOrDefault(e => e.Id == entry.Id);

            if (existing == null)
            {
                entry.CreatedAt = DateTime.Now;
                entry.UpdatedAt = DateTime.Now;
                entries.Add(entry);
            }
            else
            {
                existing.Topic = entry.Topic;
                existing.Reference = entry.Reference;
                existing.Note = entry.Note;
                existing.UpdatedAt = DateTime.Now;
            }

            SaveChanges();
        }

        public static void DeleteEntry(TopicalStudyEntry entry)
        {
            entries.RemoveAll(e => e.Id == entry.Id);
            SaveChanges();
        }

        public static void SaveChanges()
        {
            TopicalStudyStorageService.SaveEntries(entries);
        }

        public static string GetStoragePath()
        {
            return TopicalStudyStorageService.GetStoragePath();
        }
    }
}
