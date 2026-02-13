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
        /// Retrieves static data for a given guildId.
        /// </summary>
        /// <param name="guildId">The ID of the guild.</param>
        /// <returns>The static data for the given guildId.</returns>
        public async Task<UserStaticData> GetUserStaticData(int guildId)
        {
            try
            {
                // Call the repository method to get static data
                return await _userRepository.GetUserStaticData(guildId);
            }
            catch (Exception ex)
            {
                // Log the exception
                _logger.LogError(ex, "Error retrieving user static data for guildId {guildId}", guildId);
                throw;
            }
        }

        /// <summary>
        /// Retrieves static data for a given userId and guildId.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="guildId">The ID of the guild.</param>
        /// <returns>The static data for the given userId and guildId.</returns>
        public async Task<UserStaticData> GetUserStaticDataByUserId(int userId, int guildId)
        {
            try
            {
                // Call the repository method to get static data
                return await _userRepository.GetUserStaticDataByUserId(userId, guildId);
            }
            catch (Exception ex)
            {
                // Log the exception
                _logger.LogError(ex, "Error retrieving user static data for userId {userId} and guildId {guildId}", userId, guildId);
                throw;
            }
        }
    }
}