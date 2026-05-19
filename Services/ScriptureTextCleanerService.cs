using System.Text.RegularExpressions;

namespace WEBStudyBible.Services
{
    public static class ScriptureTextCleanerService
    {
        public static string Clean(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Remove full USFM footnotes if still present.
            text = Regex.Replace(
                text,
                @"\\f\s.*?\\f\*",
                "",
                RegexOptions.Singleline
            );

            // Remove USFM cross references if still present.
            text = Regex.Replace(
                text,
                @"\\x\s.*?\\x\*",
                "",
                RegexOptions.Singleline
            );

            // Remove footnote text that has already been partially stripped,
            // like: + 1:1 The Hebrew word rendered...
            // Stops before the next word with a Strong's attribute.
            text = Regex.Replace(
                text,
                @"\s*\+\s*\d+:\d+\s+.*?(?=\s+\S+\|strong=|$)",
                " ",
                RegexOptions.Singleline
            );

            // Remove plus-word markers like \+wh ... \+wh*
            text = Regex.Replace(
                text,
                @"\\\+wh\s*",
                ""
            );

            text = Regex.Replace(
                text,
                @"\\\+wh\*",
                ""
            );

            // Convert full USFM word markup:
            // \w beginning|strong="H7225"\w* -> beginning
            text = Regex.Replace(
                text,
                @"\\w\s+([^|\\]+)(?:\|[^\\]*)?\\w\*",
                "$1"
            );

            // Remove Strong's attributes when the \w marker is already gone:
            // beginning|strong="H7225" -> beginning
            text = Regex.Replace(
                text,
                @"\|strong=""[^""]*""",
                ""
            );

            // Remove any other leftover USFM attributes:
            // word|lemma="..." -> word
            text = Regex.Replace(
                text,
                @"\|[a-zA-Z0-9_-]+=""[^""]*""",
                ""
            );

            // Remove remaining simple USFM markers.
            text = Regex.Replace(
                text,
                @"\\\+?[a-zA-Z0-9]+\*?",
                ""
            );

            // Clean spacing before punctuation.
            text = Regex.Replace(text, @"\s+([,.;:?!])", "$1");

            // Clean spaces after opening quotes.
            text = Regex.Replace(text, "([“\"])[ ]+", "$1");

            // Clean spaces before closing quotes.
            text = Regex.Replace(text, @"\s+([”""])", "$1");

            // Collapse whitespace.
            text = Regex.Replace(text, @"\s+", " ");

            return text.Trim();
        }
    }
}
