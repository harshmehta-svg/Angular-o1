using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Backend.Models;
using Backend.Data;

namespace Backend.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly BackendDbContext _context;

        public UserRepository(BackendDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves static data for a given guildId.
        /// </summary>
        /// <param name="guildId">The ID of the guild.</param>
        /// <returns>The static data for the specified guild.</returns>
        public async Task<UserStaticData> GetUserStaticData(int guildId)
        {
            try
            {
                return await _context.UserStaticData
                    .Where(usd => usd.GuildId == guildId)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"An error occurred while retrieving user static data: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Retrieves static data for a given guildId and userId.
        /// </summary>
        /// <param name="guildId">The ID of the guild.</param>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>The static data for the specified guild and user.</returns>
        public async Task<UserStaticData> GetUserStaticDataByGuildAndUser(int guildId, int userId)
        {
            try
            {
                return await _context.UserStaticData
                    .Where(usd => usd.GuildId == guildId && usd.UserId == userId)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"An error occurred while retrieving user static data: {ex.Message}");
                return null;
            }
        }
    }

    public interface IUserRepository
    {
        Task<UserStaticData> GetUserStaticData(int guildId);
        Task<UserStaticData> GetUserStaticDataByGuildAndUser(int guildId, int userId);
    }
}