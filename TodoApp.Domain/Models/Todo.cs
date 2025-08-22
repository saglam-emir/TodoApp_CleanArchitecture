
using TodoApp.Domain.Abstractions;
using TodoApp.Domain.Enums;
using TodoApp.Domain.ValueObjects;

namespace TodoApp.Domain.Models;
    public class Todo : Entity
    {
        public Title Title { get; private set; } = default!;
        public Description Description { get; private set; } = default!;
        public TodoStatus Status { get; private set; }
        public DateRange? DateRange { get; private set; }

        private Todo() { } // without parameters ctor method for EF Core

        public Todo(Title title, Description description, DateRange dateRange) : base()
        {
            Title = title;
            Description = description;
            Status = TodoStatus.NotStarted; // Default State
            DateRange = dateRange;
        }

        // Updating Methods - todomanager
        public void UpdateTitle(Title newTitle) => Title = newTitle;
        public void UpdateDescription(Description newDescription) => Description = newDescription;
        public void ChangeStatus(TodoStatus newStatus) => Status = newStatus;
        public void UpdateDateRange(DateTime startDate, DateTime endDate) => DateRange?.UpdateDates(startDate, endDate);
    }

