using System;
using System.Collections.Generic;
using System.Linq;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class SearchService
    {
        public static List<SearchResultEntry> SearchAll(string query)
        {
            List<SearchResultEntry> results = new List<SearchResultEntry>();

            if (string.IsNullOrWhiteSpace(query))
                return results;

            query = query.Trim();

            results.AddRange(SearchNotes(query));
            results.AddRange(SearchReferences(query));
            results.AddRange(SearchChapterSections(query));
            results.AddRange(SearchWordStudies(query));
            results.AddRange(SearchTopicalStudies(query));
            results.AddRange(SearchThematicStudies(query));
            results.AddRange(SearchCurriculumLessons(query));

            return results;
        }

        private static List<SearchResultEntry> SearchNotes(string query)
        {
            return NoteService.GetAllNotes()
                .Where(n =>
                    Contains(n.Title, query) ||
                    Contains(n.Reference, query) ||
                    Contains(n.Body, query))
                .Select(n => new SearchResultEntry
                {
                    ResultType = "Note",
                    Title = n.Title,
                    Reference = n.Reference,
                    Preview = MakePreview(n.Body)
                })
                .ToList();
        }

        private static List<SearchResultEntry> SearchReferences(string query)
        {
            return ReferenceService.GetAllReferences()
                .Where(r =>
                    Contains(r.SourceReference, query) ||
                    Contains(r.TargetReference, query) ||
                    Contains(r.Note, query))
                .Select(r => new SearchResultEntry
                {
                    ResultType = "Reference",
                    Title = $"{r.SourceReference} → {r.TargetReference}",
                    Reference = r.SourceReference,
                    Preview = MakePreview(r.Note)
                })
                .ToList();
        }

        private static List<SearchResultEntry> SearchChapterSections(string query)
        {
            return ChapterSectionService.GetAllSections()
                .Where(s =>
                    Contains(s.BookName, query) ||
                    Contains(s.ReferenceRange, query) ||
                    Contains(s.Heading, query))
                .Select(s => new SearchResultEntry
                {
                    ResultType = "Chapter Section",
                    Title = s.Heading,
                    Reference = s.ReferenceRange,
                    Preview = s.ReferenceRange
                })
                .ToList();
        }

        private static List<SearchResultEntry> SearchWordStudies(string query)
        {
            return WordStudyService.GetAllEntries()
                .Where(w =>
                    Contains(w.Word, query) ||
                    Contains(w.Reference, query) ||
                    Contains(w.Definition, query) ||
                    Contains(w.Notes, query))
                .Select(w => new SearchResultEntry
                {
                    ResultType = "Word Study",
                    Title = w.Word,
                    Reference = w.Reference,
                    Preview = MakePreview($"{w.Definition} {w.Notes}")
                })
                .ToList();
        }

        private static List<SearchResultEntry> SearchTopicalStudies(string query)
        {
            return TopicalStudyService.GetAllEntries()
                .Where(t =>
                    Contains(t.Topic, query) ||
                    Contains(t.Reference, query) ||
                    Contains(t.Note, query))
                .Select(t => new SearchResultEntry
                {
                    ResultType = "Topical Study",
                    Title = t.Topic,
                    Reference = t.Reference,
                    Preview = MakePreview(t.Note)
                })
                .ToList();
        }

        private static List<SearchResultEntry> SearchThematicStudies(string query)
        {
            return ThematicStudyService.GetAllEntries()
                .Where(t =>
                    Contains(t.Theme, query) ||
                    Contains(t.Reference, query) ||
                    Contains(t.Note, query))
                .Select(t => new SearchResultEntry
                {
                    ResultType = "Thematic Study",
                    Title = t.Theme,
                    Reference = t.Reference,
                    Preview = MakePreview(t.Note)
                })
                .ToList();
        }

        private static List<SearchResultEntry> SearchCurriculumLessons(string query)
        {
            return CurriculumService.GetAllLessons()
                .Where(l =>
                    Contains(l.Title, query) ||
                    Contains(l.MainReference, query) ||
                    Contains(l.Audience, query) ||
                    Contains(l.LessonBody, query))
                .Select(l => new SearchResultEntry
                {
                    ResultType = "Curriculum Lesson",
                    Title = l.Title,
                    Reference = l.MainReference,
                    Preview = MakePreview(l.LessonBody)
                })
                .ToList();
        }

        private static bool Contains(string value, string query)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return value.Contains(query, StringComparison.OrdinalIgnoreCase);
        }

        private static string MakePreview(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            value = value.Replace("\r", " ").Replace("\n", " ").Trim();

            if (value.Length <= 160)
                return value;

            return value.Substring(0, 160) + "...";
        }
    }
}
