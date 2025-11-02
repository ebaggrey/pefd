using Chapter8SpecificDomains.Models;
using System.Text;
using System.Text.Json;

namespace Chapter8SpecificDomains.Services
{
    // Services/IMultiModelService.cs
    public interface IMultiModelService
    {
        Task<AiResponse> SendRequestAsync(AiRequest request);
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

            // Configure HttpClient for AI service (e.g., OpenAI, Azure OpenAI)
            var apiKey = _configuration["AiService:ApiKey"];
            var baseUrl = _configuration["AiService:BaseUrl"];

            _httpClient.BaseAddress = new Uri(baseUrl ?? "https://api.openai.com/v1/");
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
        }

        public async Task<AiResponse> SendRequestAsync(AiRequest request)
        {
            try
            {
                var jsonContent = JsonSerializer.Serialize(request, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("chat/completions", content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var aiResponse = JsonSerializer.Deserialize<AiResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                return aiResponse ?? throw new InvalidOperationException("Failed to deserialize AI response");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling AI service");
                throw;
            }
        }
    }

    // Services/ITestGenService.cs
    public interface ITestGenService
    {
        Task<UnitTestResponse> GenerateUnitTestAsync(string className, string methodName, string codeSnippet);
    }

    
        
    
}
