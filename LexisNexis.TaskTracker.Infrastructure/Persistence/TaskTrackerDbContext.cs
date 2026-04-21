using LexisNexis.TaskTracker.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace LexisNexis.TaskTracker.Infrastructure.Persistence
{
    public class TaskTrackerDbContext : DbContext
    {
        public TaskTrackerDbContext(DbContextOptions<TaskTrackerDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItemEntity> Tasks => Set<TaskItemEntity>();
    }
}
