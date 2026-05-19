using System.Collections.Generic;

namespace WEBStudyBible.Models
{
    public class BibleChapterData
    {
        public int ChapterNumber { get; set; }

        public List<BibleVerse> Verses { get; set; } = new();
    }
}
