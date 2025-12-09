using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TestGenerator.Services
{
    public class OpenAIService : ILLMService
    {
        private readonly HttpClient _http = new();
        private readonly string _apiKey;
        private readonly string _apiBase;

        public OpenAIService(string apiKey = null, string apiBase = null)
        {
            _apiKey = apiKey ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY");

            // FIXED BASE URL
            _apiBase = apiBase ?? "https://api.openai.com/v1";

            if (string.IsNullOrEmpty(_apiKey))
                throw new InvalidOperationException("OPENAI_API_KEY environment variable is not set.");

            _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        public async Task<string> GenerateAsync(string prompt, int maxTokens = 2000)
        {
            var payload = new
            {
                model = "gpt-4o-mini",
                messages = new[] {
                    new { role = "system", content = "You are a C# testing expert that outputs compilable xUnit test files only." },
                    new { role = "user", content = prompt }
                },
                max_tokens = maxTokens,
                temperature = 0.2
            };

            var json = JsonConvert.SerializeObject(payload);

            // FIXED ENDPOINT
            var resp = await _http.PostAsync($"{_apiBase}/chat/completions",
                new StringContent(json, Encoding.UTF8, "application/json"));

            var responseText = await resp.Content.ReadAsStringAsync();
            resp.EnsureSuccessStatusCode();

            var parsed = JObject.Parse(responseText);
            return parsed["choices"]?[0]?["message"]?["content"]?.ToString() ?? string.Empty;
        }
    }
}
