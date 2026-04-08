using Coure.Models;
using Coure.Services.ILogic;
using Microsoft.AspNetCore.Mvc;

namespace Coure.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScoreController : ControllerBase
    {
        private readonly IScoreService _scoreService;

        public ScoreController(IScoreService scoreService)
        {
            _scoreService = scoreService;
        }

        /// <summary>
        /// Calculates the total score for an array of integers.
        /// Rules: Even = +1pt, Odd = +3pts, Eight = +5pts (bonus, stacks with even rule)
        /// </summary>
        [HttpPost("calculate")]
        [ProducesResponseType(typeof(ScoreResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Calculate([FromBody] ScoreRequest request)
        {
            if (request?.Numbers == null || request.Numbers.Length == 0)
                return BadRequest("Please provide a non-empty array of integers.");

            var result = _scoreService.CalculateScore(request.Numbers);
            return Ok(result);
        }
    }
}
