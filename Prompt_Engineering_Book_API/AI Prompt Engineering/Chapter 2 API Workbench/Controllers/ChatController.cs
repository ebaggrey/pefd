using Chapter2APIWorkbench.Models;
using Chapter2APIWorkbench.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chapter2APIWorkbench.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ChatController : ControllerBase
    {
        private readonly IOpenAIService _openAIService;
        private readonly ILogger<ChatController> _logger;

        public ChatController(IOpenAIService openAIService, ILogger<ChatController> logger)
        {
            _openAIService = openAIService;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ChatResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ChatResponse>> SendMessage([FromBody] ChatRequest request)
        {
            try
            {
                _logger.LogInformation("Received chat message request");

                // Validate request
                if (request?.Messages == null || !request.Messages.Any())
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid request",
                        Detail = "At least one message is required",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                // Ensure we have at least one user message
                var userMessage = request.Messages.FirstOrDefault(m => m.Role == MessageRole.User);
                if (userMessage == null || string.IsNullOrWhiteSpace(userMessage.Content))
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid request",
                        Detail = "At least one user message with content is required",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                // Send to OpenAI
                var response = await _openAIService.SendChatAsync(request);

                _logger.LogInformation("Successfully processed chat message");

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chat message");

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal server error",
                    Detail = "An error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }
    }
}
