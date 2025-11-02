using Chapter5ABnTesting.Models;
using Chapter5ABnTesting.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chapter5ABnTesting.Controllers
{
    // Controllers/PromptTournamentController.cs
    [ApiController]
    [Route("api/[controller]")]
    public class PromptTournamentController : ControllerBase
    {
        private readonly IPromptTournamentService _tournamentService;
        private readonly ILogger<PromptTournamentController> _logger;

        public PromptTournamentController(IPromptTournamentService tournamentService, ILogger<PromptTournamentController> logger)
        {
            _tournamentService = tournamentService;
            _logger = logger;
        }

        [HttpPost("run")]
        public async Task<ActionResult<List<EvaluationResult>>> RunTournament([FromBody] TournamentRequest request)
        {
            try
            {
                if (request.Inputs == null || request.Inputs.Length == 0)
                    return BadRequest("At least one input is required");

                if (request.Variants == null || request.Variants.Length == 0)
                    return BadRequest("At least one prompt variant is required");

                if (string.IsNullOrWhiteSpace(request.JudgePrompt))
                    return BadRequest("Judge prompt is required");

                var results = await _tournamentService.RunTournamentAsync(request);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running tournament");
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("health")]
        public ActionResult HealthCheck()
        {
            return Ok("Prompt Tournament API is running");
        }
    }
}
