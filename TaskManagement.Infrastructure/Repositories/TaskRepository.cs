using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Interfaces.Repositories;
using TaskManagement.Infrastructure.Data;
using TaskStatus = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.Infrastructure.Repositories
{
    public class TaskRepository : BaseRepository<TaskItem>, ITaskRepository
    {
        public TaskRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<TaskItem>> GetAllWithCategoryAsync() =>
            await _context.Tasks
                .Include(t => t.Category)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

        public async Task<TaskItem?> GetByIdWithCategoryAsync(int id) =>
            await _context.Tasks
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskStatus status) =>
            await _context.Tasks
                .Include(t => t.Category)
                .Where(t => t.Status == status)
                .ToListAsync();

        public async Task<IEnumerable<TaskItem>> GetByCategoryAsync(int categoryId) =>
            await _context.Tasks
                .Include(t => t.Category)
                .Where(t => t.CategoryId == categoryId)
                .ToListAsync();

        public async Task<IEnumerable<TaskItem>> GetOverdueTasksAsync() =>
            await _context.Tasks
                .Include(t => t.Category)
                .Where(t => t.DueDate < DateTime.UtcNow && !t.IsCompleted)
                .ToListAsync();

        public async Task<int> GetTotalCountAsync() =>
            await _context.Tasks.CountAsync();

        public async Task<int> GetCompletedCountAsync() =>
            await _context.Tasks.CountAsync(t => t.IsCompleted);
    }
}