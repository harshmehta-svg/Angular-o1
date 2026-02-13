using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Backend.Models;
using Backend.Services;

namespace Backend.Repositories
{
    public class UserRepository : IUserRepository
    {
        // Assuming a database context or external API client
        private readonly DbContext _context;

        public UserRepository(DbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves user data based on the provided Guild Id.
        /// </summary>
        /// <param name="guildId">The Guild Id to retrieve user data for.</param>
        /// <returns>User data associated with the Guild Id, or null if not found.</returns>
        public async Task<UserData> GetUserDataByGuildId(int guildId)
        {
            try
            {
                // Implement data access logic to fetch user data
                var userData = await _context.Users
                    .Where(u => u.GuildId == guildId)
                    .FirstOrDefaultAsync();

                return userData;
            }
            catch (Exception ex)
            {
                // Log the exception for debugging and monitoring purposes
                Console.WriteLine($"An error occurred while retrieving user data: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Retrieves a user's static data based on their User Id.
        /// </summary>
        /// <param name="userId">The User Id to retrieve static data for.</param>
        /// <returns>User's static data, or null if not found.</returns>
        public async Task<UserStaticData> GetUserStaticData(int userId)
        {
            try
            {
                // Implement data access logic to fetch user's static data
                var userStaticData = await _context.UserStaticData
                    .Where(usd => usd.UserId == userId)
                    .FirstOrDefaultAsync();

                return userStaticData;
            }
            catch (Exception ex)
            {
                // Log the exception for debugging and monitoring purposes
                Console.WriteLine($"An error occurred while retrieving user's static data: {ex.Message}");
                return null;
            }
        }
    }

    public interface IUserRepository
    {
        Task<UserData> GetUserDataByGuildId(int guildId);
        Task<UserStaticData> GetUserStaticData(int userId);
    }
}