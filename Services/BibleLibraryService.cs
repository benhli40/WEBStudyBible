using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class BibleLibraryService
    {
        private static List<BibleBookData> books =
            BibleLibraryStorageService.LoadLibrary();

        public static void ImportUsfmFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
                return;

            string[] files = Directory
                .GetFiles(folderPath, "*.*", SearchOption.AllDirectories)
                .Where(f =>
                    f.EndsWith(".usfm", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".sfm", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            List<BibleBookData> importedBooks = new List<BibleBookData>();

            foreach (string file in files)
            {
                BibleBookData book = UsfmParserService.ParseBookFile(file);

                if (!string.IsNullOrWhiteSpace(book.BookName) &&
                    book.Chapters.Count > 0)
                {
                    importedBooks.Add(book);
                }
            }

            books = importedBooks
                .OrderBy(b => GetBookSortOrder(b.BookName))
                .ToList();

            BibleLibraryStorageService.SaveLibrary(books);
        }

        public static bool HasBibleLoaded()
        {
            return books.Any();
        }

        public static List<BibleBookData> GetBooks()
        {
            return books.ToList();
        }

        public static BibleChapterData? GetChapter(string bookName, int chapterNumber)
        {
            string normalizedRequested = NormalizeBookNameForMatching(bookName);

            BibleBookData? book = books.FirstOrDefault(b =>
                NormalizeBookNameForMatching(b.BookName) == normalizedRequested ||
                NormalizeBookNameForMatching(b.BookCode) == normalizedRequested);

            if (book == null)
                return null;

            return book.Chapters.FirstOrDefault(c => c.ChapterNumber == chapterNumber);
        }

        public static int GetLoadedBookCount()
        {
            return books.Count;
        }

        public static string GetLoadedBooksDebugText()
        {
            if (!books.Any())
                return "No Bible books loaded.";

            return string.Join(
                Environment.NewLine,
                books.Select(b =>
                    $"{b.BookName} ({b.BookCode}) - {b.Chapters.Count} chapter(s), {b.Chapters.Sum(c => c.Verses.Count)} verse(s)")
            );
        }

        public static string GetChapterDebugText(string bookName, int chapterNumber)
        {
            BibleChapterData? chapter = GetChapter(bookName, chapterNumber);

            if (chapter == null)
            {
                return
                    $"Could not find {bookName} {chapterNumber}.\n\n" +
                    "Loaded books:\n" +
                    GetLoadedBooksDebugText();
            }

            return
                $"Found {bookName} {chapterNumber}.\n" +
                $"Verses loaded: {chapter.Verses.Count}\n\n" +
                string.Join(
                    Environment.NewLine,
                    chapter.Verses.Take(5).Select(v => $"{v.VerseNumber}. {v.Text}")
                );
        }

        private static string NormalizeBookNameForMatching(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            value = value.Trim();

            return value.ToUpper() switch
            {
                "GEN" => "GENESIS",
                "EXO" => "EXODUS",
                "LEV" => "LEVITICUS",
                "NUM" => "NUMBERS",
                "DEU" => "DEUTERONOMY",
                "JOS" => "JOSHUA",
                "JDG" => "JUDGES",
                "RUT" => "RUTH",
                "1SA" => "1 SAMUEL",
                "2SA" => "2 SAMUEL",
                "1KI" => "1 KINGS",
                "2KI" => "2 KINGS",
                "1CH" => "1 CHRONICLES",
                "2CH" => "2 CHRONICLES",
                "EZR" => "EZRA",
                "NEH" => "NEHEMIAH",
                "EST" => "ESTHER",
                "JOB" => "JOB",
                "PSA" => "PSALMS",
                "PRO" => "PROVERBS",
                "ECC" => "ECCLESIASTES",
                "SNG" => "SONG OF SOLOMON",
                "ISA" => "ISAIAH",
                "JER" => "JEREMIAH",
                "LAM" => "LAMENTATIONS",
                "EZK" => "EZEKIEL",
                "DAN" => "DANIEL",
                "HOS" => "HOSEA",
                "JOL" => "JOEL",
                "AMO" => "AMOS",
                "OBA" => "OBADIAH",
                "JON" => "JONAH",
                "MIC" => "MICAH",
                "NAM" => "NAHUM",
                "HAB" => "HABAKKUK",
                "ZEP" => "ZEPHANIAH",
                "HAG" => "HAGGAI",
                "ZEC" => "ZECHARIAH",
                "MAL" => "MALACHI",

                "MAT" => "MATTHEW",
                "MRK" => "MARK",
                "LUK" => "LUKE",
                "JHN" => "JOHN",
                "ACT" => "ACTS",
                "ROM" => "ROMANS",
                "1CO" => "1 CORINTHIANS",
                "2CO" => "2 CORINTHIANS",
                "GAL" => "GALATIANS",
                "EPH" => "EPHESIANS",
                "PHP" => "PHILIPPIANS",
                "COL" => "COLOSSIANS",
                "1TH" => "1 THESSALONIANS",
                "2TH" => "2 THESSALONIANS",
                "1TI" => "1 TIMOTHY",
                "2TI" => "2 TIMOTHY",
                "TIT" => "TITUS",
                "PHM" => "PHILEMON",
                "HEB" => "HEBREWS",
                "JAS" => "JAMES",
                "1PE" => "1 PETER",
                "2PE" => "2 PETER",
                "1JN" => "1 JOHN",
                "2JN" => "2 JOHN",
                "3JN" => "3 JOHN",
                "JUD" => "JUDE",
                "REV" => "REVELATION",

                _ => value.ToUpper()
            };
        }

        private static int GetBookSortOrder(string bookName)
        {
            List<string> order = BibleBookService
                .GetOldTestamentBooks()
                .Concat(BibleBookService.GetNewTestamentBooks())
                .ToList();

            int index = order.FindIndex(b =>
                b.Equals(bookName, StringComparison.OrdinalIgnoreCase));

            return index >= 0 ? index : 999;
        }
    }
}
