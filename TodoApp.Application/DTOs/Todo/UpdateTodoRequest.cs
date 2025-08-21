using TodoApp.Domain.Enums;

namespace TodoApp.Application.DTOs.Todo
{
    public class UpdateTodoRequest
    {
        public Guid Id { get; set; }                         // we have to know id to update a item
        public string Title { get; set; } = string.Empty;     // VO
        public string? Description { get; set; }              // VO
        public TodoStatus Status { get; set; }                //enum
        public DateTime StartDate { get; set; }               // DateRange.StartDate
        public DateTime EndDate { get; set; }                 //DateRange
    }
}
