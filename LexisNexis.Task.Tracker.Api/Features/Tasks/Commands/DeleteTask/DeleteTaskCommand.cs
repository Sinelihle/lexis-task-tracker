using LexisNexis.Task.Tracker.Application.Common;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.DeleteTask.Dtos.Response;
using MediatR;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.DeleteTask
{
    public class DeleteTaskCommand : IRequest<Result<DeleteTaskResponseDto>>
    {
        public int Id { get; set; }
    }
}
