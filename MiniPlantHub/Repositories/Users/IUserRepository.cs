using MiniPlantHub.Data.Entities;
using MiniPlantHub.Data.Models;

namespace MiniPlantHub.Repositories.Users
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(int id);
        Task<User> GetByUsernameAsync(string username);
        Task<User> GetByEmailAsync(string email);
        Task<User> GetByUsernameOrEmailAsync(string usernameOrEmail);
        Task<User> GetBySessionIdAsync(string sessionId);
        Task<bool> ExistsByUsernameAsync(string username);
        Task<bool> ExistsByEmailAsync(string email);
        Task<User> AddAsync(User user);
        Task<User> UpdateAsync(User user);
        Task<bool> DeleteAsync(int id);
        Task<string> GenerateUniqueSessionIdAsync();
    }
}