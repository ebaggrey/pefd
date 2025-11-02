namespace Chapter6PromptChains.Models
{
    // Models/AiRequest.cs
    public class AiRequest
    {
        public string Model { get; set; } = string.Empty;
        public List<Message> Messages { get; set; } = new List<Message>();
    }

    // Models/Message.cs
    public class Message
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    // Models/ResearchRequest.cs
    public class ResearchRequest
    {
        public string Topic { get; set; } = string.Empty;
    }

    // Models/ResearchResponse.cs
    public class ResearchResponse
    {
        public string Analysis { get; set; } = string.Empty;
        public string Facts { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; }
    }
}
