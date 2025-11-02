using Chapter3.Models;
using Chapter3.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chapter3.Controllers
{
    [ApiController]
    [Route("api/v1/chat")]
    [Produces("application/json")]
    public class MultiModelAIController : ControllerBase
    {
        private readonly ILogger<MultiModelAIController> _logger;
        private readonly IEnumerable<IAIProviderService> _aiProviders;
        private readonly IPromptAdapter _promptAdapter;

        public MultiModelAIController(
            ILogger<MultiModelAIController> logger,
            IEnumerable<IAIProviderService> aiProviders,
            IPromptAdapter promptAdapter)
        {
            _logger = logger;
            _aiProviders = aiProviders;
            _promptAdapter = promptAdapter;
        }

        /// <summary>
        /// Send chat completion request to specified AI model
        /// </summary>
        /// <param name="request">Chat completion request with model and messages</param>
        /// <returns>AI model response</returns>
        [HttpPost("completions")]
        [ProducesResponseType(typeof(UnifiedAIResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UnifiedAIResponse>> CreateChatCompletion([FromBody] UnifiedAIRequest request)
        {
            try
            {
                // Validate request
                var validationResult = ValidateRequest(request);
                if (!validationResult.IsValid)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid request",
                        Detail = validationResult.ErrorMessage,
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                _logger.LogInformation("Processing chat completion for model: {Model}", request.Model);

                // Find appropriate provider
                var provider = _aiProviders.FirstOrDefault(p => p.SupportsModel(request.Model));
                if (provider == null)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Unsupported model",
                        Detail = $"Model '{request.Model}' is not supported",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                // Send request to provider
                var response = await provider.SendChatCompletionAsync(request);

                _logger.LogInformation("Successfully processed chat completion for model: {Model}", request.Model);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chat completion for model: {Model}", request?.Model);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal server error",
                    Detail = "An error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Get available AI models
        /// </summary>
        /// <returns>List of supported models</returns>
        [HttpGet("models")]
        [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
        public ActionResult<List<string>> GetAvailableModels()
        {
            var models = new List<string>
        {
            // OpenAI GPT models
            "gpt-4",
            "gpt-4-turbo",
            "gpt-3.5-turbo",
            
            // Anthropic Claude models
            "claude-3-opus",
            "claude-3-sonnet",
            "claude-3-haiku",
            
            // Google Gemini models
            "gemini-1.5-pro",
            "gemini-1.5-flash",
            
            // DeepSeek models
            "deepseek-chat",
            "deepseek-coder",
            
            // Meta Llama models
            "llama-3-70b",
            "llama-3-8b",
            "llama-2-70b"
        };

            return Ok(models);
        }

        /// <summary>
        /// Validate health of AI providers
        /// </summary>
        /// <returns>Health status of each provider</returns>
        [HttpGet("health")]
        [ProducesResponseType(typeof(Dictionary<string, bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<Dictionary<string, bool>>> GetHealthStatus()
        {
            var healthStatus = new Dictionary<string, bool>();

            foreach (var provider in _aiProviders)
            {
                try
                {
                    // Simple health check - you might want to implement actual health checks
                    healthStatus[provider.GetType().Name] = true;
                }
                catch
                {
                    healthStatus[provider.GetType().Name] = false;
                }
            }

            return Ok(healthStatus);
        }

        private ValidationResult ValidateRequest(UnifiedAIRequest request)
        {
            if (request == null)
            {
                return ValidationResult.Invalid("Request body cannot be null");
            }

            if (string.IsNullOrWhiteSpace(request.Model))
            {
                return ValidationResult.Invalid("Model is required");
            }

            if (request.Messages == null || !request.Messages.Any())
            {
                return ValidationResult.Invalid("At least one message is required");
            }

            foreach (var message in request.Messages)
            {
                if (string.IsNullOrWhiteSpace(message.Content))
                {
                    return ValidationResult.Invalid("Message content cannot be empty");
                }
            }

            if (request.Temperature.HasValue && (request.Temperature < 0 || request.Temperature > 2))
            {
                return ValidationResult.Invalid("Temperature must be between 0 and 2");
            }

            if (request.MaxTokens.HasValue && request.MaxTokens <= 0)
            {
                return ValidationResult.Invalid("MaxTokens must be greater than 0");
            }

            return ValidationResult.Valid();
        }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;

        public static ValidationResult Valid() => new() { IsValid = true };
        public static ValidationResult Invalid(string message) => new() { IsValid = false, ErrorMessage = message };
    }
}
