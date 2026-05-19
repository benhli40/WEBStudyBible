using System;

namespace WEBStudyBible.Models
{
    public class ThematicStudyEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Theme { get; set; } = string.Empty;

        public string Reference { get; set; } = string.Empty;

        public string Note { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public override string ToString()
        {
            if (string.IsNullOrWhiteSpace(Reference))
                return Theme;

            return $"{Theme} — {Reference}";
        }
    }
}
