using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TodoApp.Contracts.Interfaces;
using TodoApp.Domain.Enums;
using TodoApp.Domain.Models;
using TodoApp.Infrastructure.Persistences.Context;

namespace TodoApp.Infrastructure.Persistences.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly TodoAppDbContext _context;

        public TodoRepository(TodoAppDbContext context)
        {
            _context = context;
        }

        // IAppRepo<Todo> implementasyonları
        public async Task<Todo> GetByIdAsync(Guid id)
        {
            var result = await _context.Todos.FindAsync(id);
            if(result == null)
            {
                throw new KeyNotFoundException($"Todo with ID {id} not found.");
            }
            return result;
        }

        public async Task<IEnumerable<Todo>> GetAllAsync()
        {
            return await _context.Todos.ToListAsync();
        }

        public async Task AddAsync(Todo entity)
        {
            await _context.Todos.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Todo entity)
        {
            _context.Todos.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo != null)
            {
                _context.Todos.Remove(todo);
                await _context.SaveChangesAsync();
            }
        }

        // ITodoRepository özel metod
        public async Task<IEnumerable<Todo>> GetTodosByStatusAsync(TodoStatus status)
        {
            return await _context.Todos
                                 .Where(t => t.Status == status)
                                 .AsNoTracking()
                                 .ToListAsync();
        }
    }
}