using TodoApp.Domain.Abstractions;
using TodoApp.Domain.Enums;
using TodoApp.Domain.ValueObjects;

namespace TodoApp.Domain.Models;
    public class Todo : Entity
    {
        public Title Title { get; internal set; } = default!;
        public Description Description { get; internal set; } = default!;
        public TodoStatus Status { get; internal set; }
        public DateRange? DateRange { get; internal set; }

        // User ile ilişki
        public Guid OwnerId { get; private set; }  // add to ctor 


        private Todo() { } // without parameters ctor method for EF Core

        public Todo(Title title, Description description, TodoStatus status, DateRange dateRange, Guid ownerId) : base()
        {
            Title = title;
            Description = description;
            Status = status; // Default State
            DateRange = dateRange;
            OwnerId = ownerId;
        }
    }

