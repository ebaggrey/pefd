using Chapter2APIWorkbench.Models;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Chapter2APIWorkbench.Services
{
    public interface IOpenAIService
    {
        Task<ChatResponse> SendChatAsync(ChatRequest request);
    }

    public class OpenAIService : IOpenAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OpenAIService> _logger;

        public OpenAIService(HttpClient httpClient, IConfiguration configuration, ILogger<OpenAIService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;

            // Configure HttpClient for OpenAI
            var apiKey = _configuration["OpenAI:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new InvalidOperationException("OpenAI API key is not configured");
            }

            _httpClient.BaseAddress = new Uri("https://api.openai.com/v1/");
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "AIChatService/1.0");
        }

        public async Task<ChatResponse> SendChatAsync(ChatRequest request)
        {
            try
            {
                _logger.LogDebug("Sending request to OpenAI API");

                // Prepare OpenAI-compatible request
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

                var jsonContent = JsonSerializer.Serialize(openAiRequest, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                });

                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("chat/completions", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("OpenAI API returned error: {StatusCode} - {Error}", response.StatusCode, errorContent);
                    throw new HttpRequestException($"OpenAI API request failed with status code {response.StatusCode}");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var openAiResponse = JsonSerializer.Deserialize<OpenAIResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                if (openAiResponse == null)
                {
                    throw new InvalidOperationException("Failed to deserialize OpenAI response");
                }

                // Map to our response format
                return MapToChatResponse(openAiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling OpenAI API");
                throw;
            }
        }

        private ChatResponse MapToChatResponse(OpenAIResponse openAiResponse)
        {
            return new ChatResponse
            {
                Id = openAiResponse.Id,
                Created = openAiResponse.Created,
                Choices = openAiResponse.Choices?.Select(c => new ChatChoice
                {
                    Index = c.Index,
                    Message = new ChatMessage
                    {
                        Role = Enum.Parse<MessageRole>(c.Message.Role, true),
                        Content = c.Message.Content
                    },
                    FinishReason = c.FinishReason
                }).ToList() ?? new List<ChatChoice>(),
                Usage = new TokenUsage
                {
                    PromptTokens = openAiResponse.Usage?.PromptTokens ?? 0,
                    CompletionTokens = openAiResponse.Usage?.CompletionTokens ?? 0,
                    TotalTokens = openAiResponse.Usage?.TotalTokens ?? 0
                }
            };
        }
    }

    // OpenAI API response models
    public class OpenAIResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Object { get; set; } = string.Empty;
        public long Created { get; set; }
        public string Model { get; set; } = string.Empty;
        public List<OpenAIChoice> Choices { get; set; } = new();
        public OpenAIUsage Usage { get; set; } = new();
    }

    public class OpenAIChoice
    {
        public int Index { get; set; }
        public OpenAIMessage Message { get; set; } = new();
        public string FinishReason { get; set; } = string.Empty;
    }

    public class OpenAIMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    public class OpenAIUsage
    {
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public int TotalTokens { get; set; }
    }
}
