namespace WEBStudyBible.Models
{
    public class BibleReference
    {
        public string BookName { get; set; } = string.Empty;
        public int ChapterNumber { get; set; }
        public int? VerseStart { get; set; }
        public int? VerseEnd { get; set; }

        public override string ToString()
        {
            if (VerseStart == null)
                return $"{BookName} {ChapterNumber}";

            if (VerseEnd == null || VerseEnd == VerseStart)
                return $"{BookName} {ChapterNumber}:{VerseStart}";

            return $"{BookName} {ChapterNumber}:{VerseStart}-{VerseEnd}";
        }
    }
}
