using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace backend.Services
{
    public class UserService
    {
        private readonly ILogger<UserService> _logger;

        public UserService(ILogger<UserService> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Result<List<User>> GetUsers()
        {
            try
            {
                // Simulate fetching data from a database or external source.
                // In a real-world scenario, this would involve database access.
                var users = new List<User>
                {
                    new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com", CreatedDate = DateTime.UtcNow },
                    new User { Id = 2, Name = "Jane Doe", Email = "jane.doe@example.com", CreatedDate = DateTime.UtcNow.AddDays(-1) },
                    new User { Id = 3, Name = "Peter Jones", Email = "peter.jones@example.com", CreatedDate = DateTime.UtcNow.AddDays(-2) }
                };

                _logger.LogInformation("Successfully retrieved users.");
                return Result<List<User>>.Success(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving users.");
                return Result<List<User>>.Failure($"Failed to retrieve users: {ex.Message}");
            }
        }

        public Result<User> GetUserById(int id)
        {
            try
            {
                // Simulate fetching data from a database or external source.
                // In a real-world scenario, this would involve database access.
                var users = new List<User>
                {
                    new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com", CreatedDate = DateTime.UtcNow },
                    new User { Id = 2, Name = "Jane Doe", Email = "jane.doe@example.com", CreatedDate = DateTime.UtcNow.AddDays(-1) },
                    new User { Id = 3, Name = "Peter Jones", Email = "peter.jones@example.com", CreatedDate = DateTime.UtcNow.AddDays(-2) }
                };

                var user = users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                {
                    _logger.LogWarning($"User with id {id} not found.");
                    return Result<User>.Failure($"User with id {id} not found.");
                }

                _logger.LogInformation($"Successfully retrieved user with id {id}.");
                return Result<User>.Success(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while retrieving user with id {id}.");
                return Result<User>.Failure($"Failed to retrieve user with id {id}: {ex.Message}");
            }
        }
    }

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class Result<T>
    {
        public bool IsSuccess { get; set; }
        public T Data { get; set; }
        public string ErrorMessage { get; set; }

        public static Result<T> Success(T data)
        {
            return new Result<T> { IsSuccess = true, Data = data };
        }

        public static Result<T> Failure(string errorMessage)
        {
            return new Result<T> { IsSuccess = false, ErrorMessage = errorMessage };
        }
    }
}