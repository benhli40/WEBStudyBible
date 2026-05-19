using System;
using System.Linq;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using WEBStudyBible.Models;

namespace WEBStudyBible.Services
{
    public static class SmartAssistantService
    {
        public static string GetResponse(string userPrompt, string reference)
        {
            var settings = SettingsService.GetSettings();

            if (!settings.EnableSmartAssistant)
            {
                return
                    "Smart Assistant is currently disabled.\n\n" +
                    "Go to Settings > Smart Assistant and enable Smart Assistant features.";
            }

            if (string.IsNullOrWhiteSpace(reference))
            {
                return
                    "Enter a Bible reference first, such as Genesis 1 or John 3.\n\n" +
                    "The assistant works best when it has a specific passage to study.";
            }

            AssistantContext context = AssistantContextService.BuildContext(reference);

            if (string.IsNullOrWhiteSpace(userPrompt))
            {
                return BuildContextOverview(context);
            }

            string prompt = userPrompt.Trim().ToLower();

            if (prompt.Contains("summarize") || prompt.Contains("summary"))
                return BuildSummaryResponse(context);

            if (prompt.Contains("question") || prompt.Contains("discussion"))
                return BuildDiscussionQuestions(context);

            if (prompt.Contains("lesson") || prompt.Contains("outline"))
                return BuildLessonOutline(context);

            if (prompt.Contains("theme") || prompt.Contains("themes"))
                return BuildThemesResponse(context);

            if (prompt.Contains("word") || prompt.Contains("words"))
                return BuildWordStudyResponse(context);

            if (prompt.Contains("reference") || prompt.Contains("cross"))
                return BuildReferencesResponse(context);

            if (prompt.Contains("context") || prompt.Contains("show context"))
                return context.BuildSummary();

            return BuildGeneralResponse(context, userPrompt);
        }

        private static string BuildContextOverview(AssistantContext context)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Smart Assistant Context");
            sb.AppendLine("=======================");
            sb.AppendLine();
            sb.AppendLine($"Reference: {context.Reference}");
            sb.AppendLine();

            sb.AppendLine($"Notes: {context.Notes.Count}");
            sb.AppendLine($"References: {context.References.Count}");
            sb.AppendLine($"Word Studies: {context.WordStudies.Count}");
            sb.AppendLine($"Topical Studies: {context.TopicalStudies.Count}");
            sb.AppendLine($"Thematic Studies: {context.ThematicStudies.Count}");
            sb.AppendLine($"Curriculum Lessons: {context.CurriculumLessons.Count}");
            sb.AppendLine();

            sb.AppendLine("Try asking:");
            sb.AppendLine("- Summarize this chapter");
            sb.AppendLine("- Create discussion questions");
            sb.AppendLine("- Build a lesson outline");
            sb.AppendLine("- What themes are here?");
            sb.AppendLine("- What word studies are connected?");
            sb.AppendLine("- Show context");

            return sb.ToString();
        }

        private static string BuildSummaryResponse(AssistantContext context)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Summary for {context.Reference}");
            sb.AppendLine("====================");
            sb.AppendLine();

            sb.AppendLine("This passage should be summarized from the Scripture text and your saved study data.");
            sb.AppendLine();

            if (!string.IsNullOrWhiteSpace(context.ScriptureText))
            {
                sb.AppendLine("Available Scripture Context:");
                sb.AppendLine(Shorten(context.ScriptureText, 900));
                sb.AppendLine();
            }

            AppendStudyDataCounts(sb, context);

