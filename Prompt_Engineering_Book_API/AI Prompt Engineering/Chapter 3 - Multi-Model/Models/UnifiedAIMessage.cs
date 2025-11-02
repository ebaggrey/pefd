using Newtonsoft.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Chapter3.Models
{
    public class UnifiedAIMessage
    {
        [JsonProperty("role")]
        [System.Text.Json.Serialization.JsonConverter(typeof(JsonStringEnumConverter))]
        public MessageRole Role { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; } = string.Empty;
    }

    public enum MessageRole
    {
        [JsonPropertyName("system")]
        System,

        [JsonPropertyName("user")]
        User,

        [JsonPropertyName("assistant")]
        Assistant
    }

    public class UnifiedAIRequest
    {
        [JsonProperty("model")]
        public string Model { get; set; } = string.Empty;

        [JsonProperty("messages")]
        public List<UnifiedAIMessage> Messages { get; set; } = new();

        [JsonProperty("temperature")]
        public double? Temperature { get; set; }

        [JsonProperty("maxTokens")]
        public int? MaxTokens { get; set; }
    }

    public class UnifiedAIResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("model")]
        public string Model { get; set; } = string.Empty;

        [JsonProperty("choices")]
        public List<AIChoice> Choices { get; set; } = new();

        [JsonProperty("usage")]
        public AIUsage Usage { get; set; } = new();

        [JsonProperty("created")]
        public long Created { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    public class AIChoice
    {
        [JsonProperty("index")]
        public int Index { get; set; }

        [JsonProperty("message")]
        public UnifiedAIMessage Message { get; set; } = new();

        [JsonProperty("finishReason")]
        public string FinishReason { get; set; } = "stop";
    }

    public class AIUsage
    {
        [JsonProperty("promptTokens")]
        public int PromptTokens { get; set; }

        [JsonProperty("completionTokens")]
        public int CompletionTokens { get; set; }

        [JsonProperty("totalTokens")]
        public int TotalTokens { get; set; }
    } 
}

