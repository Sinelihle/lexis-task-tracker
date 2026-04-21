using LexisNexis.Task.Tracker.Application.Common;
using LexisNexis.Task.Tracker.Application.Common.Enums;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.UpdateTask.Dtos.Response;
using MediatR;
using TaskStatus = LexisNexis.Task.Tracker.Application.Common.Enums.TaskStatus;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.UpdateTask
{
    public class UpdateTaskCommand : IRequest<Result<UpdateTaskResponseDto>>
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskStatus Status { get; set; }
        public Priority Priority { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
