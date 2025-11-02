using Chapter8SpecificDomains.Models;
using Microsoft.Extensions.Options;

namespace Chapter8SpecificDomains.Services
{
    // Services/TestGenService.cs
    public class TestGenService : ITestGenService
    {
        private readonly IMultiModelService _aiService;
        private readonly AiServiceSettings _settings;
        private readonly ILogger<TestGenService> _logger;

        public TestGenService(
            IMultiModelService aiService,
            IOptions<AiServiceSettings> settings,
            ILogger<TestGenService> logger)
        {
            _aiService = aiService;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<UnitTestResponse> GenerateUnitTestAsync(string className, string methodName, string codeSnippet)
        {
            var prompt = $$"""
            You are a senior QA engineer. Your task is to write comprehensive unit tests.

            For the following TypeScript method, generate 5 different Jasmine test cases.
            Include tests for normal cases, edge cases, and potential errors.
            Return ONLY the code for the 'it()' blocks.

            Class: {{className}}
            Method: {{methodName}}
            Code: {{codeSnippet}}
            """;

            var request = new AiRequest
            {
                Model = _settings.Model,
                Messages = new List<Message>
            {
                new Message { Role = "user", Content = prompt }
            },
                Temperature = _settings.DefaultTemperature,
                MaxTokens = _settings.DefaultMaxTokens
            };

            try
            {
                _logger.LogInformation(
                    "Generating unit tests for {ClassName}.{MethodName} using model {Model}",
                    className, methodName, _settings.Model);

                var response = await _aiService.SendRequestAsync(request);

                if (response.Choices.Count == 0)
                {
                    throw new InvalidOperationException("No response generated from AI service");
                }

                var testCode = response.Choices[0].Message.Content?.Trim() ?? string.Empty;

                _logger.LogInformation(
                    "Successfully generated unit tests for {ClassName}.{MethodName}. Tokens used: {PromptTokens} prompt, {CompletionTokens} completion",
                    className, methodName, response.Usage.PromptTokens, response.Usage.CompletionTokens);

                return new UnitTestResponse
                {
                    TestCode = testCode,
                    GeneratedAt = DateTime.UtcNow,
                    ModelUsed = response.Model
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error generating unit tests for {ClassName}.{MethodName}",
                    className, methodName);
                throw;
            }
        }
    }
}
