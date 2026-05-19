using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Services.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetAllTasksAsync();
        Task<TaskDto?> GetTaskByIdAsync(int id);
        Task<TaskDto> CreateTaskAsync(CreateTaskDto dto);
        Task<TaskDto> UpdateTaskAsync(UpdateTaskDto dto);
        Task<bool> DeleteTaskAsync(int id);
        Task<bool> MarkAsCompletedAsync(int id);
        Task<DashboardDto> GetDashboardAsync();
    }
}