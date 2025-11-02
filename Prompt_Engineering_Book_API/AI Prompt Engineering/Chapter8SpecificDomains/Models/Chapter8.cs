namespace Chapter8SpecificDomains.Models
{
    // Models/AiRequest.cs
    public class AiRequest
    {
        public string Model { get; set; } = string.Empty;
        public List<Message> Messages { get; set; } = new List<Message>();
        public double? Temperature { get; set; }
        public int? MaxTokens { get; set; }
    }

    public class Message
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    // Models/AiResponse.cs
    public class AiResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Object { get; set; } = string.Empty;
        public long Created { get; set; }
        public string Model { get; set; } = string.Empty;
        public List<Choice> Choices { get; set; } = new List<Choice>();
        public Usage Usage { get; set; } = new Usage();
    }

    public class Choice
    {
        public int Index { get; set; }
        public Message Message { get; set; } = new Message();
        public string FinishReason { get; set; } = string.Empty;
    }

    public class Usage
    {
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public int TotalTokens { get; set; }
    }

    // Models/UnitTestRequest.cs
    public class UnitTestRequest
    {
        public string ClassName { get; set; } = string.Empty;
        public string MethodName { get; set; } = string.Empty;
        public string CodeSnippet { get; set; } = string.Empty;
    }

    // Models/UnitTestResponse.cs
    public class UnitTestResponse
    {
        public string TestCode { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; }
        public string ModelUsed { get; set; } = string.Empty;
    }



    public class AiServiceSettings
    {
        public const string SectionName = "AiService";

        public string ApiKey { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = "https://api.openai.com/v1/";
        public string Model { get; set; } = "gpt-4";
        public double DefaultTemperature { get; set; } = 0.7;
        public int DefaultMaxTokens { get; set; } = 2000;
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
        public int RetryCount { get; set; } = 3;
    }
}
