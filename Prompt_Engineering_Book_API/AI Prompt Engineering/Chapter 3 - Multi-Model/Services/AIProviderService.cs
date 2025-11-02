using Chapter3.Models;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Chapter3.Services
{

    public interface IAIProviderService
    {
        Task<UnifiedAIResponse> SendChatCompletionAsync(UnifiedAIRequest request);
        bool SupportsModel(string model);
    }

    public interface IPromptAdapter
    {
        object AdaptPrompt(UnifiedAIRequest request);
        UnifiedAIResponse AdaptResponse(object providerResponse, string model);
    }


    public class OpenAIService : IAIProviderService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OpenAIService> _logger;

        public OpenAIService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<OpenAIService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;

            // Configure HttpClient for OpenAI
            _httpClient.BaseAddress = new Uri("https://api.openai.com/v1/");
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer",
                    _configuration["OpenAI:ApiKey"]);
        }

        public async Task<UnifiedAIResponse> SendChatCompletionAsync(UnifiedAIRequest request)
        {
            try
            {
                // Adapt the unified request to OpenAI format
                var openAiRequest = new
                {
                    model = request.Model,
                    messages = request.Messages.Select(m => new
                    {
                        role = m.Role.ToString().ToLower(),
                        content = m.Content
                    }),
                    temperature = request.Temperature,
                    max_tokens = request.MaxTokens
                };

                var jsonContent = JsonSerializer.Serialize(openAiRequest);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("chat/completions", content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var openAiResponse = JsonSerializer.Deserialize<OpenAIResponse>(responseContent);

                // Adapt OpenAI response to unified format
                return AdaptOpenAIResponse(openAiResponse, request.Model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling OpenAI API for model: {Model}", request.Model);
                throw;
            }
        }

        public bool SupportsModel(string model)
        {
            return model?.StartsWith("gpt-") == true;
        }

        private UnifiedAIResponse AdaptOpenAIResponse(OpenAIResponse openAiResponse, string model)
        {
            return new UnifiedAIResponse
            {
                Id = openAiResponse.Id,
                Model = model,
                Choices = openAiResponse.Choices.Select(c => new AIChoice
                {
                    Index = c.Index,
                    Message = new UnifiedAIMessage
                    {
                        Role = Enum.Parse<MessageRole>(c.Message.Role, true),
                        Content = c.Message.Content
                    },
                    FinishReason = c.FinishReason
                }).ToList(),
                Usage = new AIUsage
                {
                    PromptTokens = openAiResponse.Usage.PromptTokens,
                    CompletionTokens = openAiResponse.Usage.CompletionTokens,
                    TotalTokens = openAiResponse.Usage.TotalTokens
                }
            };
        }
    }

    // OpenAI-specific response classes
    public class OpenAIResponse
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("object")]
        public string Object { get; set; } = string.Empty;

        [JsonPropertyName("created")]
        public long Created { get; set; }

        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("choices")]
        public List<OpenAIChoice> Choices { get; set; } = new();

        [JsonPropertyName("usage")]
        public OpenAIUsage Usage { get; set; } = new();
    }

    public class OpenAIChoice
    {
        [JsonPropertyName("index")]
        public int Index { get; set; }

        [JsonPropertyName("message")]
        public OpenAIMessage Message { get; set; } = new();

        [JsonPropertyName("finish_reason")]
        public string FinishReason { get; set; } = string.Empty;
    }

    public class OpenAIMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;
    }

    public class OpenAIUsage
    {
        [JsonPropertyName("prompt_tokens")]
        public int PromptTokens { get; set; }

        [JsonPropertyName("completion_tokens")]
        public int CompletionTokens { get; set; }

        [JsonPropertyName("total_tokens")]
        public int TotalTokens { get; set; }
    }
}
