using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace backend.services
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class UserService
    {
        private readonly ILogger<UserService> _logger;

        public UserService(ILogger<UserService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Retrieves a list of all users.
        /// </summary>
        /// <returns>A list of User objects.</returns>
        public List<User> GetUsers()
        {
            try
            {
                var users = new List<User>
                {
                    new User { Id = 1, Name = "John Doe" },
                    new User { Id = 2, Name = "Jane Doe" }
                };
                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving users.");
                throw;
            }
        }
    }
}