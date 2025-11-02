// Controllers/ProductDescriptionController.cs
using Chapter11PromptOps.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductDescriptionController : ControllerBase
{
    private readonly IConfigurablePromptService _promptService;
    private readonly ILogger<ProductDescriptionController> _logger;

    public ProductDescriptionController(
        IConfigurablePromptService promptService,
        ILogger<ProductDescriptionController> logger)
    {
        _promptService = promptService;
        _logger = logger;
    }

    [HttpPost("generate")]
    public async Task<ActionResult<string>> GenerateDescription([FromBody] ProductDescriptionRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.ProductInfo))
            {
                return BadRequest("Product information is required");
            }

            var description = await _promptService.GenerateDescriptionAsync(request.ProductInfo);
            return Ok(description);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating product description");
            return StatusCode(500, "An error occurred while generating the description");
        }
    }

    [HttpPost("refresh-prompt")]
    public async Task<ActionResult> RefreshPrompt()
    {
        try
        {
            await _promptService.LoadCurrentPromptAsync();
            return Ok("Prompt refreshed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refreshing prompt");
            return StatusCode(500, "An error occurred while refreshing the prompt");
        }
    }
}