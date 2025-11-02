using Chapter5ABnTesting.Models;

namespace Chapter5ABnTesting.Services
{
    // Services/IMultiModelService.cs
    public interface IMultiModelService
    {
        Task<string> SendRequestAsync(AiRequest request);
    }

    // Services/OpenAIService.cs
    public class OpenAIService : IMultiModelService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OpenAIService> _logger;

        public OpenAIService(HttpClient httpClient, IConfiguration configuration, ILogger<OpenAIService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;

            // Set up OpenAI API base URL and authentication
            var apiKey = _configuration["OpenAI:ApiKey"];
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
            _httpClient.BaseAddress = new Uri("https://api.openai.com/v1/");
        }

        public async Task<string> SendRequestAsync(AiRequest request)
        {
            try
            {
                var openAiRequest = new
                {
                    model = request.Model,
                    messages = request.Messages,
                    max_tokens = request.MaxTokens
                };

                var response = await _httpClient.PostAsJsonAsync("chat/completions", openAiRequest);
                response.EnsureSuccessStatusCode();

                var responseData = await response.Content.ReadFromJsonAsync<OpenAiResponse>();
                return responseData?.Choices?.FirstOrDefault()?.Message?.Content ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling OpenAI API for model {Model}", request.Model);
                throw;
            }
        }

        private class OpenAiResponse
        {
            public Choice[]? Choices { get; set; }
        }

        private class Choice
        {
            public ChatMessage? Message { get; set; }
        }
    }
}
