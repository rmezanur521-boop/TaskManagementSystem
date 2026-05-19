using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskStatus = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.Domain.Interfaces.Repositories
{
    public interface ITaskRepository : IRepository<TaskItem>
    {
        Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskStatus status);
        Task<IEnumerable<TaskItem>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<TaskItem>> GetOverdueTasksAsync();
        Task<IEnumerable<TaskItem>> GetAllWithCategoryAsync();
        Task<TaskItem?> GetByIdWithCategoryAsync(int id);
        Task<int> GetTotalCountAsync();
        Task<int> GetCompletedCountAsync();
    }
}