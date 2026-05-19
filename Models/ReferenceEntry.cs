using System;

namespace WEBStudyBible.Models
{
    public class ReferenceEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string SourceReference { get; set; } = string.Empty;

        public string TargetReference { get; set; } = string.Empty;

        public string Note { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public override string ToString()
        {
            if (string.IsNullOrWhiteSpace(Note))
                return $"{SourceReference} → {TargetReference}";

            return $"{SourceReference} → {TargetReference} — {Note}";
        }
    }
}
