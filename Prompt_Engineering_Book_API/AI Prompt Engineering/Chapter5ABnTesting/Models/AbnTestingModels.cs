namespace Chapter5ABnTesting.Models
{
    // Models/PromptVariant.cs
    public class PromptVariant
    {
        public string Id { get; set; } = string.Empty;
        public string SystemPrompt { get; set; } = string.Empty;
        public string UserPromptTemplate { get; set; } = string.Empty;
    }

    // Models/EvaluationResult.cs
    public class EvaluationResult
    {
        public string Input { get; set; } = string.Empty;
        public string VariantId { get; set; } = string.Empty;
        public string Output { get; set; } = string.Empty;
        public int Score { get; set; }
    }

    // Models/TournamentRequest.cs
    public class TournamentRequest
    {
        public string[] Inputs { get; set; } = Array.Empty<string>();
        public PromptVariant[] Variants { get; set; } = Array.Empty<PromptVariant>();
        public string JudgePrompt { get; set; } = string.Empty;
        public string ContestantModel { get; set; } = "gpt-4";
    }

    // Models/ChatMessage.cs
    public class ChatMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    // Models/AiRequest.cs
    public class AiRequest
    {
        public string Model { get; set; } = string.Empty;
        public ChatMessage[] Messages { get; set; } = Array.Empty<ChatMessage>();
        public int? MaxTokens { get; set; }
    }
}
