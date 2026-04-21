using LexisNexis.Task.Tracker.Application.Common.Enums;
using TaskStatus = LexisNexis.Task.Tracker.Application.Common.Enums.TaskStatus;

namespace LexisNexis.TaskTracker.Infrastructure.Entities
{
    public class TaskItemEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskStatus Status { get; set; }
        public Priority Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
