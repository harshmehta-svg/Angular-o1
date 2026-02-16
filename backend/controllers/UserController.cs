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
                // Simulate fetching user data from a data source (e.g., database).
                // In a real-world scenario, this data would be retrieved from a database or other persistent storage.
                var users = new List<User>
                {
                    new User { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", RegistrationDate = DateTime.UtcNow.AddDays(-30) },
                    new User { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", RegistrationDate = DateTime.UtcNow.AddDays(-15) },
                    new User { Id = 3, FirstName = "Peter", LastName = "Jones", Email = "peter.jones@example.com", RegistrationDate = DateTime.UtcNow.AddDays(-7) },
                    new User { Id = 4, FirstName = "Alice", LastName = "Brown", Email = "alice.brown@example.com", RegistrationDate = DateTime.UtcNow.AddDays(-1) }
                };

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
    }

    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}