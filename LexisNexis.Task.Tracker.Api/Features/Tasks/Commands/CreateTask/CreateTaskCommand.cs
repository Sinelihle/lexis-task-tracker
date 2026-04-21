using LexisNexis.Task.Tracker.Application.Common;
using LexisNexis.Task.Tracker.Application.Common.Enums;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask.Dtos.Response;
using MediatR;
using TaskStatus = LexisNexis.Task.Tracker.Application.Common.Enums.TaskStatus;

namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask
{
    public class CreateTaskCommand : IRequest<Result<CreateTaskResponseDto>>
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskStatus Status { get; set; }
        public Priority Priority { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
