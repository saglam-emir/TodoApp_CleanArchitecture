using TodoApp.Domain.Enums;
using TodoApp.Domain.Models;
using TodoApp.Domain.ValueObjects;

namespace TodoApp.Domain.Services
{
    public class TodoManager
    {
        public void UpdateTitle(Todo todo, Title newTitle)
        {
            todo.Title = newTitle;
        }

        public void UpdateDescription(Todo todo, Description newDescription)
        {
            todo.Description = newDescription;
        }

        public void ChangeStatus(Todo todo, TodoStatus newStatus)
        {
            todo.Status = newStatus;
        }

        public void UpdateDateRange(Todo todo, DateTime startDate, DateTime endDate)
        {
            todo.DateRange?.UpdateDates(startDate, endDate);
        }
    }
}
