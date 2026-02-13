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

        public async Task<UserStaticData> GetUserStaticData(int userId)
        {
            try
            {
                // Call the repository method to retrieve static data
                var staticData = await _userRepository.GetUserStaticData(userId);

                // Return the retrieved static data
                return staticData;
            }
            catch (Exception ex)
            {
                // Log the exception
                _logger.LogError(ex, "Error retrieving user static data");

                // Throw a custom exception
                throw new ServiceException("Failed to retrieve user static data", ex);
            }
        }
    }

    public interface IUserService
    {
        Task<UserStaticData> GetUserStaticData(int userId);
    }

    public class ServiceException : Exception
    {
        public ServiceException(string message, Exception innerException) : base(message, innerException) { }
    }
}