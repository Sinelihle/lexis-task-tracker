using LexisNexis.Task.Tracker.Application.Common.Interfaces;
using LexisNexis.TaskTracker.Infrastructure.Persistence;
using LexisNexis.TaskTracker.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LexisNexis.TaskTracker.Infrastructure
{
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddDbContext<TaskTrackerDbContext>(options =>
                options.UseInMemoryDatabase("TaskTrackerDb"));

            services.AddScoped<ITaskRepository, TaskRepository>();

            return services;
        }
    }
}
