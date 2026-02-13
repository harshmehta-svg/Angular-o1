using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Backend.Services
{
    public interface IUserService
    {
        Task<object> GetUser(int userId);
    }

    public class UserService : IUserService
    {
        private readonly ILogger<UserService> _logger;

        public UserService(ILogger<UserService> logger)
        {
            _logger = logger;
        }

        public async Task<object> GetUser(int userId)
        {
            try
            {
                // Simulating static data retrieval
                var staticData = new
                {
                    UserId = userId,
                    Username = $"User{userId}",
                    Email = $"user{userId}@example.com"
                };

                return staticData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving user data for userId: {userId}");
                throw;
            }
        }
    }
}