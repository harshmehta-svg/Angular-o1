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

        public async Task<UserStaticData> GetStaticDataAsync(string userId)
        {
            try
            {
                // Attempt to retrieve static data from the repository
                var staticData = await _userRepository.GetStaticDataAsync(userId);

                // Return the retrieved static data
                return staticData;
            }
            catch (Exception ex)
            {
                // Log any exceptions that occur during data retrieval
                _logger.LogError(ex, $"Error retrieving static data for user {userId}");

                // Return null or a default value to indicate failure
                return null;
            }
        }

        public async Task<UserStaticData> GetUserStaticDataByGuildIdAsync(string guildId, string userId)
        {
            try
            {
                // Attempt to retrieve static data from the repository based on guildId and userId
                var staticData = await _userRepository.GetUserStaticDataByGuildIdAsync(guildId, userId);

                // Return the retrieved static data
                return staticData;
            }
            catch (Exception ex)
            {
                // Log any exceptions that occur during data retrieval
                _logger.LogError(ex, $"Error retrieving static data for user {userId} in guild {guildId}");

                // Return null or a default value to indicate failure
                return null;
            }
        }
    }
}