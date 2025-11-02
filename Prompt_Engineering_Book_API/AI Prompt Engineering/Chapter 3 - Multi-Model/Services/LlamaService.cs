using Chapter3.Models;
using Chapter3.Services;

namespace Chapter3.Services
{
    public class LlamaService : IAIProviderService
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
