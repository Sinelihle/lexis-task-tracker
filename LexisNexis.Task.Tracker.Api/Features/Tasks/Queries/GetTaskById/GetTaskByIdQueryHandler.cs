using LexisNexis.Task.Tracker.Application.Common;
using LexisNexis.Task.Tracker.Application.Common.Interfaces;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetTaskById.Dtos.Response;
using MediatR;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetTaskById
{
    public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, Result<GetTaskByIdResponseDto>>
    {
        private readonly ITaskRepository _taskRepository;

        public GetTaskByIdQueryHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<Result<GetTaskByIdResponseDto>> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);

            if (task is null)
                return new Result<GetTaskByIdResponseDto>().Fail().AddError($"Task with Id {request.Id} was not found.", ErrorCodes.NotFound);

            var response = new GetTaskByIdResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status.ToString(),
                Priority = task.Priority.ToString(),
                DueDate = task.DueDate,
                CreatedAt = task.CreatedAt
            };

            return new Result<GetTaskByIdResponseDto>(response);
        }
    }
}
