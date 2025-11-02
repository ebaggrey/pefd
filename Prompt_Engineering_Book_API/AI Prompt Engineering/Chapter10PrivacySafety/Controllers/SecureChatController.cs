using Microsoft.AspNetCore.Mvc;
using SecureChatApi.Models;
using SecureChatApi.Services;

namespace SecureChatApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SecureChatController : ControllerBase
    {
        private readonly ISecureChatService _secureChatService;
        private readonly ILogger<SecureChatController> _logger;

        public SecureChatController(
            ISecureChatService secureChatService,
            ILogger<SecureChatController> logger)
        {
            _secureChatService = secureChatService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult<ChatResponse>> SendMessage([FromBody] ChatRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.UserInput))
            {
                return BadRequest(new ChatResponse
                {
                    Success = false,
                    Error = "User input is required"
                });
            }

            try
            {
                var result = await _secureChatService.SendUserMessageAsync(request.UserInput);

                if (!result.Success)
                {
                    _logger.LogWarning("Chat request failed: {Error}", result.Error);
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chat request");
                return StatusCode(500, new ChatResponse
                {
                    Success = false,
                    Error = "Internal server error"
                });
            }
        }

        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow });
        }
    }
}