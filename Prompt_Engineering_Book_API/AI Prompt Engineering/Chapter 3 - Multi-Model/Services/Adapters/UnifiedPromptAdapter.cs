using Chapter3.Models;

namespace Chapter3.Services.Adapters
{
    using System.Text.Json;

    public class UnifiedPromptAdapter : IPromptAdapter
    {
        private readonly ILogger<UnifiedPromptAdapter> _logger;

        public UnifiedPromptAdapter(ILogger<UnifiedPromptAdapter> logger)
        {
            _logger = logger;
        }

        public object AdaptPrompt(UnifiedAIRequest request)
        {
            _logger.LogDebug("Adapting prompt for model: {Model}", request.Model);

            return request.Model.ToLower() switch
            {
                var model when model.StartsWith("gpt-") => AdaptForOpenAI(request),
                var model when model.StartsWith("claude-") => AdaptForAnthropic(request),
                var model when model.StartsWith("gemini-") => AdaptForGoogle(request),
                var model when model.StartsWith("deepseek-") => AdaptForDeepSeek(request),
                var model when model.StartsWith("llama-") => AdaptForLlama(request),
                _ => AdaptForOpenAI(request) // Default to OpenAI format
            };
        }

        public UnifiedAIResponse AdaptResponse(object providerResponse, string model)
        {
            _logger.LogDebug("Adapting response for model: {Model}", model);

            return model.ToLower() switch
            {
                var m when m.StartsWith("gpt-") => AdaptFromOpenAI(providerResponse),
                var m when m.StartsWith("claude-") => AdaptFromAnthropic(providerResponse),
                var m when m.StartsWith("gemini-") => AdaptFromGoogle(providerResponse),
                var m when m.StartsWith("deepseek-") => AdaptFromDeepSeek(providerResponse),
                var m when m.StartsWith("llama-") => AdaptFromLlama(providerResponse),
                _ => AdaptFromOpenAI(providerResponse) // Default to OpenAI format
            };
        }

        #region Request Adaptations

        private object AdaptForOpenAI(UnifiedAIRequest request)
        {
            return new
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
        }

        private object AdaptForAnthropic(UnifiedAIRequest request)
        {
            // Claude uses a different message format with system/user/assistant roles
            var systemMessage = request.Messages
                .FirstOrDefault(m => m.Role == MessageRole.System)?.Content;

            var nonSystemMessages = request.Messages
                .Where(m => m.Role != MessageRole.System)
                .Select(m => new
                {
                    role = m.Role.ToString().ToLower(),
                    content = m.Content
                });

            var anthropicRequest = new
            {
                model = request.Model,
                messages = nonSystemMessages,
                system = systemMessage,
                temperature = request.Temperature,
                max_tokens = request.MaxTokens
            };

            return anthropicRequest;
        }

        private object AdaptForGoogle(UnifiedAIRequest request)
        {
            // Gemini uses a different structure with "parts" instead of "content"
            var contents = request.Messages.Select(m => new
            {
                role = m.Role == MessageRole.System ? "user" : m.Role.ToString().ToLower(),
                parts = new[] { new { text = m.Content } }
            });

            return new
            {
                contents = contents,
                generationConfig = new
                {
                    temperature = request.Temperature,
                    maxOutputTokens = request.MaxTokens
                }
            };
        }

        private object AdaptForDeepSeek(UnifiedAIRequest request)
        {
            // DeepSeek is similar to OpenAI but might have minor differences
            return new
            {
                model = request.Model,
                messages = request.Messages.Select(m => new
                {
                    role = m.Role.ToString().ToLower(),
                    content = m.Content
                }),
                temperature = request.Temperature,
                max_tokens = request.MaxTokens,
                stream = false
            };
        }

        private object AdaptForLlama(UnifiedAIRequest request)
        {
            // Llama typically uses OpenAI-compatible format
            return new
            {
                model = request.Model,
                messages = request.Messages.Select(m => new
                {
                    role = m.Role.ToString().ToLower(),
                    content = m.Content
                }),
                temperature = request.Temperature,
                max_tokens = request.MaxTokens,
                stream = false
            };
        }

        #endregion

        #region Response Adaptations

