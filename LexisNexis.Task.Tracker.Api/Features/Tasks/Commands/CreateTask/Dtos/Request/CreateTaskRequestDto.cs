using LexisNexis.Task.Tracker.Application.Common.Enums;
using TaskStatus = LexisNexis.Task.Tracker.Application.Common.Enums.TaskStatus;


namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask.Dtos.Request
{
    public class CreateTaskRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskStatus Status { get; set; }
        public Priority Priority { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
