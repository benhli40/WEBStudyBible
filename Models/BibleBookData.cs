using System.Collections.Generic;

namespace WEBStudyBible.Models
{
    public class BibleBookData
    {
        public string BookCode { get; set; } = string.Empty;

        public string BookName { get; set; } = string.Empty;

        public List<BibleChapterData> Chapters { get; set; } = new();
    }
}
