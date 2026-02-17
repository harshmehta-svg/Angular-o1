using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        // In-memory data store for demonstration purposes
        private static List<User> _users = new List<User>
        {
            new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
            new User { Id = 2, Name = "Jane Doe", Email = "jane.doe@example.com" }
        };

        /// <summary>
        /// Handles GET requests to retrieve a list of all users.
        /// </summary>
        /// <returns>A list of User objects.</returns>
        [HttpGet]
        public IActionResult GetUsers()
        {
            try
            {
                // Return the list of users
                return Ok(_users);
            }
            catch (Exception ex)
            {
                // Handle any unexpected errors
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles GET requests to retrieve a user by ID.
        /// </summary>
        /// <param name="id">The ID of the user to retrieve.</param>
        /// <returns>The User object if found, or NotFoundResult if not.</returns>
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            try
            {
                // Find the user by ID
                var user = _users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                {
                    // Return 404 if user not found
                    return NotFound();
                }

                // Return the user
                return Ok(user);
            }
            catch (Exception ex)
            {
                // Handle any unexpected errors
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