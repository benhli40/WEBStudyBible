using System;

namespace WEBStudyBible.Models
{
    public class WordStudyEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Word { get; set; } = string.Empty;

        public string Reference { get; set; } = string.Empty;

        public string Definition { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public override string ToString()
        {
            if (string.IsNullOrWhiteSpace(Reference))
                return Word;

            return $"{Word} — {Reference}";
        }
    }
}
