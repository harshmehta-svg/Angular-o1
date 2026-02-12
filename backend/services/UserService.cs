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

        public async Task<User> GetUserData(int userId)
        {
            try
            {
                var user = await _userRepository.GetUserByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning($"User with ID {userId} not found.");
                    throw new ArgumentException($"User with ID {userId} not found.", nameof(userId));
                }
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving user data for user ID {userId}.");
                throw;
            }
        }

        public async Task<User> GetUserByGuildIdAsync(int guildId)
        {
            try
            {
                var user = await _userRepository.GetUserByGuildIdAsync(guildId);
                if (user == null)
                {
                    _logger.LogWarning($"User with Guild ID {guildId} not found.");
                    throw new ArgumentException($"User with Guild ID {guildId} not found.", nameof(guildId));
                }
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving user data for guild ID {guildId}.");
                throw;
            }
        }
    }
}