using LexisNexis.Task.Tracker.Application.Common.Dtos;

namespace LexisNexis.Task.Tracker.Application.Common.Interfaces
{
    public interface ITaskRepository
    {
        Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken = default);
        Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<TaskItem>> GetAllAsync(string? search = null, string? sort = null, CancellationToken cancellationToken = default);
        Task<TaskItem> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default);
        System.Threading.Tasks.Task DeleteAsync(TaskItem task, CancellationToken cancellationToken = default);
    }
}
