using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Test.Generation
{
    /// <summary>
    /// Minimal OpenAI client using completions endpoint.
    /// Swap to official SDK if you prefer.
    /// </summary>
    public class OpenAiClient
    {
        private readonly HttpClient _http;
        private readonly string _model;

        public OpenAiClient(string apiKey, string model)
        {
            _model = model;
            _http = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        }

        public async Task<string> GenerateTestForPromptAsync(string prompt)
        {
            var payload = new
            {
                model = _model,
                prompt = prompt,
                max_tokens = 1200,
                temperature = 0.0,
                n = 1
            };

            var json = JsonSerializer.Serialize(payload);
            using var resp = await _http.PostAsync("https://api.openai.com/v1/completions", new StringContent(json, Encoding.UTF8, "application/json"));
            var body = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception($"OpenAI error: {resp.StatusCode} - {body}");
            }

            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
            {
                var text = choices[0].GetProperty("text").GetString() ?? "";
                return text.Trim();
            }

            return "";
        }
    }
}
