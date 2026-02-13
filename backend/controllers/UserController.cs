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
        /// <returns>The user data</returns>
        [HttpGet("GeUser/{guildId}")]
        public async Task<IActionResult> GeUser(int guildId)
        {
            try
            {
                var data = await _userService.GetStaticData(guildId);
                if (data == null)
                {
                    _logger.LogWarning($"No data found for guild id: {guildId}");
                    return NotFound("No data found for guild id");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting user data for guild id: {guildId}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}