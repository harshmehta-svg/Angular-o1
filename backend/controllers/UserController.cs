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
        /// Get user static data by guild id
        /// </summary>
        /// <param name="guildId">The guild id</param>
        /// <returns>The user static data</returns>
        [HttpGet("GeUser/{guildId}")]
        public async Task<IActionResult> GeUser(string guildId)
        {
            try
            {
                if (string.IsNullOrEmpty(guildId))
                {
                    return BadRequest("Guild id is required");
                }

                var data = await _userService.GetStaticDataByUserId(guildId);
                if (data == null)
                {
                    return NotFound("No data found for the given guild id");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user static data");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}