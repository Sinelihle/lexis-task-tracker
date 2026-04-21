using LexisNexis.Task.Tracker.Application.Common;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetAllTasks.Dtos.Response;
using MediatR;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetAllTasks
{
    public class GetAllTasksQuery : IRequest<Result<GetAllTasksResponseDto>>
    {
        public string? Search { get; init; }
        public string? Sort { get; init; }
    }
}
