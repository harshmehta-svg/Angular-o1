using Backend.Models;
using Backend.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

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

        /// <summary>
        /// Retrieves user data based on the provided Guild Id.
        /// </summary>
        /// <param name="guildId">The Guild Id to fetch user data for.</param>
        /// <returns>UserData object containing the fetched user data.</returns>
        public async Task<UserData> GetUserData(int guildId)
        {
            try
            {
                // Implement logic to fetch user data based on guildId
                var userData = await _userRepository.GetUserData(guildId);
                return userData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching user data for Guild Id: {guildId}");
                throw;
            }
        }

        /// <summary>
        /// Validates the input Guild Id and returns a boolean indicating whether it's valid.
        /// </summary>
        /// <param name="guildId">The Guild Id to validate.</param>
        /// <returns>True if the Guild Id is valid, false otherwise.</returns>
        private bool IsValidGuildId(int guildId)
        {
            // Implement logic to validate the Guild Id (e.g., check for positive integer)
            return guildId > 0;
        }
    }
}