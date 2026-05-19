using System;
using System.Collections.Generic;
using System.Linq;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class CurriculumService
    {
        private static List<CurriculumLesson> lessons =
            CurriculumStorageService.LoadLessons();

        public static List<CurriculumLesson> GetAllLessons()
        {
            return lessons
                .OrderByDescending(l => l.UpdatedAt)
                .ToList();
        }

        public static void SaveLesson(CurriculumLesson lesson)
        {
            CurriculumLesson? existing =
                lessons.FirstOrDefault(l => l.Id == lesson.Id);

            if (existing == null)
            {
                lesson.CreatedAt = DateTime.Now;
                lesson.UpdatedAt = DateTime.Now;
                lessons.Add(lesson);
            }
            else
            {
                existing.Title = lesson.Title;
                existing.MainReference = lesson.MainReference;
                existing.Audience = lesson.Audience;
                existing.BigIdea = lesson.BigIdea;
                existing.Objectives = lesson.Objectives;
                existing.OpeningQuestion = lesson.OpeningQuestion;
                existing.LessonBody = lesson.LessonBody;
                existing.DiscussionQuestions = lesson.DiscussionQuestions;
                existing.Application = lesson.Application;
                existing.ClosingSummary = lesson.ClosingSummary;
                existing.UpdatedAt = DateTime.Now;
            }

            SaveChanges();
        }

        public static void DeleteLesson(CurriculumLesson lesson)
        {
            lessons.RemoveAll(l => l.Id == lesson.Id);
            SaveChanges();
        }

        public static string BuildLessonFromStudyData(string title, string reference, string audience)
        {
            var sections = ChapterSectionService.GetSectionsForChapterFromReference(reference);
            var notes = NoteService.GetNotesForReference(reference);
            var references = ReferenceService.GetReferencesForSource(reference);
            var wordEntries = WordStudyService.GetEntriesForReference(reference);
            var topicalEntries = TopicalStudyService.GetEntriesForReference(reference);
            var thematicEntries = ThematicStudyService.GetEntriesForReference(reference);

            string lessonTitle = string.IsNullOrWhiteSpace(title)
                ? $"Lesson on {reference}"
                : title;

            string lessonAudience = string.IsNullOrWhiteSpace(audience)
                ? "General Bible Study"
                : audience;

            List<string> lines = new List<string>();

            lines.Add(lessonTitle);
            lines.Add(new string('=', lessonTitle.Length));
            lines.Add("");
            lines.Add($"Main Scripture: {reference}");
            lines.Add($"Audience: {lessonAudience}");
            lines.Add("");
            lines.Add("Big Idea");
            lines.Add("--------");
            lines.Add("Write the central truth of this passage here.");
            lines.Add("");
            lines.Add("Lesson Objectives");
            lines.Add("-----------------");
            lines.Add("1. Understand the main message of the passage.");
            lines.Add("2. Observe key words, themes, and references connected to the passage.");
            lines.Add("3. Apply the passage faithfully and practically.");
            lines.Add("");
            lines.Add("Opening Question");
            lines.Add("----------------");
            lines.Add("What stands out to you when you first read this passage?");
            lines.Add("");

            if (sections.Any())
            {
                lines.Add("Chapter Sections");
                lines.Add("----------------");
                foreach (var section in sections)
                {
                    lines.Add($"{section.ReferenceRange} — {section.Heading}");
                }
                lines.Add("");
            }

            if (notes.Any())
            {
                lines.Add("Study Notes");
                lines.Add("-----------");
                foreach (var note in notes)
                {
                    lines.Add(note.Title);
                    if (!string.IsNullOrWhiteSpace(note.Body))
                        lines.Add(note.Body);
                    lines.Add("");
                }
            }

            if (references.Any())
            {
                lines.Add("Cross References");
                lines.Add("----------------");
                foreach (var crossReference in references)
                {
                    lines.Add($"{crossReference.SourceReference} → {crossReference.TargetReference}");
                    if (!string.IsNullOrWhiteSpace(crossReference.Note))
                        lines.Add(crossReference.Note);
                    lines.Add("");
                }
            }

            if (wordEntries.Any())
            {
                lines.Add("Word Study");
                lines.Add("----------");
                foreach (var word in wordEntries)
                {
                    lines.Add(word.Word);
                    if (!string.IsNullOrWhiteSpace(word.Definition))
                        lines.Add($"Definition: {word.Definition}");
                    if (!string.IsNullOrWhiteSpace(word.Notes))
                        lines.Add(word.Notes);
                    lines.Add("");
                }
            }

            if (topicalEntries.Any())
            {
                lines.Add("Topical Study");
                lines.Add("-------------");
                foreach (var topic in topicalEntries)
                {
                    lines.Add(topic.Topic);
                    if (!string.IsNullOrWhiteSpace(topic.Note))
                        lines.Add(topic.Note);
                    lines.Add("");
                }
            }

            if (thematicEntries.Any())
            {
                lines.Add("Thematic Study");
                lines.Add("--------------");
                foreach (var theme in thematicEntries)
                {
                    lines.Add(theme.Theme);
                    if (!string.IsNullOrWhiteSpace(theme.Note))
                        lines.Add(theme.Note);
                    lines.Add("");
                }
            }

            lines.Add("Discussion Questions");
            lines.Add("--------------------");
            lines.Add("1. What does this passage reveal about God?");
            lines.Add("2. What does this passage reveal about people?");
            lines.Add("3. What command, warning, promise, or truth should we notice?");
            lines.Add("4. How does this passage connect with the rest of Scripture?");
            lines.Add("");
            lines.Add("Application");
            lines.Add("-----------");
            lines.Add("How should this passage shape our faith, obedience, worship, or daily life?");
            lines.Add("");
            lines.Add("Closing Summary");
            lines.Add("---------------");
            lines.Add("Summarize the lesson in a few clear sentences.");

            return string.Join(Environment.NewLine, lines);
        }

        public static void SaveChanges()
        {
            CurriculumStorageService.SaveLessons(lessons);
        }

        public static string GetStoragePath()
        {
            return CurriculumStorageService.GetStoragePath();
        }
    }
}
