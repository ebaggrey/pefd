using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Chapter2APIWorkbench.Models
{
    public class ChatRequest
    {
        [JsonProperty("messages")]
        public List<ChatMessage> Messages { get; set; } = new();

        [JsonProperty("model")]
        public string Model { get; set; } = "gpt-3.5-turbo";

        [JsonProperty("temperature")]
        public double? Temperature { get; set; } = 0.7;

        [JsonProperty("maxTokens")]
        public int? MaxTokens { get; set; }
    }

    public class ChatMessage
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

    public class ChatResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("choices")]
        public List<ChatChoice> Choices { get; set; } = new();

        [JsonProperty("usage")]
        public TokenUsage Usage { get; set; } = new();

        [JsonProperty("created")]
        public long Created { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    public class ChatChoice
    {
        [JsonProperty("index")]
        public int Index { get; set; }

        [JsonProperty("message")]
        public ChatMessage Message { get; set; } = new();

        [JsonProperty("finishReason")]
        public string FinishReason { get; set; } = "stop";
    }

    public class TokenUsage
    {
        [JsonProperty("promptTokens")]
        public int PromptTokens { get; set; }

        [JsonProperty("completionTokens")]
        public int CompletionTokens { get; set; }

        [JsonProperty("totalTokens")]
        public int TotalTokens { get; set; }
    }
}
