namespace WEBStudyBible.Models
{
    public class ChapterSection
    {
        public string BookName { get; set; } = string.Empty;
        public int ChapterNumber { get; set; }
        public int VerseStart { get; set; }
        public int VerseEnd { get; set; }
        public string Heading { get; set; } = string.Empty;

        public string ReferenceRange => $"{BookName} {ChapterNumber}:{VerseStart}-{VerseEnd}";

        public override string ToString()
        {
            return $"{ReferenceRange} — {Heading}";
        }
    }
}
