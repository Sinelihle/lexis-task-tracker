namespace LexisNexis.Task.Tracker.Application.Features.Tasks.Queries.GetTaskById.Dtos.Response
{
    public class GetTaskByIdResponseDto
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
