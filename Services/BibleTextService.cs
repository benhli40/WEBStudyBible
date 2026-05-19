using System.Collections.Generic;
using System.Linq;
using System.Text;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class BibleTextService
    {
        public static BibleChapter GetChapter(string bookName, int chapterNumber)
        {
            return new BibleChapter
            {
                BookName = bookName,
                ChapterNumber = chapterNumber,
                Text = BuildChapterText(bookName, chapterNumber)
            };
        }

        private static string BuildChapterText(string bookName, int chapterNumber)
        {
            string chapterReference = $"{bookName} {chapterNumber}";

            var actualChapter = BibleLibraryService.GetChapter(bookName, chapterNumber);

            var sections = ChapterSectionService.GetSectionsForChapter(bookName, chapterNumber);
            var notes = NoteService.GetNotesForReference(chapterReference);
            var references = ReferenceService.GetReferencesForSource(chapterReference);
            var wordEntries = WordStudyService.GetEntriesForReference(chapterReference);
            var topicalEntries = TopicalStudyService.GetEntriesForReference(chapterReference);
            var thematicEntries = ThematicStudyService.GetEntriesForReference(chapterReference);

            StringBuilder sb = new StringBuilder();

            sb.AppendLine(chapterReference);
            sb.AppendLine();

            if (actualChapter != null && actualChapter.Verses.Any())
            {
                sb.AppendLine("Scripture Text");
                sb.AppendLine("────────────────────");
                sb.AppendLine();

                if (sections.Any())
                {
                    foreach (var section in sections.OrderBy(s => s.VerseStart))
                    {
                        sb.AppendLine(section.Heading);
                        sb.AppendLine(section.ReferenceRange);
                        sb.AppendLine();

                        string sectionText = BuildVerseRangeText(
                            actualChapter.Verses,
                            section.VerseStart,
                            section.VerseEnd
                        );

                        sb.AppendLine(sectionText);
                        sb.AppendLine();
                    }
                }
                else
                {
                    string fullChapterText = BuildVerseRangeText(
                        actualChapter.Verses,
                        1,
                        actualChapter.Verses.Max(v => v.VerseNumber)
                    );

                    sb.AppendLine(fullChapterText);
                    sb.AppendLine();
                }
            }
            else
            {
                sb.AppendLine("Bible chapter text was not found.");
                sb.AppendLine();
                sb.AppendLine("Use the USFM import tool to load WEB Bible USFM files.");

                if (SettingsService.GetSettings().ShowBibleDebugInfo)
                {
                    sb.AppendLine();
                    sb.AppendLine("Debug Information");
                    sb.AppendLine("────────────────────");
                    sb.AppendLine(BibleLibraryService.GetChapterDebugText(bookName, chapterNumber));
                }

                sb.AppendLine();
            }

            if (notes.Any())
            {
                sb.AppendLine();
                sb.AppendLine("Attached Notes");
                sb.AppendLine("────────────────────");
                sb.AppendLine();

                foreach (var note in notes)
                {
                    sb.AppendLine(note.Title);

                    if (!string.IsNullOrWhiteSpace(note.Body))
                        sb.AppendLine(note.Body);

                    sb.AppendLine();
                }
            }

            if (references.Any())
            {
                sb.AppendLine();
                sb.AppendLine("Attached References");
                sb.AppendLine("────────────────────");
                sb.AppendLine();

                foreach (var reference in references)
                {
                    sb.AppendLine($"{reference.SourceReference} → {reference.TargetReference}");

                    if (!string.IsNullOrWhiteSpace(reference.Note))
                        sb.AppendLine(reference.Note);

                    sb.AppendLine();
                }
            }

            if (wordEntries.Any())
            {
                sb.AppendLine();
                sb.AppendLine("Word Study Entries");
                sb.AppendLine("────────────────────");
                sb.AppendLine();

                foreach (var entry in wordEntries)
                {
                    sb.AppendLine(entry.Word);

                    if (!string.IsNullOrWhiteSpace(entry.Definition))
                        sb.AppendLine($"Definition: {entry.Definition}");

                    if (!string.IsNullOrWhiteSpace(entry.Notes))
                        sb.AppendLine(entry.Notes);

                    sb.AppendLine();
                }
            }

            if (topicalEntries.Any())
            {
                sb.AppendLine();
                sb.AppendLine("Topical Study Entries");
                sb.AppendLine("────────────────────");
                sb.AppendLine();

                foreach (var entry in topicalEntries)
                {
                    sb.AppendLine(entry.Topic);

                    if (!string.IsNullOrWhiteSpace(entry.Note))
                        sb.AppendLine(entry.Note);

                    sb.AppendLine();
                }
            }

            if (thematicEntries.Any())
            {
                sb.AppendLine();
                sb.AppendLine("Thematic Study Entries");
                sb.AppendLine("────────────────────");
                sb.AppendLine();

                foreach (var entry in thematicEntries)
                {
                    sb.AppendLine(entry.Theme);

                    if (!string.IsNullOrWhiteSpace(entry.Note))
                        sb.AppendLine(entry.Note);

                    sb.AppendLine();
                }
            }

            return sb.ToString();
        }

        private static string BuildVerseRangeText(IEnumerable<BibleVerse> verses, int verseStart, int verseEnd)
        {
            StringBuilder scriptureText = new StringBuilder();

            foreach (var verse in verses
                .Where(v => v.VerseNumber >= verseStart && v.VerseNumber <= verseEnd)
                .OrderBy(v => v.VerseNumber))
            {
                string cleanVerseText = ScriptureTextCleanerService.Clean(verse.Text);
                if (SettingsService.GetSettings().ShowVerseNumbersInline)
                {
                    scriptureText.Append($"{verse.VerseNumber} {cleanVerseText} ");
                }
                else
                {
                    scriptureText.AppendLine($"{verse.VerseNumber}. {cleanVerseText}");
                    scriptureText.AppendLine();
                }
            }

            return scriptureText.ToString().Trim();
        }
    }
}
