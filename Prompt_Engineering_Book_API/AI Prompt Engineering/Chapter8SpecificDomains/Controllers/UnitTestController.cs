using Chapter8SpecificDomains.Models;
using Chapter8SpecificDomains.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chapter8SpecificDomains.Controllers
{
    // Controllers/UnitTestController.cs
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UnitTestController : ControllerBase
    {
        private readonly ITestGenService _testGenService;
        private readonly ILogger<UnitTestController> _logger;

        public UnitTestController(ITestGenService testGenService, ILogger<UnitTestController> logger)
        {
            _testGenService = testGenService;
            _logger = logger;
        }

        [HttpPost("generate")]
        [ProducesResponseType(typeof(UnitTestResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UnitTestResponse>> GenerateUnitTest([FromBody] UnitTestRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ClassName))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Validation Error",
                    Detail = "ClassName is required",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (string.IsNullOrWhiteSpace(request.MethodName))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Validation Error",
                    Detail = "MethodName is required",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (string.IsNullOrWhiteSpace(request.CodeSnippet))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Validation Error",
                    Detail = "CodeSnippet is required",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            try
            {
                _logger.LogInformation(
                    "Received unit test generation request for {ClassName}.{MethodName}",
                    request.ClassName, request.MethodName);

                var result = await _testGenService.GenerateUnitTestAsync(
                    request.ClassName,
                    request.MethodName,
                    request.CodeSnippet);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error generating unit test for {ClassName}.{MethodName}",
                    request.ClassName, request.MethodName);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = "An error occurred while generating unit tests",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }
    }
}
