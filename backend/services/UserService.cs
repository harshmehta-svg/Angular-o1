using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace backend.services
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public interface IUserService
    {
        List<User> GetUsers();
    }

    public class UserService : IUserService
    {
        private readonly ILogger<UserService> _logger;

        public UserService(ILogger<UserService> logger)
        {
            _logger = logger;
        }

        public List<User> GetUsers()
        {
            try
            {
                var users = new List<User>
                {
                    new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
                    new User { Id = 2, Name = "Jane Doe", Email = "jane.doe@example.com" }
                };
                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching users");
                throw;
            }
        }
    }
}