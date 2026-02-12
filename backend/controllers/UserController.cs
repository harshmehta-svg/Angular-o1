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
        /// Get user data by guild ID.
        /// </summary>
        /// <param name="guildId">The ID of the guild.</param>
        /// <returns>The user data.</returns>
        [HttpGet("GetUser(Guild Id)")]
        public async Task<IActionResult> GetUserByGuildId(int guildId)
        {
            try
            {
                var userData = await _userService.GetUserDataByGuildId(guildId);
                if (userData == null)
                {
                    _logger.LogInformation($"No user data found for guild ID {guildId}.");
                    return NotFound();
                }
                return Ok(userData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting user data for guild ID {guildId}.");
                return StatusCode(500, "Internal server error.");
            }
        }
    }
}