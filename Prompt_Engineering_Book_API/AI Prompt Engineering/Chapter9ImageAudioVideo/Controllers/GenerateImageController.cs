
using Chapter9ImageAudioVideo.Models.ImageGenAPI.Models;
using Chapter9ImageAudioVideo.Services.ImageGenAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chapter9ImageAudioVideo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenerateImageController : ControllerBase
    {
        private readonly IOpenAIService _openAIService;
        private readonly ILogger<GenerateImageController> _logger;

        public GenerateImageController(
            IOpenAIService openAIService,
            ILogger<GenerateImageController> logger)
        {
            _openAIService = openAIService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult<ImageGenResponse>> GenerateImage([FromBody] ImageGenRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Prompt))
                {
                    return BadRequest(new ImageGenResponse
                    {
                        Error = "Prompt is required"
                    });
                }

                // Validate size
                var validSizes = new[] { "1024x1024", "1792x1024", "1024x1792" };
                if (!validSizes.Contains(request.Size))
                {
                    return BadRequest(new ImageGenResponse
                    {
                        Error = "Invalid size. Must be one of: 1024x1024, 1792x1024, 1024x1792"
                    });
                }

                // Validate quality
                var validQualities = new[] { "standard", "hd" };
                if (!validQualities.Contains(request.Quality))
                {
                    return BadRequest(new ImageGenResponse
                    {
                        Error = "Invalid quality. Must be 'standard' or 'hd'"
                    });
                }

                var result = await _openAIService.GenerateImageAsync(request);

                if (result.Success)
                {
                    _logger.LogInformation("Image generated successfully for prompt: {Prompt}", request.Prompt);
                    return Ok(result);
                }
                else
                {
                    _logger.LogWarning("Image generation failed: {Error}", result.Error);
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GenerateImage endpoint");
                return StatusCode(500, new ImageGenResponse
                {
                    Error = "An unexpected error occurred"
                });
            }
        }

        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new { status = "Healthy", timestamp = DateTime.UtcNow });
        }
    }
}
