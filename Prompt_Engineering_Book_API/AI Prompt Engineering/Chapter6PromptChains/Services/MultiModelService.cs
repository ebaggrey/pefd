using Chapter6PromptChains.Models;
using System.Text;
using System.Text.Json;

namespace Chapter6PromptChains.Services
{
    // Services/IMultiModelService.cs
    public interface IMultiModelService
    {
        Task<string> SendRequestAsync(AiRequest request);
    }

    // Services/MultiModelService.cs
    public class MultiModelService : IMultiModelService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<MultiModelService> _logger;

        public MultiModelService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<MultiModelService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<string> SendRequestAsync(AiRequest request)
        {
            try
            {
                // Configure based on your AI provider (OpenAI, Azure OpenAI, etc.)
                var apiKey = _configuration["AiService:ApiKey"];
                var baseUrl = _configuration["AiService:BaseUrl"];

                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

                var jsonContent = JsonSerializer.Serialize(request);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{baseUrl}/chat/completions", content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();

                // Parse the response - this would depend on your AI provider's response format
                var aiResponse = JsonSerializer.Deserialize<AiResponse>(responseContent);

                return aiResponse?.Choices?.FirstOrDefault()?.Message?.Content ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling AI service");
                throw;
            }
        }
    }

    // Supporting model for AI response
    public class AiResponse
    {
        public List<Choice> Choices { get; set; } = new List<Choice>();
    }

    public class Choice
    {
        public Message Message { get; set; } = new Message();
    }
}
