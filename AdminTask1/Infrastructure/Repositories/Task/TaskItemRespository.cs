namespace AdminTask.Infrastructure.Repositories.Task
{
    using AdminTask.Domain.Entities;
    using AdminTask.Infrastructure.Data;
    using AdminTask.Interfaces.TaskItem;
    using Microsoft.EntityFrameworkCore;
    using System.Threading.Tasks;

    public sealed class TaskItemRespository(AppDbContext context) : ITaskItemRepository
    {
        /// </ inheritdoc />
        public async Task<TaskItem> AddTaskItemAsync(TaskItem task, CancellationToken ct = default)
        {
            var result = await context.Set<TaskItem>().AddAsync(task, ct);
            await context.SaveChangesAsync(ct);
            return result.Entity;
        }

        /// </ inheritdoc />
        public async Task DeleteTaskItemAsync(TaskItem task, CancellationToken ct = default)
        {
            await Task.Run(() => context.Set<TaskItem>().Remove(task), ct);
            await context.SaveChangesAsync(ct);
        }

        /// </ inheritdoc />
        public async Task<IReadOnlyList<TaskItem>> GetAllTaskItemAsync(TaskStatusEnm? status, CancellationToken ct = default)
        {
            IQueryable<TaskItem> query = context.Set<TaskItem>();
            if (status is not null)
            {
                query = query.Where(t => t.Status == status);
            }
            return await query.OrderByDescending(t => t.CreatedAt).ToListAsync(ct);
        }

        /// </ inheritdoc />
        public async Task<TaskItem?> GetTaskItemByIdAsync(int id, CancellationToken ct = default)
        {
            IQueryable<TaskItem> query = context.Set<TaskItem>();
            return await query.FirstOrDefaultAsync(t => t.Id == id, ct);
        }

        /// </ inheritdoc />
        public async Task UpdateTaskItemAsync(TaskItem task, CancellationToken ct = default)
        {
            await Task.Run(() => context.Set<TaskItem>().Update(task), ct);
            await context.SaveChangesAsync(ct);
        }
    }
}
