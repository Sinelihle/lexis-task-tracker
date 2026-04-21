using FluentValidation;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask.Validation
{
    public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
    {
        private readonly int _titleMaxLength = 200;
        private readonly int _descriptionMaxLength = 1000;

        public CreateTaskCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("{PropertyName} cannot be empty.")
                .MaximumLength(_titleMaxLength).WithMessage($"Title cannot exceed {_titleMaxLength} characters.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("{PropertyName} cannot be empty.")
                .MaximumLength(_descriptionMaxLength).WithMessage($"Description cannot exceed {_descriptionMaxLength} characters.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("{PropertyName} must be a valid value: New, InProgress, Done.");

            RuleFor(x => x.Priority)
                .IsInEnum().WithMessage("{PropertyName} must be a valid value: Low, Medium, High.");

            RuleFor(x => x.DueDate)
                .GreaterThan(DateTime.UtcNow).WithMessage("{PropertyName} must be a future date.")
                .When(x => x.DueDate.HasValue);
        }
    }
}
