using Chapter6PromptChains.Models;

namespace Chapter6PromptChains.Services
{
    // Services/IResearchAgentService.cs
    public interface IResearchAgentService
    {
        Task<ResearchResponse> ResearchTopicAsync(string topic);
    }

    // Services/ResearchAgentService.cs
    public class ResearchAgentService : IResearchAgentService
    {
        private readonly IMultiModelService _aiService;
        private readonly ILogger<ResearchAgentService> _logger;

        // Our first prompt: The Researcher
        private const string ResearcherPrompt = """
        You are a research assistant. Your only goal is to find three recent and relevant facts about a given topic.
        Present them as a simple, concise list. Do not analyze them yet.
        """;

        // Our second prompt: The Analyst
        private const string AnalystPrompt = """
        You are a business analyst. You will be given a list of facts.
        Your job is to identify the single most surprising insight from the list and explain why it's significant in one sentence.
        """;

        public ResearchAgentService(IMultiModelService aiService, ILogger<ResearchAgentService> logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        public async Task<ResearchResponse> ResearchTopicAsync(string topic)
        {
            // --- Step 1: The Research Phase ---
            _logger.LogInformation("Step 1: Researching topic: {Topic}", topic);

            var facts = await _aiService.SendRequestAsync(new AiRequest
            {
                Model = "gpt-4",
                Messages = new List<Message>
            {
                new Message { Role = "system", Content = ResearcherPrompt },
                new Message { Role = "user", Content = $"Topic: {topic}" }
            }
            });

            // --- Step 2: The Analysis Phase ---
            // We take the output from step 1 and feed it directly into step 2
            _logger.LogInformation("Step 2: Analyzing facts...");

            var analysis = await _aiService.SendRequestAsync(new AiRequest
            {
                Model = "gpt-4",
                Messages = new List<Message>
            {
                new Message { Role = "system", Content = AnalystPrompt },
                new Message { Role = "user", Content = $"Facts: {facts}" } // This is the chain!
            }
            });

            return new ResearchResponse
            {
                Analysis = analysis,
                Facts = facts,
                ProcessedAt = DateTime.UtcNow
            };
        }
    }
}
