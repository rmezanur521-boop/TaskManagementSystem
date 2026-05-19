using System.Collections.Generic;

namespace TaskManagement.Application.DTOs
{
    public class DashboardDto
    {
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int OverdueTasks { get; set; }
        public int TodoTasks { get; set; }
        public List<TaskDto> RecentTasks { get; set; } = new();
        public List<CategoryDto> Categories { get; set; } = new();
    }
}