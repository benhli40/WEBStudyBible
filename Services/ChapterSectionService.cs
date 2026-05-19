using System.Collections.Generic;
using System.Linq;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class ChapterSectionService
    {
        private static List<ChapterSection> sections =
            ChapterSectionStorageService.LoadSections();

        public static void AddSection(ChapterSection section)
        {
            sections.Add(section);
            SaveChanges();
        }

        public static void DeleteSection(ChapterSection section)
        {
            sections.Remove(section);
            SaveChanges();
        }

        public static List<ChapterSection> GetAllSections()
        {
            return sections
                .OrderBy(s => s.BookName)
                .ThenBy(s => s.ChapterNumber)
                .ThenBy(s => s.VerseStart)
                .ToList();
        }

        public static List<ChapterSection> GetSectionsForChapter(string bookName, int chapterNumber)
        {
            return sections
                .Where(s =>
                    s.BookName.Trim().Equals(bookName.Trim(), System.StringComparison.OrdinalIgnoreCase) &&
                    s.ChapterNumber == chapterNumber)
                .OrderBy(s => s.VerseStart)
                .ToList();
        }

        public static List<ChapterSection> GetSectionsForChapterFromReference(string reference)
        {
            var parsed = BibleReferenceParser.TryParse(reference);

            if (parsed == null)
                return new List<ChapterSection>();

            return GetSectionsForChapter(parsed.BookName, parsed.ChapterNumber);
        }

        public static void SaveChanges()
        {
            ChapterSectionStorageService.SaveSections(sections);
        }

        public static string GetStoragePath()
        {
            return ChapterSectionStorageService.GetStoragePath();
        }
    }
}
