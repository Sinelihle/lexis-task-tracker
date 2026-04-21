using LexisNexis.Task.Tracker.Application.Common;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetTaskById.Dtos.Response;
using MediatR;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetTaskById
{
    public class GetTaskByIdQuery : IRequest<Result<GetTaskByIdResponseDto>>
    {
        public int Id { get; set; }
    }
}
