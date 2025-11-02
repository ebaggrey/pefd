using Chapter5ABnTesting.Models;

namespace Chapter5ABnTesting.Services
{
    // Services/PromptTournamentService.cs
    public interface IPromptTournamentService
    {
        Task<List<EvaluationResult>> RunTournamentAsync(TournamentRequest request);
    }

    public class PromptTournamentService : IPromptTournamentService
    {
        private readonly IMultiModelService _aiService;
        private readonly ILogger<PromptTournamentService> _logger;
        private const string JUDGE_MODEL = "gpt-3.5-turbo";

        public PromptTournamentService(IMultiModelService aiService, ILogger<PromptTournamentService> logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        public async Task<List<EvaluationResult>> RunTournamentAsync(TournamentRequest request)
        {
            var allResults = new List<EvaluationResult>();

            _logger.LogInformation("Starting tournament with {InputCount} inputs and {VariantCount} variants",
                request.Inputs.Length, request.Variants.Length);

            // For every single input...
            foreach (var input in request.Inputs)
            {
                // ...try every single prompt variant.
                foreach (var variant in request.Variants)
                {
                    try
                    {
                        var result = await EvaluateVariantAsync(input, variant, request.JudgePrompt, request.ContestantModel);
                        allResults.Add(result);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error evaluating variant {VariantId} for input {Input}", variant.Id, input);
                        // Continue with other evaluations even if one fails
                        allResults.Add(new EvaluationResult
                        {
                            Input = input,
                            VariantId = variant.Id,
                            Output = $"Error: {ex.Message}",
                            Score = 0
                        });
                    }
                }
            }

            _logger.LogInformation("Tournament completed with {ResultCount} results", allResults.Count);
            return allResults;
        }

        private async Task<EvaluationResult> EvaluateVariantAsync(string input, PromptVariant variant, string judgePrompt, string contestantModel)
        {
            // 1. Generate the output with the contestant model
            var userPrompt = variant.UserPromptTemplate.Replace("{input}", input);
            var messages = new[]
            {
            new ChatMessage { Role = "system", Content = variant.SystemPrompt },
            new ChatMessage { Role = "user", Content = userPrompt }
        };

            var aiRequest = new AiRequest
            {
                Model = contestantModel,
                Messages = messages
            };

            var output = await _aiService.SendRequestAsync(aiRequest);

            var result = new EvaluationResult
            {
                Input = input,
                VariantId = variant.Id,
                Output = output
            };

            // 2. Now, let's get a score from the judge
            var judgeMessages = new[]
            {
            new ChatMessage { Role = "user", Content = $"{judgePrompt}\n\nText to judge: {output}" }
        };

            var judgeRequest = new AiRequest
            {
                Model = JUDGE_MODEL,
                Messages = judgeMessages,
                MaxTokens = 10 // We just need a number
            };

            var judgeResponse = await _aiService.SendRequestAsync(judgeRequest);

            // Try to parse a number from the judge's response
            var scoreMatch = System.Text.RegularExpressions.Regex.Match(judgeResponse, @"\d");
            result.Score = scoreMatch.Success ? int.Parse(scoreMatch.Value) : 0;

            _logger.LogDebug("Variant {VariantId} scored {Score} for input: {Input}", variant.Id, result.Score, input);

            return result;
        }
    }
}
