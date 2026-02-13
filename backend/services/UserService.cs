using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Backend.Repositories;
using Backend.Models;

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

        public async Task<UserStaticData> GetStaticDataByUserId(string userId)
        {
            try
            {
                if (string.IsNullOrEmpty(userId))
                {
                    throw new ArgumentException("User ID cannot be null or empty", nameof(userId));
                }

                var data = await _userRepository.GetStaticDataByUserId(userId);
                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving static data for userId: {userId}", userId);
                throw;
            }
        }

        public async Task<UserStaticData> GetUserStaticDataByGuildId(string guildId)
        {
            try
            {
                if (string.IsNullOrEmpty(guildId))
                {
                    throw new ArgumentException("Guild ID cannot be null or empty", nameof(guildId));
                }

                var userStaticData = await _userRepository.GetUserStaticDataByGuildId(guildId);
                return userStaticData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user static data for guildId: {guildId}", guildId);
                throw;
            }
        }
    }
}