using System.Collections.Generic;

namespace WEBStudyBible.Models
{
    public class AssistantContext
    {
        public string Reference { get; set; } = string.Empty;

        public string ScriptureText { get; set; } = string.Empty;

        public List<string> Notes { get; set; } = new();

        public List<string> References { get; set; } = new();

        public List<string> WordStudies { get; set; } = new();

        public List<string> TopicalStudies { get; set; } = new();

        public List<string> ThematicStudies { get; set; } = new();

        public List<string> CurriculumLessons { get; set; } = new();

        public string BuildSummary()
        {
            List<string> lines = new List<string>();

            lines.Add($"Reference: {Reference}");
            lines.Add("");

            if (!string.IsNullOrWhiteSpace(ScriptureText))
            {
                lines.Add("Scripture");
                lines.Add("---------");
                lines.Add(ScriptureText);
                lines.Add("");
            }

            AddSection(lines, "Notes", Notes);
            AddSection(lines, "References", References);
            AddSection(lines, "Word Studies", WordStudies);
            AddSection(lines, "Topical Studies", TopicalStudies);
            AddSection(lines, "Thematic Studies", ThematicStudies);
            AddSection(lines, "Curriculum Lessons", CurriculumLessons);

            return string.Join(System.Environment.NewLine, lines);
        }

        private static void AddSection(List<string> lines, string title, List<string> values)
        {
            if (values.Count == 0)
                return;

            lines.Add(title);
            lines.Add(new string('-', title.Length));

            foreach (string value in values)
            {
                lines.Add(value);
                lines.Add("");
            }
        }
    }
}
