using TaskManagement.Domain.Enums;
using TaskStatus = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.Domain.Entities
{
    public class TaskItem : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TaskStatus Status { get; set; } = TaskStatus.Todo;
        public Priority Priority { get; set; } = Priority.Medium;
        public DateTime? DueDate { get; set; }
        public bool IsCompleted { get; set; } = false;
        public int? CategoryId { get; set; }

        // Navigation
        public Category? Category { get; set; }

        // Domain Business Rules
        public void MarkAsCompleted()
        {
            IsCompleted = true;
            Status = TaskStatus.Done;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsInProgress()
        {
            Status = TaskStatus.InProgress;
            UpdatedAt = DateTime.UtcNow;
        }

        public bool IsOverdue() =>
            DueDate.HasValue && DueDate.Value < DateTime.UtcNow && !IsCompleted;
    }
}