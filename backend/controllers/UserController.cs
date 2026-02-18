using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        // Static data source for demonstration purposes
        private static List<User> _users = new List<User>
        {
            new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
            new User { Id = 2, Name = "Jane Doe", Email = "jane.doe@example.com" },
            new User { Id = 3, Name = "Admin User", Email = "admin@example.com" }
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
                // Return the static list of users
                return Ok(_users);
            }
            catch (Exception ex)
            {
                // Log the exception and return a 500 Internal Server Error response
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Handles GET requests to retrieve a user by ID.
        /// </summary>
        /// <param name="id">The ID of the user to retrieve.</param>
        /// <returns>The User object if found, or a 404 Not Found response.</returns>
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            try
            {
                // Find the user by ID
                var user = _users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                {
                    // Return a 404 Not Found response if the user is not found
                    return NotFound();
                }

                // Return the user
                return Ok(user);
            }
            catch (Exception ex)
            {
                // Log the exception and return a 500 Internal Server Error response
                return StatusCode(500, "Internal server error");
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