        private UnifiedAIResponse AdaptFromOpenAI(object providerResponse)
        {
            var responseJson = JsonSerializer.Serialize(providerResponse);
            var openAiResponse = JsonSerializer.Deserialize<OpenAIResponse>(responseJson);

            return new UnifiedAIResponse
            {
                Id = openAiResponse?.Id ?? Guid.NewGuid().ToString(),
                Model = openAiResponse?.Model ?? "unknown",
                Choices = openAiResponse?.Choices?.Select(c => new AIChoice
                {
                    Index = c.Index,
                    Message = new UnifiedAIMessage
                    {
                        Role = Enum.Parse<MessageRole>(c.Message.Role, true),
                        Content = c.Message.Content
                    },
                    FinishReason = c.FinishReason
                }).ToList() ?? new List<AIChoice>(),
                Usage = new AIUsage
                {
                    PromptTokens = openAiResponse?.Usage?.PromptTokens ?? 0,
                    CompletionTokens = openAiResponse?.Usage?.CompletionTokens ?? 0,
                    TotalTokens = openAiResponse?.Usage?.TotalTokens ?? 0
                }
            };
        }

        private UnifiedAIResponse AdaptFromAnthropic(object providerResponse)
        {
            var responseJson = JsonSerializer.Serialize(providerResponse);
            var anthropicResponse = JsonSerializer.Deserialize<AnthropicResponse>(responseJson);

            return new UnifiedAIResponse
            {
                Id = anthropicResponse?.Id ?? Guid.NewGuid().ToString(),
                Model = anthropicResponse?.Model ?? "unknown",
                Choices = new List<AIChoice>
            {
                new AIChoice
                {
                    Index = 0,
                    Message = new UnifiedAIMessage
                    {
                        Role = MessageRole.Assistant,
                        Content = anthropicResponse?.Content?.FirstOrDefault()?.Text ?? string.Empty
                    },
                    FinishReason = anthropicResponse?.StopReason ?? "stop"
                }
            },
                Usage = new AIUsage
                {
                    PromptTokens = anthropicResponse?.Usage?.InputTokens ?? 0,
                    CompletionTokens = anthropicResponse?.Usage?.OutputTokens ?? 0,
                    TotalTokens = (anthropicResponse?.Usage?.InputTokens ?? 0) + (anthropicResponse?.Usage?.OutputTokens ?? 0)
                }
            };
        }

        private UnifiedAIResponse AdaptFromGoogle(object providerResponse)
        {
            var responseJson = JsonSerializer.Serialize(providerResponse);
            var googleResponse = JsonSerializer.Deserialize<GoogleAIResponse>(responseJson);

            return new UnifiedAIResponse
            {
                Id = googleResponse?.Candidates?.FirstOrDefault()?.Index.ToString() ?? Guid.NewGuid().ToString(),
                Model = "gemini-model", // Google doesn't return model in response
                Choices = googleResponse?.Candidates?.Select(c => new AIChoice
                {
                    Index = c.Index,
                    Message = new UnifiedAIMessage
                    {
                        Role = MessageRole.Assistant,
                        Content = c.Content?.Parts?.FirstOrDefault()?.Text ?? string.Empty
                    },
                    FinishReason = c.FinishReason ?? "stop"
                }).ToList() ?? new List<AIChoice>(),
                Usage = new AIUsage
                {
                    PromptTokens = googleResponse?.UsageMetadata?.PromptTokenCount ?? 0,
                    CompletionTokens = googleResponse?.UsageMetadata?.CandidatesTokenCount ?? 0,
                    TotalTokens = googleResponse?.UsageMetadata?.TotalTokenCount ?? 0
                }
            };
        }

        private UnifiedAIResponse AdaptFromDeepSeek(object providerResponse)
        {
            // DeepSeek responses are similar to OpenAI
            return AdaptFromOpenAI(providerResponse);
        }

        private UnifiedAIResponse AdaptFromLlama(object providerResponse)
        {
            // Llama responses are similar to OpenAI
            return AdaptFromOpenAI(providerResponse);
        }

        #endregion
    }

    // Supporting response classes for different providers
    public class AnthropicResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public List<AnthropicContent> Content { get; set; } = new();
        public string StopReason { get; set; } = string.Empty;
        public AnthropicUsage Usage { get; set; } = new();
    }

    public class AnthropicContent
    {
        public string Type { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }

    public class AnthropicUsage
    {
        public int InputTokens { get; set; }
        public int OutputTokens { get; set; }
    }

    public class GoogleAIResponse
    {
        public List<GoogleCandidate> Candidates { get; set; } = new();
        public GoogleUsageMetadata UsageMetadata { get; set; } = new();
    }

    public class GoogleCandidate
    {
        public int Index { get; set; }
        public GoogleContent Content { get; set; } = new();
        public string FinishReason { get; set; } = string.Empty;
    }

    public class GoogleContent
    {
        public List<GooglePart> Parts { get; set; } = new();
        public string Role { get; set; } = string.Empty;
    }

    public class GooglePart
    {
        public string Text { get; set; } = string.Empty;
    }

    public class GoogleUsageMetadata
    {
        public int PromptTokenCount { get; set; }
        public int CandidatesTokenCount { get; set; }
        public int TotalTokenCount { get; set; }
    }
}
