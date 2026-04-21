using FluentValidation;
using LexisNexis.Task.Tracker.Application.Common;
using LexisNexis.Task.Tracker.Application.Common.Interfaces;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetAllTasks.Dtos.Response;
using MediatR;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetAllTasks
{
    public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, Result<GetAllTasksResponseDto>>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IValidator<GetAllTasksQuery> _validator;

        public GetAllTasksQueryHandler(ITaskRepository taskRepository, IValidator<GetAllTasksQuery> validator)
        {
            _taskRepository = taskRepository;
            _validator = validator;
        }

        public async Task<Result<GetAllTasksResponseDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToList();
                return new Result<GetAllTasksResponseDto>().Fail().AddErrors(errors, ErrorCodes.ValidationError);
            }

            var items = await _taskRepository.GetAllAsync(request.Search, request.Sort, cancellationToken);

            var tasks = items.Select(t => new TaskItemDto
            {
                Id          = t.Id,
                Title       = t.Title,
                Description = t.Description,
                Status      = t.Status.ToString(),
                Priority    = t.Priority.ToString(),
                DueDate     = t.DueDate,
                CreatedAt   = t.CreatedAt
            }).ToList();

            return new Result<GetAllTasksResponseDto>(new GetAllTasksResponseDto { Tasks = tasks });
        }
    }
}
