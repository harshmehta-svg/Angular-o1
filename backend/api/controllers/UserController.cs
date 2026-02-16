using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace backend.api.Controllers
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
                // Simulate fetching users from a database or other data source.
                // In a real-world scenario, you would replace this with actual data retrieval logic.
                var users = new List<User>
                {
                    new User { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", CreatedDate = DateTime.UtcNow.AddDays(-10) },
                    new User { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", CreatedDate = DateTime.UtcNow.AddDays(-5) },
                    new User { Id = 3, FirstName = "Peter", LastName = "Jones", Email = "peter.jones@example.com", CreatedDate = DateTime.UtcNow.AddDays(-2) }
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
        public DateTime CreatedDate { get; set; }
    }
}