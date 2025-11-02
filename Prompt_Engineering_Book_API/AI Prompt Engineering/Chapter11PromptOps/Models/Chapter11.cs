namespace Chapter11PromptOps.Models
{
    // Models/PromptRequest.cs
    public class PromptRequest
    {
        public List<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }

    // Models/ChatMessage.cs
    public class ChatMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    // Models/ProductDescriptionRequest.cs
    public class ProductDescriptionRequest
    {
        public string ProductInfo { get; set; } = string.Empty;
    }
}
