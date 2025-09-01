
using TodoApp.Domain.Enums;

namespace TodoApp.Application.DTOs.Todo;
    public class TodoDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;     // VO -> string
        public string? Description { get; set; }              // VO -> string?
        public TodoStatus Status { get; set; }
        public DateTime StartDate { get; set; }               // DateRange.StartDate
        public DateTime EndDate { get; set; }                 // DateRange.EndDate
        public Guid OwnerId { get; private set; }  // User ile ilişki
}
