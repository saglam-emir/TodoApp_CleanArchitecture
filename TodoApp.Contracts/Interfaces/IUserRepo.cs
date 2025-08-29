

using TodoApp.Domain.Models;

namespace TodoApp.Contracts.Interfaces
{
    public interface IUserRepo : IAppRepo<User>
    {
        // Special methods for UserRepository
        Task<User?> GetByEmailAsync(string email);
        Task<bool> CheckPasswordAsync(User user, string password);
    }
}
