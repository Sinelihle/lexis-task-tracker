namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetAllTasks.Dtos.Response
{
    public class GetAllTasksResponseDto
    {
        public List<TaskItemDto> Tasks { get; set; } = [];
    }

    public class TaskItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
