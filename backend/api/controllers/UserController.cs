using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace backend.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        // In-memory data store for demonstration purposes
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
                var users = _users.ToList(); // Return a copy to prevent external modifications
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get a user by ID
        /// </summary>
        /// <param name="id">The ID of the user to retrieve</param>
        /// <returns>The user with the specified ID, or NotFound if no such user exists</returns>
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            try
            {
                var user = _users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                {
                    return NotFound($"User with ID {id} not found");
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Create a new user
        /// </summary>
        /// <param name="user">The user to create</param>
        /// <returns>The created user with an HTTP 201 status code</returns>
        [HttpPost]
        public IActionResult CreateUser(User user)
        {
            try
            {
                // Basic validation
                if (string.IsNullOrEmpty(user.Name) || string.IsNullOrEmpty(user.Email))
                {
                    return BadRequest("Name and Email are required");
                }

                // Prevent duplicate emails
                if (_users.Any(u => u.Email == user.Email))
                {
                    return Conflict($"User with email {user.Email} already exists");
                }

                user.Id = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1;
                _users.Add(user);
                return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Update an existing user
        /// </summary>
        /// <param name="id">The ID of the user to update</param>
        /// <param name="updatedUser">The updated user information</param>
        /// <returns>No content with an HTTP 204 status code</returns>
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, User updatedUser)
        {
            try
            {
                var user = _users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                {
                    return NotFound($"User with ID {id} not found");
                }

                // Basic validation
                if (string.IsNullOrEmpty(updatedUser.Name) || string.IsNullOrEmpty(updatedUser.Email))
                {
                    return BadRequest("Name and Email are required");
                }

                // Prevent duplicate emails
                if (_users.Any(u => u.Email == updatedUser.Email && u.Id != id))
                {
                    return Conflict($"User with email {updatedUser.Email} already exists");
                }

                user.Name = updatedUser.Name;
                user.Email = updatedUser.Email;
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete a user by ID
        /// </summary>
        /// <param name="id">The ID of the user to delete</param>
        /// <returns>No content with an HTTP 204 status code</returns>
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var user = _users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                {
                    return NotFound($"User with ID {id} not found");
                }
                _users.Remove(user);
                return NoContent();
            }
            catch (Exception ex)
            {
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