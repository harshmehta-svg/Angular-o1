using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace backend.services
{
    public class UserService
    {
        private readonly ILogger<UserService> _logger;

        public UserService(ILogger<UserService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Retrieves a list of users.
        /// </summary>
        /// <returns>A list of User objects.</returns>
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
                _logger.LogError(ex, "An error occurred while retrieving users.");
                throw;
            }
        }

        /// <summary>
        /// Retrieves a user by ID.
        /// </summary>
        /// <param name="id">The ID of the user to retrieve.</param>
        /// <returns>A User object if found, otherwise null.</returns>
        public User GetUserById(int id)
        {
            try
            {
                var users = GetUsers();
                return users.Find(u => u.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving a user by ID.");
                throw;
            }
        }

        /// <summary>
        /// Creates a new user.
        /// </summary>
        /// <param name="user">The User object to create.</param>
        /// <returns>The created User object.</returns>
        public User CreateUser(User user)
        {
            try
            {
                var users = GetUsers();
                user.Id = users.Count + 1;
                users.Add(user);
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating a new user.");
                throw;
            }
        }

        /// <summary>
        /// Updates an existing user.
        /// </summary>
        /// <param name="id">The ID of the user to update.</param>
        /// <param name="user">The updated User object.</param>
        /// <returns>The updated User object.</returns>
        public User UpdateUser(int id, User user)
        {
            try
            {
                var users = GetUsers();
                var existingUser = GetUserById(id);
                if (existingUser != null)
                {
                    existingUser.Name = user.Name;
                    existingUser.Email = user.Email;
                }
                return existingUser;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating a user.");
                throw;
            }
        }

        /// <summary>
        /// Deletes a user by ID.
        /// </summary>
        /// <param name="id">The ID of the user to delete.</param>
        public void DeleteUser(int id)
        {
            try
            {
                var users = GetUsers();
                var userToDelete = GetUserById(id);
                if (userToDelete != null)
                {
                    users.Remove(userToDelete);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting a user.");
                throw;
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