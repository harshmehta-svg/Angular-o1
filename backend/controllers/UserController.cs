using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        // Static data source for users
        private static List<User> _users = new List<User>
        {
            new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
            new User { Id = 2, Name = "Jane Doe", Email = "jane.doe@example.com" },
            new User { Id = 3, Name = "Admin User", Email = "admin@example.com" },
        };

        /// <summary>
        /// Get all users
        /// </summary>
        /// <returns>A list of users</returns>
        [HttpGet]
        public IActionResult GetUsers()
        {
            try
            {
                // Return the static list of users
                return Ok(_users);
            }
            catch (Exception ex)
            {
                // Handle any exceptions
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get a user by ID
        /// </summary>
        /// <param name="id">The ID of the user</param>
        /// <returns>The user data or NotFound result</returns>
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            try
            {
                // Find the user by ID
                var user = _users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                {
                    // Return NotFound if the user does not exist
                    return NotFound();
                }

                // Return the user data
                return Ok(user);
            }
            catch (Exception ex)
            {
                // Handle any exceptions
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}