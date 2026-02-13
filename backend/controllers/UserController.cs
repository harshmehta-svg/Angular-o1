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
        /// Get user data by guild ID
        /// </summary>
        /// <param name="guildId">The ID of the guild</param>
        /// <returns>User data</returns>
        [HttpGet("{guildId}")]
        public async Task<IActionResult> GetUser(int guildId)
        {
            try
            {
                var user = await _userService.GetUser(guildId);
                if (user == null)
                {
                    _logger.LogInformation($"User not found for guild ID {guildId}");
                    return NotFound("User not found");
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting user for guild ID {guildId}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}