using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using TodoApp.Contracts.Interfaces;
using TodoApp.Domain.Models;
using TodoApp.Infrastructure.Persistences.Context;

namespace TodoApp.Infrastructure.Persistences.Repositories
{
    public class UserRepository : IUserRepo
    {
        private readonly TodoAppDbContext _context;

        public UserRepository(TodoAppDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetByIdAsync(Guid id)
        {
            var result = await _context.Users.FindAsync(id);
            if (result == null)
            {
                throw new KeyNotFoundException($"User with ID '{id}' not found.");
            }
            return result;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var result = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (result == null)
            {
                throw new KeyNotFoundException($"User with '{email}' address not found ");
            }
            return result;
        }

        public async Task<bool> CheckPasswordAsync(User user, string password)
        {
            var finduser = await GetByEmailAsync(user.Email);
            if (finduser == null)
            {
                throw new Exception("user not found on database");
            }
            if (string.IsNullOrEmpty(finduser.PasswordHash))
                throw new KeyNotFoundException($"User's '{password}' password not found ");

            // PasswordHash stored as SHA256 for example EXAMPLE ONLY
            using var sha = SHA256.Create();
            var computedHash = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            var hashString = Convert.ToBase64String(computedHash);

            return password == finduser.PasswordHash;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users
                                 .ToListAsync();
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
    }
}
