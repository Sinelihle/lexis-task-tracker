using FluentValidation;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetAllTasks.Validation
{
    public class GetAllTasksQueryValidator : AbstractValidator<GetAllTasksQuery>
    {
        private static readonly string[] AllowedSortValues = ["dueDate:asc", "dueDate:desc"];

        public GetAllTasksQueryValidator()
        {
            RuleFor(x => x.Sort)
                .Must(s => s is null || AllowedSortValues.Contains(s))
                .WithMessage("sort must be 'dueDate:asc' or 'dueDate:desc'.");
        }
    }
}