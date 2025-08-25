using Microsoft.EntityFrameworkCore;
using MiniPlantHub.Data;
using MiniPlantHub.Data.Models;

namespace MiniPlantHub.Repositories.Users;

    public class UserRepository : IUserRepository
    {
        private readonly PlantDbContext _context;

        public UserRepository(PlantDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);
        }

        public async Task<User> GetByUsernameOrEmailAsync(string usernameOrEmail)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => (u.Username == usernameOrEmail || u.Email == usernameOrEmail) && u.IsActive);
        }

        public async Task<User> GetBySessionIdAsync(string sessionId)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.SessionId == sessionId && u.IsActive);
        }

        public async Task<bool> ExistsByUsernameAsync(string username)
        {
            return await _context.Users.AnyAsync(u => u.Username == username);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<User> AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateAsync(User user)
        {
            user.UpdatedDate = DateTime.UtcNow;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await GetByIdAsync(id);
            if (user == null) return false;

            user.IsActive = false;
            user.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> GenerateUniqueSessionIdAsync()
        {
            string sessionId;
            bool exists;
            
            do
            {
                sessionId = Guid.NewGuid().ToString();
                exists = await _context.Users.AnyAsync(u => u.SessionId == sessionId);
            } 
            while (exists);

            return sessionId;
        }
    }