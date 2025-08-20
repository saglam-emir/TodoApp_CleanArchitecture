
using TodoApp.Domain.Enums;
using TodoApp.Domain.Models;

namespace TodoApp.Contracts.Interfaces; 
    public interface ITodoRepository : IAppRepo<Todo>
    {
        // Special methods for TodoRepository
        Task<IEnumerable<Todo>> GetTodosByStatusAsync(TodoStatus status);
    }

