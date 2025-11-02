using Chapter6PromptChains.Models;
using Chapter6PromptChains.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chapter6PromptChains.Controllers
{
    // Controllers/ResearchController.cs
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ResearchController : ControllerBase
    {
        private readonly IResearchAgentService _researchAgentService;
        private readonly ILogger<ResearchController> _logger;

        public ResearchController(
            IResearchAgentService researchAgentService,
            ILogger<ResearchController> logger)
        {
            _researchAgentService = researchAgentService;
            _logger = logger;
        }

        [HttpPost("research")]
        [ProducesResponseType(typeof(ResearchResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ResearchResponse>> ResearchTopic([FromBody] ResearchRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Topic))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid request",
                    Detail = "Topic is required",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            try
            {
                _logger.LogInformation("Starting research for topic: {Topic}", request.Topic);

                var result = await _researchAgentService.ResearchTopicAsync(request.Topic);

                _logger.LogInformation("Research completed for topic: {Topic}", request.Topic);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error researching topic: {Topic}", request.Topic);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Research failed",
                    Detail = "An error occurred while processing your research request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }
    }
}
