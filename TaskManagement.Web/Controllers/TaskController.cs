using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Services.Interfaces;
using TaskManagement.Web.ViewModels;

namespace TaskManagement.Web.Controllers
{
    public class TaskController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly ICategoryService _categoryService;

        public TaskController(ITaskService taskService, ICategoryService categoryService)
        {
            _taskService = taskService;
            _categoryService = categoryService;
        }

        // GET: Task
        public async Task<IActionResult> Index()
        {
            var tasks = await _taskService.GetAllTasksAsync();
            return View(tasks);
        }

        // GET: Task/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            return View(task);
        }

        // GET: Task/Create
        public async Task<IActionResult> Create()
        {
            var vm = await BuildViewModelAsync();
            return View(vm);
        }

        // POST: Task/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm = await BuildViewModelAsync(vm);
                return View(vm);
            }

            var dto = new CreateTaskDto
            {
                Title = vm.Title,
                Description = vm.Description,
                Priority = vm.Priority,
                DueDate = vm.DueDate,
                CategoryId = vm.CategoryId
            };

            await _taskService.CreateTaskAsync(dto);
            TempData["Success"] = "Task created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Task/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null) return NotFound();

            var vm = await BuildViewModelAsync();
            vm.Id = task.Id;
            vm.Title = task.Title;
            vm.Description = task.Description;
            vm.Status = (int)Enum.Parse<Domain.Enums.TaskStatus>(task.Status);
            vm.Priority = (int)Enum.Parse<Domain.Enums.Priority>(task.Priority);
            vm.DueDate = task.DueDate;
            vm.CategoryId = task.CategoryId;

            return View(vm);
        }

        // POST: Task/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm = await BuildViewModelAsync(vm);
                return View(vm);
            }

            var dto = new UpdateTaskDto
            {
                Id = id,
                Title = vm.Title,
                Description = vm.Description,
                Status = vm.Status,
                Priority = vm.Priority,
                DueDate = vm.DueDate,
                CategoryId = vm.CategoryId
            };

            await _taskService.UpdateTaskAsync(dto);
            TempData["Success"] = "Task updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Task/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _taskService.DeleteTaskAsync(id);
            TempData["Success"] = "Task deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Task/Complete/5
        [HttpPost]
        public async Task<IActionResult> Complete(int id)
        {
            await _taskService.MarkAsCompletedAsync(id);
            TempData["Success"] = "Task marked as completed!";
            return RedirectToAction(nameof(Index));
        }

        private async Task<TaskViewModel> BuildViewModelAsync(TaskViewModel? existing = null)
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            var vm = existing ?? new TaskViewModel();

            vm.StatusList = new List<SelectListItem>
            {
                new("Todo", "1"),
                new("In Progress", "2"),
                new("Done", "3"),
                new("Cancelled", "4")
            };
            vm.PriorityList = new List<SelectListItem>
            {
                new("Low", "1"),
                new("Medium", "2"),
                new("High", "3"),
                new("Critical", "4")
            };
            vm.CategoryList = categories.Select(c =>
                new SelectListItem(c.Name, c.Id.ToString())).ToList();

            return vm;
        }
    }
}