            return sb.ToString();
        }

        private static string BuildDiscussionQuestions(AssistantContext context)
        {
            return
                $"Discussion Questions for {context.Reference}\n" +
                "==============================\n\n" +
                "1. What does this passage reveal about God?\n" +
                "2. What does this passage reveal about humanity?\n" +
                "3. What repeated words, ideas, or actions stand out?\n" +
                "4. How does this passage connect with the rest of Scripture?\n" +
                "5. What response does this passage call for?\n" +
                "6. How would this passage shape faith, obedience, worship, or daily life?\n";
        }

        private static string BuildLessonOutline(AssistantContext context)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Lesson Outline: {context.Reference}");
            sb.AppendLine("==============================");
            sb.AppendLine();

            sb.AppendLine("Big Idea");
            sb.AppendLine("--------");
            sb.AppendLine("Write the central truth of this passage in one clear sentence.");
            sb.AppendLine();

            sb.AppendLine("Opening Question");
            sb.AppendLine("----------------");
            sb.AppendLine("What stands out to you when you first read this passage?");
            sb.AppendLine();

            sb.AppendLine("Teaching Movement");
            sb.AppendLine("-----------------");
            sb.AppendLine("1. Observe what the passage says.");
            sb.AppendLine("2. Explain what the passage means in context.");
            sb.AppendLine("3. Connect the passage to broader biblical truth.");
            sb.AppendLine("4. Apply the passage faithfully.");
            sb.AppendLine();

            sb.AppendLine("Application");
            sb.AppendLine("-----------");
            sb.AppendLine("How should this passage shape belief, obedience, worship, or daily life?");
            sb.AppendLine();

            AppendStudyDataCounts(sb, context);

            return sb.ToString();
        }

        private static string BuildThemesResponse(AssistantContext context)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Themes for {context.Reference}");
            sb.AppendLine("====================");
            sb.AppendLine();

            if (context.ThematicStudies.Any())
            {
                foreach (string theme in context.ThematicStudies)
                {
                    sb.AppendLine(theme);
                    sb.AppendLine();
                }
            }
            else
            {
                sb.AppendLine("No saved thematic study entries are attached to this reference yet.");
                sb.AppendLine("You can add themes from the Thematic Study page or from the Bible reader.");
            }

            return sb.ToString();
        }

        private static string BuildWordStudyResponse(AssistantContext context)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Word Studies for {context.Reference}");
            sb.AppendLine("==========================");
            sb.AppendLine();

            if (context.WordStudies.Any())
            {
                foreach (string word in context.WordStudies)
                {
                    sb.AppendLine(word);
                    sb.AppendLine();
                }
            }
            else
            {
                sb.AppendLine("No saved word studies are attached to this reference yet.");
            }

            return sb.ToString();
        }

        private static string BuildReferencesResponse(AssistantContext context)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Cross References for {context.Reference}");
            sb.AppendLine("==============================");
            sb.AppendLine();

            if (context.References.Any())
            {
                foreach (string reference in context.References)
                {
                    sb.AppendLine(reference);
                    sb.AppendLine();
                }
            }
            else
            {
                sb.AppendLine("No saved cross references are attached to this reference yet.");
            }

            return sb.ToString();
        }

        private static string BuildGeneralResponse(AssistantContext context, string userPrompt)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Assistant Response for {context.Reference}");
            sb.AppendLine("==============================");
            sb.AppendLine();

            sb.AppendLine("This first assistant version is using local study-data logic.");
            sb.AppendLine("It has not been connected to an external or local AI model yet.");
            sb.AppendLine();

            sb.AppendLine("Your question:");
            sb.AppendLine(userPrompt);
            sb.AppendLine();

            sb.AppendLine("Available context summary:");
            AppendStudyDataCounts(sb, context);

            sb.AppendLine();
            sb.AppendLine("For now, try prompts like:");
            sb.AppendLine("- summarize this chapter");
            sb.AppendLine("- create discussion questions");
            sb.AppendLine("- build a lesson outline");
            sb.AppendLine("- what themes are here?");
            sb.AppendLine("- what word studies are connected?");
            sb.AppendLine("- show context");

            return sb.ToString();
        }

        private static void AppendStudyDataCounts(StringBuilder sb, AssistantContext context)
        {
            sb.AppendLine("Study Data Attached");
            sb.AppendLine("-------------------");
            sb.AppendLine($"Notes: {context.Notes.Count}");
            sb.AppendLine($"References: {context.References.Count}");
            sb.AppendLine($"Word Studies: {context.WordStudies.Count}");
            sb.AppendLine($"Topical Studies: {context.TopicalStudies.Count}");
            sb.AppendLine($"Thematic Studies: {context.ThematicStudies.Count}");
            sb.AppendLine($"Curriculum Lessons: {context.CurriculumLessons.Count}");
        }

        private static string Shorten(string text, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            text = text.Trim();

            if (text.Length <= maxLength)
                return text;

            return text.Substring(0, maxLength) + "...";
        }

        public static async Task<string> GetResponseAsync(string userPrompt, string reference)
        {
            var settings = SettingsService.GetSettings();

            if (!settings.EnableSmartAssistant)
            {
                return
                    "Smart Assistant is currently disabled.\n\n" +
                    "Go to Settings > Smart Assistant and enable Smart Assistant features.";
            }

            if (string.IsNullOrWhiteSpace(reference))
            {
                return
                    "Enter a Bible reference first, such as Genesis 1 or John 3.\n\n" +
                    "The assistant works best when it has a specific passage to study.";
            }

            AssistantContext context = AssistantContextService.BuildContext(reference);

            if (!settings.UseOllamaAi)
            {
                return GetResponse(userPrompt, reference);
            }

            string finalPrompt = string.IsNullOrWhiteSpace(userPrompt)
                ? "Give me a concise study overview of this passage based on the available context."
                : userPrompt.Trim();

            string systemPrompt =
                $"You are {settings.AssistantName}, a Smart Bible Study Assistant inside the WEB Study Bible app.\n\n" +
                $"Tone: {settings.AssistantTone}\n\n" +
                "You help with Scripture study, teaching preparation, observation, interpretation, application, word study, themes, and discussion questions.\n\n" +
                "Important boundaries:\n" +
                "- Stay grounded in the Scripture passage and provided study context.\n" +
                "- Do not invent Bible verses or claim the Bible says something not supported by the passage.\n" +
                "- If context is limited, say so clearly.\n" +
                "- Be useful, clear, and structured.\n" +
                "- Do not replace prayer, pastoral care, church teaching, or careful personal study.\n";

            if (settings.RequireScriptureGrounding)
            {
                systemPrompt += "\nThe user requires Scripture-grounded answers. Keep claims tied to the passage or saved study context.\n";
            }

            try
            {
                return await OllamaChatService.SendChatAsync(
                    settings.OllamaBaseUrl,
                    settings.OllamaModel,
                    systemPrompt,
                    finalPrompt,
                    context.BuildSummary()
                );
            }
            catch (HttpRequestException ex)
            {
                return
                    "Could not connect to Ollama.\n\n" +
                    "Make sure Ollama is running on your computer and that the model name in Settings is installed.\n\n" +
                    $"Details: {ex.Message}";
            }
            catch (TaskCanceledException)
            {
                return
                    "Ollama took too long to respond.\n\n" +
                    "Try a smaller model, a shorter passage, or ask a more focused question.";
            }
            catch (Exception ex)
            {
                return
                    "An unexpected assistant error occurred.\n\n" +
                    ex.Message;
            }
        }
    }
}
