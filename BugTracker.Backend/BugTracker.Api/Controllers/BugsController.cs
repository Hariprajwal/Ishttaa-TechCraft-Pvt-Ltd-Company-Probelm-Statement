using BugTracker.Application.Dtos;
using BugTracker.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BugTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BugsController : ControllerBase
    {
        private readonly IBugService _bugService;
        private readonly ILogger<BugsController> _logger;

        public BugsController(IBugService bugService, ILogger<BugsController> logger)
        {
            _bugService = bugService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BugDto>>> GetBugs([FromQuery] string? search, [FromQuery] string? status)
        {
            _logger.LogInformation("Fetching bugs with search: {Search} and status: {Status}", search, status);
            var bugs = await _bugService.GetAllBugsAsync(search, status);
            return Ok(bugs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BugDto>> GetBug(int id)
        {
            var bug = await _bugService.GetBugByIdAsync(id);
            if (bug == null)
            {
                return NotFound(new { Message = $"Bug with ID {id} not found." });
            }
            return Ok(bug);
        }

        [HttpPost]
        public async Task<ActionResult<BugDto>> CreateBug(CreateBugDto createBugDto)
        {
            var bug = await _bugService.CreateBugAsync(createBugDto);
            return CreatedAtAction(nameof(GetBug), new { id = bug.Id }, bug);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBug(int id, UpdateBugDto updateBugDto)
        {
            var existingBug = await _bugService.GetBugByIdAsync(id);
             if (existingBug == null)
            {
                return NotFound(new { Message = $"Bug with ID {id} not found." });
            }

            await _bugService.UpdateBugAsync(id, updateBugDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBug(int id)
        {
             var existingBug = await _bugService.GetBugByIdAsync(id);
             if (existingBug == null)
            {
                return NotFound(new { Message = $"Bug with ID {id} not found." });
            }

            await _bugService.DeleteBugAsync(id);
            return NoContent();
        }
    }
}
