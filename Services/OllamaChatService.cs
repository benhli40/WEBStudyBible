using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace WEBStudyBible.Services
{
    public static class OllamaChatService
    {
        private static readonly HttpClient httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(3)
        };

        public static async Task<string> SendChatAsync(
            string baseUrl,
            string model,
            string systemPrompt,
            string userPrompt,
            string contextText)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
                baseUrl = "http://localhost:11434";

            baseUrl = baseUrl.TrimEnd('/');

            string endpoint = $"{baseUrl}/api/chat";

            var requestBody = new
            {
                model = model,
                stream = false,
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = systemPrompt
                    },
                    new
                    {
                        role = "user",
                        content =
                            "Use the following Bible study context as your grounding material.\n\n" +
                            "=== STUDY CONTEXT ===\n" +
                            contextText +
                            "\n\n=== USER REQUEST ===\n" +
                            userPrompt
                    }
                }
            };

            string json = JsonSerializer.Serialize(requestBody);

            using StringContent content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            using HttpResponseMessage response = await httpClient.PostAsync(endpoint, content);

            string responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return
                    "Ollama returned an error.\n\n" +
                    $"Status: {(int)response.StatusCode} {response.ReasonPhrase}\n\n" +
                    responseJson;
            }

            OllamaChatResponse? chatResponse =
                JsonSerializer.Deserialize<OllamaChatResponse>(
                    responseJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

            return chatResponse?.Message?.Content?.Trim()
                ?? "Ollama responded, but no assistant message content was returned.";
        }

        private class OllamaChatResponse
        {
            public OllamaMessage? Message { get; set; }
        }

        private class OllamaMessage
        {
            public string Role { get; set; } = string.Empty;

            public string Content { get; set; } = string.Empty;
        }
    }
}
