using System;
using System.Linq;
using System.Text;

namespace WEBStudyBible.Services
{
    public static class ExportBuilderService
    {
        public static string BuildExport(string exportType, string scope = "")
        {
            exportType = exportType.Trim();

            return exportType switch
            {
                "Everything" => BuildEverythingExport(scope),
                "Notes" => BuildNotesExport(scope),
                "References" => BuildReferencesExport(scope),
                "Chapter Sections" => BuildChapterSectionsExport(scope),
                "Word Studies" => BuildWordStudiesExport(scope),
                "Topical Studies" => BuildTopicalStudiesExport(scope),
                "Thematic Studies" => BuildThematicStudiesExport(scope),
                "Curriculum Lessons" => BuildCurriculumLessonsExport(scope),
                _ => BuildEverythingExport(scope)
            };
        }

        public static string BuildEverythingExport(string scope = "")
        {
            StringBuilder sb = new StringBuilder();

            AppendHeader(sb, "WEB Study Bible Export", scope);

            sb.AppendLine(BuildChapterSectionsExport(scope));
            sb.AppendLine(BuildNotesExport(scope));
            sb.AppendLine(BuildReferencesExport(scope));
            sb.AppendLine(BuildWordStudiesExport(scope));
            sb.AppendLine(BuildTopicalStudiesExport(scope));
            sb.AppendLine(BuildThematicStudiesExport(scope));
            sb.AppendLine(BuildCurriculumLessonsExport(scope));

            return sb.ToString();
        }

