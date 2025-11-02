// Models/ChatRequest.cs
namespace SecureChatApi.Models
{
    public class ChatRequest
    {
        public string UserInput { get; set; }
    }
}

// Models/ChatResponse.cs
namespace SecureChatApi.Models
{
    public class ChatResponse
    {
        public string Message { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }
}

// Models/ChatMessage.cs
namespace SecureChatApi.Models
{
    public class ChatMessage
    {
        public string Role { get; set; } // "system", "user", "assistant"
        public string Content { get; set; }
    }
}

// Models/OpenAiRequest.cs
namespace SecureChatApi.Models
{
    public class OpenAiRequest
    {
        public string Model { get; set; } = "gpt-3.5-turbo";
        public List<ChatMessage> Messages { get; set; }
        public double Temperature { get; set; } = 0.7;
        public int MaxTokens { get; set; } = 1000;
    }
}

// Models/OpenAiResponse.cs
namespace SecureChatApi.Models
{
    public class OpenAiResponse
    {
        public List<OpenAiChoice> Choices { get; set; }
        public OpenAiError Error { get; set; }
    }

    public class OpenAiChoice
    {
        public ChatMessage Message { get; set; }
    }

    public class OpenAiError
    {
        public string Message { get; set; }
    }
}

namespace SecureChatApi.Models
{
    public class OpenAIConfig
    {
        public string ApiKey { get; set; }
        public string BaseUrl { get; set; } = "https://api.openai.com/v1/";
        public string Model { get; set; } = "gpt-3.5-turbo";
    }
}