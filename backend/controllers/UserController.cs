using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        /// <summary>
        /// Handles GET requests to retrieve a list of users.
        /// </summary>
        /// <returns>A list of User objects.</returns>
        [HttpGet]
        public IActionResult GetUsers()
        {
            try
            {
                var users = new List<User>
                {
                    new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
                    new User { Id = 2, Name = "Jane Doe", Email = "jane.doe@example.com" }
                };
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Represents a user.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Gets or sets the user's ID.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user's name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the user's email.
        /// </summary>
        public string Email { get; set; }
    }
}