        public static string BuildNotesExport(string scope = "")
        {
            StringBuilder sb = new StringBuilder();

            AppendSectionTitle(sb, "Notes");

            var notes = NoteService.GetAllNotes();

            if (!string.IsNullOrWhiteSpace(scope))
            {
                notes = notes
                    .Where(n =>
                        !string.IsNullOrWhiteSpace(n.Reference) &&
                        n.Reference.Trim().Equals(scope.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!notes.Any())
            {
                sb.AppendLine("No notes found.");
                sb.AppendLine();
                return sb.ToString();
            }

            foreach (var note in notes)
            {
                sb.AppendLine(note.Title);

                if (!string.IsNullOrWhiteSpace(note.Reference))
                    sb.AppendLine($"Reference: {note.Reference}");

                if (!string.IsNullOrWhiteSpace(note.Body))
                    sb.AppendLine(note.Body);

                sb.AppendLine();
            }

            return sb.ToString();
        }

        public static string BuildReferencesExport(string scope = "")
        {
            StringBuilder sb = new StringBuilder();

            AppendSectionTitle(sb, "References");

            var references = ReferenceService.GetAllReferences();

            if (!string.IsNullOrWhiteSpace(scope))
            {
                references = references
                    .Where(r =>
                        !string.IsNullOrWhiteSpace(r.SourceReference) &&
                        r.SourceReference.Trim().Equals(scope.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!references.Any())
            {
                sb.AppendLine("No references found.");
                sb.AppendLine();
                return sb.ToString();
            }

            foreach (var reference in references)
            {
                sb.AppendLine($"{reference.SourceReference} → {reference.TargetReference}");

                if (!string.IsNullOrWhiteSpace(reference.Note))
                    sb.AppendLine(reference.Note);

                sb.AppendLine();
            }

            return sb.ToString();
        }

        public static string BuildChapterSectionsExport(string scope = "")
        {
            StringBuilder sb = new StringBuilder();

            AppendSectionTitle(sb, "Chapter Sections");

            var sections = ChapterSectionService.GetAllSections();

            if (!string.IsNullOrWhiteSpace(scope))
            {
                var parsed = BibleReferenceParser.TryParse(scope);

                if (parsed != null)
                {
                    sections = sections
                        .Where(s =>
                            s.BookName.Trim().Equals(parsed.BookName.Trim(), StringComparison.OrdinalIgnoreCase) &&
                            s.ChapterNumber == parsed.ChapterNumber)
                        .ToList();
                }
                else
                {
                    sections = sections
                        .Where(s => s.ReferenceRange.Contains(scope, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
            }

            if (!sections.Any())
            {
                sb.AppendLine("No chapter sections found.");
                sb.AppendLine();
                return sb.ToString();
            }

            foreach (var section in sections)
            {
                sb.AppendLine($"{section.ReferenceRange} — {section.Heading}");
            }

            sb.AppendLine();

            return sb.ToString();
        }

        public static string BuildWordStudiesExport(string scope = "")
        {
            StringBuilder sb = new StringBuilder();

            AppendSectionTitle(sb, "Word Studies");

            var entries = WordStudyService.GetAllEntries();

            if (!string.IsNullOrWhiteSpace(scope))
            {
                entries = entries
                    .Where(e =>
                        e.Reference.Trim().Equals(scope.Trim(), StringComparison.OrdinalIgnoreCase) ||
                        e.Word.Trim().Equals(scope.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!entries.Any())
            {
                sb.AppendLine("No word studies found.");
                sb.AppendLine();
                return sb.ToString();
            }

            foreach (var entry in entries)
            {
                sb.AppendLine(entry.Word);

                if (!string.IsNullOrWhiteSpace(entry.Reference))
                    sb.AppendLine($"Reference: {entry.Reference}");

                if (!string.IsNullOrWhiteSpace(entry.Definition))
                    sb.AppendLine($"Definition: {entry.Definition}");

                if (!string.IsNullOrWhiteSpace(entry.Notes))
                    sb.AppendLine(entry.Notes);

                sb.AppendLine();
            }

            return sb.ToString();
        }

        public static string BuildTopicalStudiesExport(string scope = "")
        {
            StringBuilder sb = new StringBuilder();

            AppendSectionTitle(sb, "Topical Studies");

            var entries = TopicalStudyService.GetAllEntries();

            if (!string.IsNullOrWhiteSpace(scope))
            {
                entries = entries
                    .Where(e =>
                        e.Reference.Trim().Equals(scope.Trim(), StringComparison.OrdinalIgnoreCase) ||
                        e.Topic.Trim().Equals(scope.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!entries.Any())
            {
                sb.AppendLine("No topical studies found.");
                sb.AppendLine();
                return sb.ToString();
            }

            foreach (var entry in entries)
            {
                sb.AppendLine(entry.Topic);

                if (!string.IsNullOrWhiteSpace(entry.Reference))
                    sb.AppendLine($"Reference: {entry.Reference}");

                if (!string.IsNullOrWhiteSpace(entry.Note))
                    sb.AppendLine(entry.Note);

                sb.AppendLine();
            }

            return sb.ToString();
        }

        public static string BuildThematicStudiesExport(string scope = "")
        {
            StringBuilder sb = new StringBuilder();

            AppendSectionTitle(sb, "Thematic Studies");

            var entries = ThematicStudyService.GetAllEntries();

            if (!string.IsNullOrWhiteSpace(scope))
            {
                entries = entries
                    .Where(e =>
                        e.Reference.Trim().Equals(scope.Trim(), StringComparison.OrdinalIgnoreCase) ||
                        e.Theme.Trim().Equals(scope.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!entries.Any())
            {
                sb.AppendLine("No thematic studies found.");
                sb.AppendLine();
                return sb.ToString();
            }

            foreach (var entry in entries)
            {
                sb.AppendLine(entry.Theme);

                if (!string.IsNullOrWhiteSpace(entry.Reference))
                    sb.AppendLine($"Reference: {entry.Reference}");

                if (!string.IsNullOrWhiteSpace(entry.Note))
                    sb.AppendLine(entry.Note);

                sb.AppendLine();
            }

            return sb.ToString();
        }

        public static string BuildCurriculumLessonsExport(string scope = "")
        {
            StringBuilder sb = new StringBuilder();

            AppendSectionTitle(sb, "Curriculum Lessons");

            var lessons = CurriculumService.GetAllLessons();

            if (!string.IsNullOrWhiteSpace(scope))
            {
                lessons = lessons
                    .Where(l =>
                        l.MainReference.Trim().Equals(scope.Trim(), StringComparison.OrdinalIgnoreCase) ||
                        l.Title.Contains(scope, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!lessons.Any())
            {
                sb.AppendLine("No curriculum lessons found.");
                sb.AppendLine();
                return sb.ToString();
            }

            foreach (var lesson in lessons)
            {
                sb.AppendLine(lesson.Title);

                if (!string.IsNullOrWhiteSpace(lesson.MainReference))
                    sb.AppendLine($"Main Scripture: {lesson.MainReference}");

                if (!string.IsNullOrWhiteSpace(lesson.Audience))
                    sb.AppendLine($"Audience: {lesson.Audience}");

                sb.AppendLine();

                if (!string.IsNullOrWhiteSpace(lesson.LessonBody))
                    sb.AppendLine(lesson.LessonBody);

                sb.AppendLine();
            }

            return sb.ToString();
        }

        private static void AppendHeader(StringBuilder sb, string title, string scope)
        {
            sb.AppendLine(title);
            sb.AppendLine(new string('=', title.Length));
            sb.AppendLine($"Exported: {DateTime.Now}");

            if (!string.IsNullOrWhiteSpace(scope))
                sb.AppendLine($"Scope: {scope}");

            sb.AppendLine();
        }

        private static void AppendSectionTitle(StringBuilder sb, string title)
        {
            sb.AppendLine(title);
            sb.AppendLine(new string('-', title.Length));
        }
    }
}
