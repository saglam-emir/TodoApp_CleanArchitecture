
using Microsoft.AspNetCore.Identity.Data;
using TodoApp.Application.DTOs.User;

namespace TodoApp.Application.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserDto?> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(RegisterRequestDto request);
        Task<string> LoginAsync(LoginRequestDto? request);
        // Task<UserDto?> GetByPasswordAsync(String password);
    }
}
