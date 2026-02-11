using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        // In-memory data store for demonstration purposes.
        // In a real application, use a database or another data storage solution.
        private static List<User> _users = new List<User>
        {
            new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
            new User { Id = 2, Name = "Jane Doe", Email = "jane.doe@example.com" }
        };

        /// <summary>
        /// Handles GET requests to fetch all user data.
        /// </summary>
        /// <returns>A list of users.</returns>
        [HttpGet]
        public IActionResult GetUsers()
        {
            try
            {
                var users = _users.ToList(); // Return a copy to prevent external modifications.
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Represents a user.
        /// </summary>
        public class User
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
        }
    }
}