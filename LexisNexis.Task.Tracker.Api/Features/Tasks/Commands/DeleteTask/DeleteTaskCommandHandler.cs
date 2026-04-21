using LexisNexis.Task.Tracker.Application.Common;
using LexisNexis.Task.Tracker.Application.Common.Interfaces;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.DeleteTask.Dtos.Response;
using MediatR;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.DeleteTask
{
    public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, Result<DeleteTaskResponseDto>>
    {
        private readonly ITaskRepository _taskRepository;

        public DeleteTaskCommandHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<Result<DeleteTaskResponseDto>> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);

            if (task is null)
                return new Result<DeleteTaskResponseDto>().Fail().AddError($"Task with Id {request.Id} was not found.", ErrorCodes.NotFound);

            await _taskRepository.DeleteAsync(task, cancellationToken);

            return new Result<DeleteTaskResponseDto>(new DeleteTaskResponseDto { Id = request.Id });
        }
    }
}
