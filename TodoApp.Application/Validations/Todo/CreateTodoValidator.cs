using FluentValidation;
using TodoApp.Application.DTOs.Todo;

namespace TodoApp.Application.Validations.Todo;

    public class CreateTodoValidator : AbstractValidator<CreateTodoRequest>
    {
        public CreateTodoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title must not exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description))
                .WithMessage("Title must not exceed 100 characters.");

            RuleFor(x => x.EndDate)
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage("EndDate, StartDate'ten küçük olamaz.");
        }
    }

