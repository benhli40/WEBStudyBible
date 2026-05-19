namespace WEBStudyBible.Models
{
    public class SearchResultEntry
    {
        public string ResultType { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Reference { get; set; } = string.Empty;

        public string Preview { get; set; } = string.Empty;

        public override string ToString()
        {
            if (string.IsNullOrWhiteSpace(Reference))
                return $"[{ResultType}] {Title}";

            return $"[{ResultType}] {Title} — {Reference}";
        }
    }
}
