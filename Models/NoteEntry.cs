using System;

namespace WEBStudyBible.Models
{
    public class NoteEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Title { get; set; } = string.Empty;

        public string Reference { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public override string ToString()
        {
            string titleText = string.IsNullOrWhiteSpace(Title)
                ? "Untitled Note"
                : Title;

            if (string.IsNullOrWhiteSpace(Reference))
                return titleText;

            return $"{titleText} — {Reference}";
        }
    }
}
