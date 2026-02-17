using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace backend.services
{
    /// <summary>
    /// Service for handling business logic related to users.
    /// </summary>
    public class UserService
    {
        private readonly ILogger<UserService> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserService"/> class.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        public UserService(ILogger<UserService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Retrieves a list of users.
        /// </summary>
        /// <returns>A list of users.</returns>
        public List<User> GetUsers()
        {
            try
            {
                // Simulating a data source, replace with actual data access logic
                var users = new List<User>
                {
                    new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
                    new User { Id = 2, Name = "Jane Doe", Email = "jane.doe@example.com" },
                    new User { Id = 3, Name = "Admin User", Email = "admin@example.com" },
                };

                _logger.LogInformation("Users retrieved successfully.");
                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users.");
                throw;
            }
        }

        /// <summary>
        /// Retrieves a user by ID.
        /// </summary>
        /// <param name="id">The ID of the user to retrieve.</param>
        /// <returns>The user with the specified ID, or null if not found.</returns>
        public User GetUserById(int id)
        {
            try
            {
                // Simulating a data source, replace with actual data access logic
                var users = new List<User>
                {
                    new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
                    new User { Id = 2, Name = "Jane Doe", Email = "jane.doe@example.com" },
                    new User { Id = 3, Name = "Admin User", Email = "admin@example.com" },
                };

                var user = users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                {
                    _logger.LogWarning($"User with ID {id} not found.");
                }
                else
                {
                    _logger.LogInformation($"User with ID {id} retrieved successfully.");
                }

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving user with ID {id}.");
                throw;
            }
        }
    }

    /// <summary>
    /// Represents a user.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Gets or sets the ID of the user.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the email address of the user.
        /// </summary>
        public string Email { get; set; }
    }
}