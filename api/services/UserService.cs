using System;
using System.Collections.Generic;
using System.Linq;

namespace Angular_o1.Services
{
    public class UserService
    {
        private static readonly List<User> _users = new List<User>
        {
            new User { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", DateOfBirth = new DateTime(1990, 01, 01) },
            new User { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", DateOfBirth = new DateTime(1985, 05, 10) },
            new User { Id = 3, FirstName = "Peter", LastName = "Jones", Email = "peter.jones@example.com", DateOfBirth = new DateTime(1992, 11, 20) }
        };

        public List<User> GetUsers()
        {
            // Returns a copy of the user list to prevent external modification.
            return _users.ToList();
        }

        public User GetUserById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public User CreateUser(string firstName, string lastName, string email, DateTime dateOfBirth)
        {
            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("First Name, Last Name, and Email are required.");
            }

            if (!IsValidEmail(email))
            {
                throw new ArgumentException("Invalid email format.");
            }

            if (_users.Any(u => u.Email == email))
            {
                throw new InvalidOperationException("Email already exists.");
            }

            int newId = _users.Any() ? _users.Max(u => u.Id) + 1 : 1;
            var newUser = new User
            {
                Id = newId,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                DateOfBirth = dateOfBirth
            };

            _users.Add(newUser);
            return newUser;
        }

        public User UpdateUser(int id, string firstName, string lastName, string email, DateTime dateOfBirth)
        {
            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("First Name, Last Name, and Email are required.");
            }

            if (!IsValidEmail(email))
            {
                throw new ArgumentException("Invalid email format.");
            }

            var existingUser = _users.FirstOrDefault(u => u.Id == id);
            if (existingUser == null)
            {
                throw new KeyNotFoundException($"User with ID {id} not found.");
            }

            if (_users.Any(u => u.Email == email && u.Id != id))
            {
                throw new InvalidOperationException("Email already exists.");
            }

            existingUser.FirstName = firstName;
            existingUser.LastName = lastName;
            existingUser.Email = email;
            existingUser.DateOfBirth = dateOfBirth;

            return existingUser;
        }

        public void DeleteUser(int id)
        {
            var userToRemove = _users.FirstOrDefault(u => u.Id == id);
            if (userToRemove == null)
            {
                throw new KeyNotFoundException($"User with ID {id} not found.");
            }

            _users.Remove(userToRemove);
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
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