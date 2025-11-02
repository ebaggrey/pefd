using Chapter3.Models;

namespace Chapter3.Services
{
    public class AnthropicService : IAIProviderService
    {
        public Task<UnifiedAIResponse> SendChatCompletionAsync(UnifiedAIRequest request)
        {
            throw new NotImplementedException();
        }

        public bool SupportsModel(string model)
        {
            throw new NotImplementedException();
        }
    }
}
