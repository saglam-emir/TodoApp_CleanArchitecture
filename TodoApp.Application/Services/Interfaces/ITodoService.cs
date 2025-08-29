
using TodoApp.Application.DTOs.Todo;
using TodoApp.Domain.Enums;

namespace TodoApp.Application.Services.Interfaces;
    public interface ITodoService
    {
        Task<IEnumerable<TodoDto>> GetAllAsync();
        Task<TodoDto?> GetByIdAsync(Guid id); // func(User user){ _repo.GetByIdAsync(user.Id) }
        Task<Guid> CreateAsync(CreateTodoRequest request);
        Task<bool> UpdateAsync(UpdateTodoRequest request);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<TodoDto>> GetByStatusAsync(TodoStatus status); // special methods for ITodoService
}

