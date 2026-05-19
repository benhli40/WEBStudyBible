using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class UsfmParserService
    {
        public static BibleBookData ParseBookFile(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);

            BibleBookData book = new BibleBookData
            {
                BookCode = Path.GetFileNameWithoutExtension(filePath),
                BookName = Path.GetFileNameWithoutExtension(filePath)
            };

            BibleChapterData? currentChapter = null;
            BibleVerse? currentVerse = null;

            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                if (line.StartsWith(@"\id "))
                {
                    string id = line.Substring(4).Trim();

                    if (!string.IsNullOrWhiteSpace(id))
                    {
                        book.BookCode = id.Split(' ').FirstOrDefault() ?? id;
                        book.BookName = NormalizeBookName(book.BookCode);
                    }

                    continue;
                }

                if (line.StartsWith(@"\toc1 "))
                {
                    if (string.IsNullOrWhiteSpace(book.BookName) ||
                        book.BookName == book.BookCode)
                    {
                        book.BookName = line.Substring(6).Trim();
                    }

                    continue;
                }

                if (line.StartsWith(@"\h ") && string.IsNullOrWhiteSpace(book.BookName))
                {
                    book.BookName = line.Substring(3).Trim();
                    continue;
                }

                if (line.StartsWith(@"\c "))
                {
                    string chapterText = line.Substring(3).Trim();

                    if (int.TryParse(chapterText, out int chapterNumber))
                    {
                        currentChapter = new BibleChapterData
                        {
                            ChapterNumber = chapterNumber
                        };

                        book.Chapters.Add(currentChapter);
                        currentVerse = null;
                    }

                    continue;
                }

                if (line.StartsWith(@"\v "))
                {
                    if (currentChapter == null)
                        continue;

                    string verseLine = line.Substring(3).Trim();

                    Match match = Regex.Match(verseLine, @"^(\d+)\s+(.*)$");

                    if (match.Success)
                    {
                        int verseNumber = int.Parse(match.Groups[1].Value);
                        string verseText = CleanUsfmText(match.Groups[2].Value);

                        currentVerse = new BibleVerse
                        {
                            VerseNumber = verseNumber,
                            Text = verseText
                        };

                        currentChapter.Verses.Add(currentVerse);
                    }

                    continue;
                }

                if (line.StartsWith(@"\p"))
                {
                    continue;
                }

                if (currentVerse != null)
                {
                    currentVerse.Text += " " + CleanUsfmText(line);
                }
            }

            return book;
        }

        private static string NormalizeBookName(string bookCode)
        {
            return bookCode.ToUpper() switch
            {
                "GEN" => "Genesis",
                "EXO" => "Exodus",
                "LEV" => "Leviticus",
                "NUM" => "Numbers",
                "DEU" => "Deuteronomy",
                "JOS" => "Joshua",
                "JDG" => "Judges",
                "RUT" => "Ruth",
                "1SA" => "1 Samuel",
                "2SA" => "2 Samuel",
                "1KI" => "1 Kings",
                "2KI" => "2 Kings",
                "1CH" => "1 Chronicles",
                "2CH" => "2 Chronicles",
                "EZR" => "Ezra",
                "NEH" => "Nehemiah",
                "EST" => "Esther",
                "JOB" => "Job",
                "PSA" => "Psalms",
                "PRO" => "Proverbs",
                "ECC" => "Ecclesiastes",
                "SNG" => "Song of Solomon",
                "ISA" => "Isaiah",
                "JER" => "Jeremiah",
                "LAM" => "Lamentations",
                "EZK" => "Ezekiel",
                "DAN" => "Daniel",
                "HOS" => "Hosea",
                "JOL" => "Joel",
                "AMO" => "Amos",
                "OBA" => "Obadiah",
                "JON" => "Jonah",
                "MIC" => "Micah",
                "NAM" => "Nahum",
                "HAB" => "Habakkuk",
                "ZEP" => "Zephaniah",
                "HAG" => "Haggai",
                "ZEC" => "Zechariah",
                "MAL" => "Malachi",

                "MAT" => "Matthew",
                "MRK" => "Mark",
                "LUK" => "Luke",
                "JHN" => "John",
                "ACT" => "Acts",
                "ROM" => "Romans",
                "1CO" => "1 Corinthians",
                "2CO" => "2 Corinthians",
                "GAL" => "Galatians",
                "EPH" => "Ephesians",
                "PHP" => "Philippians",
                "COL" => "Colossians",
                "1TH" => "1 Thessalonians",
                "2TH" => "2 Thessalonians",
                "1TI" => "1 Timothy",
                "2TI" => "2 Timothy",
                "TIT" => "Titus",
                "PHM" => "Philemon",
                "HEB" => "Hebrews",
                "JAS" => "James",
                "1PE" => "1 Peter",
                "2PE" => "2 Peter",
                "1JN" => "1 John",
                "2JN" => "2 John",
                "3JN" => "3 John",
                "JUD" => "Jude",
                "REV" => "Revelation",

                _ => bookCode
            };
        }

        private static string CleanUsfmText(string text)
        {
            return ScriptureTextCleanerService.Clean(text);
        }
    }
}
