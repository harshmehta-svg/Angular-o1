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

        public async Task<UserData> GetUserDataAsync(int userId)
        {
            try
            {
                // Logic to retrieve user data from repository or database
                return await _userRepository.GetUserDataAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user data for userId: {userId}", userId);
                throw;
            }
        }

        public async Task<UserStaticData> GetUserStaticDataAsync(int guildId)
        {
            try
            {
                // Logic to retrieve user static data from repository or database
                return await _userRepository.GetUserStaticDataAsync(guildId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user static data for guildId: {guildId}", guildId);
                throw;
            }
        }
    }

    public interface IUserService
    {
        Task<UserData> GetUserDataAsync(int userId);
        Task<UserStaticData> GetUserStaticDataAsync(int guildId);
    }

    public class UserData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        // Additional properties...
    }

    public class UserStaticData
    {
        public int GuildId { get; set; }
        public string GuildName { get; set; }
        // Additional properties...
    }
}