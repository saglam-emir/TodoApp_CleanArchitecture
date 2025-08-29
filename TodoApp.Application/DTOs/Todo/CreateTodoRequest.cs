
using TodoApp.Domain.Enums;

namespace TodoApp.Application.DTOs.Todo;
    public class CreateTodoRequest
    {
        public string Title { get; set; } = string.Empty;     // VO olacak
        public string? Description { get; set; }              // VO olacak
        public TodoStatus Status { get; set; }
        public DateTime StartDate { get; set; }               // DateRange
        public DateTime EndDate { get; set; }                 // DateRange
        // public Guid OwnerId { get; set; }
        
        //public string OwnerId { get; set; } = string.Empty;   // User ile ilişki
        //? CreateTodoRequest DTO’dan OwnerId kaldırabilirsin, çünkü backend login olmuş kullanıcıdan çekiyor.
}

 