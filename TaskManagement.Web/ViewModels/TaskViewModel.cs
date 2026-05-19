using Microsoft.AspNetCore.Mvc.Rendering;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Web.ViewModels
{
    public class TaskViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Status { get; set; }
        public int Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public int? CategoryId { get; set; }

        public List<SelectListItem> StatusList { get; set; } = new();
        public List<SelectListItem> PriorityList { get; set; } = new();
        public List<SelectListItem> CategoryList { get; set; } = new();
    }

    public class TaskIndexViewModel
    {
        public IEnumerable<TaskDto> Tasks { get; set; } = new List<TaskDto>();
        public DashboardDto Dashboard { get; set; } = new();
        public string? FilterStatus { get; set; }
        public string? FilterPriority { get; set; }
    }
}