using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Services.Interfaces;
using TaskManagement.Web.ViewModels;

namespace TaskManagement.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITaskService _taskService;

        public HomeController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        public async Task<IActionResult> Index()
        {
            var dashboard = await _taskService.GetDashboardAsync();
            var tasks = await _taskService.GetAllTasksAsync();
            var vm = new TaskIndexViewModel
            {
                Dashboard = dashboard,
                Tasks = tasks
            };
            return View(vm);
        }
    }
}