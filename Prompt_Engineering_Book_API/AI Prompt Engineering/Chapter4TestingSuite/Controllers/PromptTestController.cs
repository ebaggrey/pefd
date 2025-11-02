using Chapter4TestingSuite.Models;
using Chapter4TestingSuite.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chapter4TestingSuite.Controllers
{
    // Controllers/PromptTestController.cs
    [ApiController]
    [Route("api/[controller]")]
    public class PromptTestController : ControllerBase
    {
        private readonly IPromptTesterService _promptTesterService;

        public PromptTestController(IPromptTesterService promptTesterService)
        {
            _promptTesterService = promptTesterService;
        }

        [HttpPost("run-suite")]
        public async Task<ActionResult<TestSuiteResult>> RunTestSuite()
        {
            var result = await _promptTesterService.RunTestSuiteAsync();
            return Ok(result);
        }

        [HttpPost("run-custom-suite")]
        public async Task<ActionResult<TestSuiteResult>> RunCustomTestSuite([FromBody] List<TestCase> testCases)
        {
            if (testCases == null || !testCases.Any())
            {
                return BadRequest("Test cases are required");
            }

            var result = await _promptTesterService.RunTestSuiteAsync(testCases);
            return Ok(result);
        }

        [HttpPost("run-single")]
        public async Task<ActionResult<TestResult>> RunSingleTest([FromBody] TestCase testCase)
        {
            if (testCase == null)
            {
                return BadRequest("Test case is required");
            }

            var result = await _promptTesterService.RunSingleTestAsync(testCase);
            return Ok(result);
        }

        [HttpGet("health")]
        public ActionResult HealthCheck()
        {
            return Ok("Prompt Testing API is running");
        }
    }
}
