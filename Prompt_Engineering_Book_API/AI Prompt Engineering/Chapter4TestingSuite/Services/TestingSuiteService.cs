using Chapter4TestingSuite.Models;

namespace Chapter4TestingSuite.Services
{
    // Services/IAIChatService.cs
    public interface IAIChatService
    {
        Task<string> AnalyzeSentimentAsync(string input);
    }

    // Services/AIChatService.cs
    public class AIChatService : IAIChatService
    {
        public async Task<string> AnalyzeSentimentAsync(string input)
        {
            // Your actual AI service implementation
            // This is a mock implementation for demonstration
            await Task.Delay(100); // Simulate API call

            return input.ToLower().Contains("happy") ? "positive" :
                   input.ToLower().Contains("sad") ? "negative" : "neutral";
        }
    }

    // Services/IPromptTesterService.cs
    public interface IPromptTesterService
    {
        Task<TestSuiteResult> RunTestSuiteAsync();
        Task<TestSuiteResult> RunTestSuiteAsync(List<TestCase> testCases);
        Task<TestResult> RunSingleTestAsync(TestCase testCase);
    }

    // Services/PromptTesterService.cs
    public class PromptTesterService : IPromptTesterService
    {
        private readonly IAIChatService _aiService;
        private readonly ILogger<PromptTesterService> _logger;

        public PromptTesterService(IAIChatService aiService, ILogger<PromptTesterService> logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        public async Task<TestSuiteResult> RunTestSuiteAsync()
        {
            var defaultTestCases = GetDefaultTestCases();
            return await RunTestSuiteAsync(defaultTestCases);
        }

        public async Task<TestSuiteResult> RunTestSuiteAsync(List<TestCase> testCases)
        {
            var result = new TestSuiteResult();

            foreach (var testCase in testCases)
            {
                var testResult = await RunSingleTestAsync(testCase);
                result.TestResults.Add(testResult);

                _logger.LogInformation(
                    "Input: \"{Input}\" | Expected: {Expected}, Got: {Actual}, PASS: {Passed}",
                    testCase.Input, testCase.ExpectedOutput, testResult.ActualOutput, testResult.Passed);
            }

            return result;
        }

        public async Task<TestResult> RunSingleTestAsync(TestCase testCase)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                var actualOutput = await _aiService.AnalyzeSentimentAsync(testCase.Input);
                stopwatch.Stop();

                return new TestResult
                {
                    Input = testCase.Input,
                    ExpectedOutput = testCase.ExpectedOutput,
                    ActualOutput = actualOutput,
                    Passed = actualOutput.Equals(testCase.ExpectedOutput, StringComparison.OrdinalIgnoreCase),
                    ExecutionTime = stopwatch.Elapsed
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error running test case: {Input}", testCase.Input);

                return new TestResult
                {
                    Input = testCase.Input,
                    ExpectedOutput = testCase.ExpectedOutput,
                    ActualOutput = $"Error: {ex.Message}",
                    Passed = false,
                    ExecutionTime = stopwatch.Elapsed
                };
            }
        }

        private List<TestCase> GetDefaultTestCases()
        {
            return new List<TestCase>
        {
            new() { Input = "I'm so happy today!", ExpectedOutput = "positive", Category = "Positive" },
            new() { Input = "This is terrible.", ExpectedOutput = "negative", Category = "Negative" },
            new() { Input = "The weather is okay.", ExpectedOutput = "neutral", Category = "Neutral" },
            new() { Input = "I feel amazing!", ExpectedOutput = "positive", Category = "Positive" },
            new() { Input = "This is the worst day ever.", ExpectedOutput = "negative", Category = "Negative" }
        };
        }
    }
}
