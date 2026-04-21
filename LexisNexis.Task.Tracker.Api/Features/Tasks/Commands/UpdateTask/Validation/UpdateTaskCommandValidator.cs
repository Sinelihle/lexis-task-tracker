using FluentValidation;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.UpdateTask;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.UpdateTask.Validation
{
    public class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
    {
        private readonly int _titleMaxLength = 200;
        private readonly int _descriptionMaxLength = 1000;

        public UpdateTaskCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("A valid task Id is required.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title cannot be empty.")
                .MaximumLength(_titleMaxLength).WithMessage($"Title cannot exceed {_titleMaxLength} characters.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description cannot be empty.")
                .MaximumLength(_descriptionMaxLength).WithMessage($"Description cannot exceed {_descriptionMaxLength} characters.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Status must be a valid value: New, InProgress, Done.");

            RuleFor(x => x.Priority)
                .IsInEnum().WithMessage("Priority must be a valid value: Low, Medium, High.");

            RuleFor(x => x.DueDate)
                .GreaterThan(DateTime.UtcNow).WithMessage("DueDate must be a future date.")
                .When(x => x.DueDate.HasValue);
        }
    }
}
