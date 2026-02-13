using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Backend.Models;
using Backend.Services;
using System.Collections.Generic;
using System.Linq;

namespace Backend.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DbContext _context;

        public UserRepository(DbContext context)
        {
            _context = context;
        }

        public async Task<User> GetUserAsync(int guildId, int userId)
        {
            try
            {
                // Retrieve static data based on guildId and userId
                var userData = await _context.Users
                    .Include(u => u.StaticData)
                    .FirstOrDefaultAsync(u => u.GuildId == guildId && u.UserId == userId);

                if (userData == null)
                {
                    throw new Exception("User not found");
                }

                return userData;
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task<List<StaticData>> GetStaticDataAsync(int guildId)
        {
            try
            {
                // Retrieve static data based on guildId
                var staticData = await _context.StaticData
                    .Where(sd => sd.GuildId == guildId)
                    .ToListAsync();

                return staticData;
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task CreateUserAsync(User user)
        {
            try
            {
                // Create a new user
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateUserAsync(User user)
        {
            try
            {
                // Update an existing user
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteUserAsync(int guildId, int userId)
        {
            try
            {
                // Delete a user
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.GuildId == guildId && u.UserId == userId);

                if (user != null)
                {
                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }
    }

    public interface IUserRepository
    {
        Task<User> GetUserAsync(int guildId, int userId);
        Task<List<StaticData>> GetStaticDataAsync(int guildId);
        Task CreateUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int guildId, int userId);
    }
}