using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Angular_o1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;

        public UserController(ILogger<UserController> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet("GetUsers")]
        public IActionResult GetUsers()
        {
            try
            {
                // Simulate fetching users from a data source (e.g., database).
                // In a real application, this would involve database queries.
                var users = GetStaticUsers();

                if (users == null || !users.Any())
                {
                    _logger.LogInformation("No users found.");
                    return NotFound("No users found.");
                }

                _logger.LogInformation($"Successfully retrieved {users.Count} users.");
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving users.");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        private List<User> GetStaticUsers()
        {
            // This method returns a static list of users for demonstration purposes.
            // In a real application, this data would come from a database or other persistent storage.
            return new List<User>
            {
                new User { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", DateOfBirth = new DateTime(1990, 01, 01) },
                new User { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", DateOfBirth = new DateTime(1985, 05, 15) },
                new User { Id = 3, FirstName = "Robert", LastName = "Jones", Email = "robert.jones@example.com", DateOfBirth = new DateTime(1992, 11, 20) }
            };
        }
    }

    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
}