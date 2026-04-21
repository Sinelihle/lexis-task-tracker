using LexisNexis.Task.Tracker.Application.Common.Enums;
using LexisNexis.TaskTracker.Infrastructure.Entities;
using TaskStatus = LexisNexis.Task.Tracker.Application.Common.Enums.TaskStatus;

namespace LexisNexis.TaskTracker.Infrastructure.Persistence
{
    public static class DbSeeder
    {
        public static async System.Threading.Tasks.Task SeedAsync(TaskTrackerDbContext context)
        {
            if (context.Tasks.Any())
                return;

            var tasks = new List<TaskItemEntity>
            {
                new()
                {
                    Title = "Set up project structure",
                    Description = "Initialise solution folders, projects and NuGet packages.",
                    Status = TaskStatus.Done,
                    Priority = Priority.High,
                    DueDate = DateTime.UtcNow.AddDays(-5),
                    CreatedAt = DateTime.UtcNow.AddDays(-10)
                },
                new()
                {
                    Title = "Implement task repository",
                    Description = "Create ITaskRepository and EF Core implementation.",
                    Status = TaskStatus.Done,
                    Priority = Priority.High,
                    DueDate = DateTime.UtcNow.AddDays(-3),
                    CreatedAt = DateTime.UtcNow.AddDays(-8)
                },
                new()
                {
                    Title = "Build CRUD endpoints",
                    Description = "Expose Create, Read, Update and Delete endpoints via TasksController.",
                    Status = TaskStatus.InProgress,
                    Priority = Priority.Medium,
                    DueDate = DateTime.UtcNow.AddDays(2),
                    CreatedAt = DateTime.UtcNow.AddDays(-3)
                },
                new()
                {
                    Title = "Write unit tests",
                    Description = "Cover all handler branches using xUnit and Moq.",
                    Status = TaskStatus.New,
                    Priority = Priority.Medium,
                    DueDate = DateTime.UtcNow.AddDays(7),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Title = "Add Swagger documentation",
                    Description = "Annotate all endpoints with ProducesResponseType attributes.",
                    Status = TaskStatus.New,
                    Priority = Priority.Low,
                    DueDate = DateTime.UtcNow.AddDays(10),
                    CreatedAt = DateTime.UtcNow
                }
            };

            await context.Tasks.AddRangeAsync(tasks);
            await context.SaveChangesAsync();
        }
    }
}