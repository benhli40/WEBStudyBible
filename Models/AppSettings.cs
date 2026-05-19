namespace WEBStudyBible.Models
{
    public class AppSettings
    {
        // Reader
        public string ReaderFontFamily { get; set; } = "Georgia";
        public float ReaderFontSize { get; set; } = 13F;
        public bool ShowVerseNumbersInline { get; set; } = true;
        public bool ShowBibleDebugInfo { get; set; } = false;

        // Bible / USFM
        public string DefaultUsfmFolder { get; set; } = string.Empty;
        public bool AutoLoadBibleOnStartup { get; set; } = true;

        // Export
        public string DefaultExportFolder { get; set; } = string.Empty;
        public string DefaultExportType { get; set; } = "Everything";

        // Smart Assistant Prep
        public bool EnableSmartAssistant { get; set; } = false;
        public bool UseOllamaAi { get; set; } = true;
        public string OllamaBaseUrl { get; set; } = "http://localhost:11434";
        public string OllamaModel { get; set; } = "qwen2.5:3b-instruct";
        public string AssistantName { get; set; } = "Lumina";
        public string AssistantTone { get; set; } = "Clear, grounded, and pastoral";
        public bool IncludeNotesInAssistantContext { get; set; } = true;
        public bool IncludeReferencesInAssistantContext { get; set; } = true;
        public bool IncludeWordStudiesInAssistantContext { get; set; } = true;
        public bool IncludeTopicalStudiesInAssistantContext { get; set; } = true;
        public bool IncludeThematicStudiesInAssistantContext { get; set; } = true;
        public bool IncludeCurriculumInAssistantContext { get; set; } = true;

        // Safety / Study Boundaries
        public bool RequireScriptureGrounding { get; set; } = true;
        public bool ShowAssistantDisclaimer { get; set; } = true;
    }
}
