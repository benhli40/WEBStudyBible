using System;

namespace WEBStudyBible.Models
{
    public class CurriculumLesson
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Title { get; set; } = string.Empty;

        public string MainReference { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public string BigIdea { get; set; } = string.Empty;

        public string Objectives { get; set; } = string.Empty;

        public string OpeningQuestion { get; set; } = string.Empty;

        public string LessonBody { get; set; } = string.Empty;

        public string DiscussionQuestions { get; set; } = string.Empty;

        public string Application { get; set; } = string.Empty;

        public string ClosingSummary { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public override string ToString()
        {
            if (string.IsNullOrWhiteSpace(MainReference))
                return string.IsNullOrWhiteSpace(Title) ? "Untitled Lesson" : Title;

            return $"{Title} — {MainReference}";
        }
    }
}
