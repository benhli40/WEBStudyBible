using System.Linq;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class AssistantContextService
    {
        public static AssistantContext BuildContext(string reference)
        {
            var settings = SettingsService.GetSettings();

            AssistantContext context = new AssistantContext
            {
                Reference = reference
            };

            var parsed = BibleReferenceParser.TryParse(reference);

            if (parsed != null)
            {
                var chapter = BibleTextService.GetChapter(parsed.BookName, parsed.ChapterNumber);
                context.ScriptureText = chapter.Text;
            }

            if (settings.IncludeNotesInAssistantContext)
            {
                context.Notes = NoteService.GetNotesForReference(reference)
                    .Select(n =>
                        string.IsNullOrWhiteSpace(n.Body)
                            ? n.Title
                            : $"{n.Title}\n{n.Body}")
                    .ToList();
            }

            if (settings.IncludeReferencesInAssistantContext)
            {
                context.References = ReferenceService.GetReferencesForSource(reference)
                    .Select(r =>
                        string.IsNullOrWhiteSpace(r.Note)
                            ? $"{r.SourceReference} → {r.TargetReference}"
                            : $"{r.SourceReference} → {r.TargetReference}\n{r.Note}")
                    .ToList();
            }

            if (settings.IncludeWordStudiesInAssistantContext)
            {
                context.WordStudies = WordStudyService.GetEntriesForReference(reference)
                    .Select(w =>
                        $"{w.Word}\nDefinition: {w.Definition}\n{w.Notes}".Trim())
                    .ToList();
            }

            if (settings.IncludeTopicalStudiesInAssistantContext)
            {
                context.TopicalStudies = TopicalStudyService.GetEntriesForReference(reference)
                    .Select(t =>
                        string.IsNullOrWhiteSpace(t.Note)
                            ? t.Topic
                            : $"{t.Topic}\n{t.Note}")
                    .ToList();
            }

            if (settings.IncludeThematicStudiesInAssistantContext)
            {
                context.ThematicStudies = ThematicStudyService.GetEntriesForReference(reference)
                    .Select(t =>
                        string.IsNullOrWhiteSpace(t.Note)
                            ? t.Theme
                            : $"{t.Theme}\n{t.Note}")
                    .ToList();
            }

            if (settings.IncludeCurriculumInAssistantContext)
            {
                context.CurriculumLessons = CurriculumService.GetAllLessons()
                    .Where(l =>
                        !string.IsNullOrWhiteSpace(l.MainReference) &&
                        l.MainReference.Trim().Equals(reference.Trim(), System.StringComparison.OrdinalIgnoreCase))
                    .Select(l =>
                        string.IsNullOrWhiteSpace(l.LessonBody)
                            ? l.Title
                            : $"{l.Title}\n{l.LessonBody}")
                    .ToList();
            }

            return context;
        }
    }
}
