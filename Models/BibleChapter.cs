namespace WEBStudyBible.Models
{
    public class BibleChapter
    {
        public string BookName { get; set; } = string.Empty;
        public int ChapterNumber { get; set; }
        public string Text { get; set; } = string.Empty;

        public string Reference => $"{BookName} {ChapterNumber}";
    }
}
