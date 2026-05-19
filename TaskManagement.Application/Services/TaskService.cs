using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Services.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Interfaces;
//using TaskManagement.Domain.Entities;
//using TaskManagement.Domain.Exceptions;
//using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public TaskService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks = await _uow.Tasks.GetAllWithCategoryAsync();
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int id)
        {
            var task = await _uow.Tasks.GetByIdWithCategoryAsync(id);
            if (task == null || task.IsDeleted)
                throw new NotFoundException("Task", id);
            return _mapper.Map<TaskDto>(task);
        }

        public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto)
        {
            var task = _mapper.Map<TaskItem>(dto);
            await _uow.Tasks.AddAsync(task);
            await _uow.SaveChangesAsync();
            var created = await _uow.Tasks.GetByIdWithCategoryAsync(task.Id);
            return _mapper.Map<TaskDto>(created!);
        }

        public async Task<TaskDto> UpdateTaskAsync(UpdateTaskDto dto)
        {
            var task = await _uow.Tasks.GetByIdAsync(dto.Id);
            if (task == null || task.IsDeleted)
                throw new NotFoundException("Task", dto.Id);

            _mapper.Map(dto, task);
            task.UpdatedAt = DateTime.UtcNow;
            _uow.Tasks.Update(task);
            await _uow.SaveChangesAsync();

            var updated = await _uow.Tasks.GetByIdWithCategoryAsync(task.Id);
            return _mapper.Map<TaskDto>(updated!);
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _uow.Tasks.GetByIdAsync(id);
            if (task == null || task.IsDeleted)
                throw new NotFoundException("Task", id);

            task.IsDeleted = true;
            task.UpdatedAt = DateTime.UtcNow;
            _uow.Tasks.Update(task);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkAsCompletedAsync(int id)
        {
            var task = await _uow.Tasks.GetByIdAsync(id);
            if (task == null || task.IsDeleted)
                throw new NotFoundException("Task", id);

            task.MarkAsCompleted();
            _uow.Tasks.Update(task);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var allTasks = await _uow.Tasks.GetAllWithCategoryAsync();
            var taskList = allTasks.ToList();
            var categories = await _uow.Categories.GetCategoriesWithTaskCountAsync();

            return new DashboardDto
            {
                TotalTasks = taskList.Count,
                CompletedTasks = taskList.Count(t => t.IsCompleted),
                InProgressTasks = taskList.Count(t => t.Status == Domain.Enums.TaskStatus.InProgress),
                OverdueTasks = taskList.Count(t => t.IsOverdue()),
                TodoTasks = taskList.Count(t => t.Status == Domain.Enums.TaskStatus.Todo),
                RecentTasks = _mapper.Map<List<TaskDto>>(taskList.OrderByDescending(t => t.CreatedAt).Take(5)),
                Categories = _mapper.Map<List<CategoryDto>>(categories)
            };
        }
    }
}