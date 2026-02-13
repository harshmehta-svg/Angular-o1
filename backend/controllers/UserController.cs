using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Backend.Services;
using Backend.Models;
using Microsoft.Extensions.Logging;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Get static data for a user based on guild ID.
        /// </summary>
        /// <param name="guildId">The ID of the guild.</param>
        /// <returns>The static data for the user.</returns>
        [HttpGet("GeUser/{guildId}")]
        public async Task<IActionResult> GeUser(string guildId)
        {
            try
            {
                if (string.IsNullOrEmpty(guildId))
                {
                    return BadRequest("Guild ID is required.");
                }

                var data = await _userService.GetStaticDataAsync(guildId);
                if (data == null)
                {
                    return NotFound("No data found for the given guild ID.");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving user data.");
                return StatusCode(500, "Internal server error.");
            }
        }
    }
}