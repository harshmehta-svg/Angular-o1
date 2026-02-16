using System;
using System.Collections.Generic;
using System.Linq;

namespace backend.services
{
    /// <summary>
    /// Represents a user entity.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Gets or sets the user's identifier.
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

    /// <summary>
    /// Provides methods for handling user data operations.
    /// </summary>
    public class UserService
    {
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
                    new User { Id = 3, Name = "Bob Smith", Email = "bob.smith@example.com" }
                };

                return users;
            }
            catch (Exception ex)
            {
                // Log the exception and return an empty list
                Console.WriteLine($"An error occurred: {ex.Message}");
                return new List<User>();
            }
        }

        /// <summary>
        /// Retrieves a user by identifier.
        /// </summary>
        /// <param name="id">The user's identifier.</param>
        /// <returns>The user, or null if not found.</returns>
        public User GetUserById(int id)
        {
            try
            {
                // Simulating a data source, replace with actual data access logic
                var users = GetUsers();
                return users.FirstOrDefault(u => u.Id == id);
            }
            catch (Exception ex)
            {
                // Log the exception and return null
                Console.WriteLine($"An error occurred: {ex.Message}");
                return null;
            }
        }
    }
}