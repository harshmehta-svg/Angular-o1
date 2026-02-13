using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Backend.Models;
using Backend.Repositories;

namespace Backend.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<UserData> GetUserData(int guildId)
        {
            try
            {
                // Fetch user data based on guildId from the repository
                var userData = await _userRepository.GetUserData(guildId);

                // Return the fetched user data
                return userData;
            }
            catch (Exception ex)
            {
                // Log the exception
                _logger.LogError(ex, "Error fetching user data for guildId: {guildId}", guildId);

                // Throw a custom exception or return a default value
                throw new Exception($"Failed to fetch user data for guildId: {guildId}");
            }
        }
    }
}