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
        /// Get user data by guild id
        /// </summary>
        /// <param name="guildId">The id of the guild</param>
        /// <returns>User data</returns>
        [HttpGet("{guildId}")]
        public async Task<IActionResult> GetUser(int guildId)
        {
            try
            {
                var userData = await _userService.GetUserData(guildId);
                if (userData == null)
                {
                    _logger.LogInformation($"No user data found for guild id {guildId}");
                    return NotFound();
                }
                return Ok(userData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting user data for guild id {guildId}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}