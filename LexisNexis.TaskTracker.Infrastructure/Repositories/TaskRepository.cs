using LexisNexis.Task.Tracker.Application.Common.Dtos;
using LexisNexis.Task.Tracker.Application.Common.Interfaces;
using LexisNexis.TaskTracker.Infrastructure.Entities;
using LexisNexis.TaskTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LexisNexis.TaskTracker.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TaskTrackerDbContext _context;

        public TaskRepository(TaskTrackerDbContext context)
        {
            _context = context;
        }

        public async Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken = default)
        {
            var entity = MapToEntity(task);
            _context.Tasks.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            task.Id = entity.Id;
            return task;
        }

        public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Tasks.FindAsync([id], cancellationToken);
            return entity is null ? null : MapToDto(entity);
        }

        public async Task<List<TaskItem>> GetAllAsync(string? search = null, string? sort = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Tasks.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(t =>
                    t.Title.ToLower().Contains(search.ToLower()) ||
                    t.Description.ToLower().Contains(search.ToLower()));

            query = sort == "dueDate:desc"
                ? query.OrderByDescending(t => t.DueDate)
                : query.OrderBy(t => t.DueDate);

            var entities = await query.ToListAsync(cancellationToken);
            return entities.Select(MapToDto).ToList();
        }

        public async Task<TaskItem> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Tasks.FindAsync([task.Id], cancellationToken);
            if (entity is null)
                throw new InvalidOperationException($"Task with Id {task.Id} was not found.");

            entity.Title = task.Title;
            entity.Description = task.Description;
            entity.Status = task.Status;
            entity.Priority = task.Priority;
            entity.DueDate = task.DueDate;

            await _context.SaveChangesAsync(cancellationToken);
            return MapToDto(entity);
        }

        public async System.Threading.Tasks.Task DeleteAsync(TaskItem task, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Tasks.FindAsync([task.Id], cancellationToken);
            if (entity is null)
                throw new InvalidOperationException($"Task with Id {task.Id} was not found.");

            _context.Tasks.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        private static TaskItemEntity MapToEntity(TaskItem task) => new()
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt
        };

        private static TaskItem MapToDto(TaskItemEntity entity) => new()
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            Status = entity.Status,
            Priority = entity.Priority,
            DueDate = entity.DueDate,
            CreatedAt = entity.CreatedAt
        };
    }
}
