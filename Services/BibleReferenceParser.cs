using System;
using System.Collections.Generic;
using System.Linq;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class BibleReferenceParser
    {
        public static BibleReference? TryParse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            input = input.Trim();

            Dictionary<string, int> chapterCounts = BibleBookService.GetBibleChapterCounts();

            string? matchedBook = chapterCounts.Keys
                .OrderByDescending(book => book.Length)
                .FirstOrDefault(book =>
                    input.StartsWith(book + " ", StringComparison.OrdinalIgnoreCase));

            if (matchedBook == null)
                return null;

            string chapterVersePart = input.Substring(matchedBook.Length).Trim();

            if (string.IsNullOrWhiteSpace(chapterVersePart))
                return null;

            int chapterNumber;
            int? verseStart = null;
            int? verseEnd = null;

            if (chapterVersePart.Contains(":"))
            {
                string[] chapterVerse = chapterVersePart.Split(':');

                if (chapterVerse.Length != 2)
                    return null;

                if (!int.TryParse(chapterVerse[0], out chapterNumber))
                    return null;

                string versePart = chapterVerse[1];

                if (versePart.Contains("-"))
                {
                    string[] verseRange = versePart.Split('-');

                    if (verseRange.Length != 2)
                        return null;

                    if (!int.TryParse(verseRange[0], out int parsedStart))
                        return null;

                    if (!int.TryParse(verseRange[1], out int parsedEnd))
                        return null;

                    verseStart = parsedStart;
                    verseEnd = parsedEnd;
                }
                else
                {
                    if (!int.TryParse(versePart, out int parsedVerse))
                        return null;

                    verseStart = parsedVerse;
                }
            }
            else
            {
                if (!int.TryParse(chapterVersePart, out chapterNumber))
                    return null;
            }

            if (!chapterCounts.ContainsKey(matchedBook))
                return null;

            if (chapterNumber < 1 || chapterNumber > chapterCounts[matchedBook])
                return null;

            return new BibleReference
            {
                BookName = matchedBook,
                ChapterNumber = chapterNumber,
                VerseStart = verseStart,
                VerseEnd = verseEnd
            };
        }
    }
}
