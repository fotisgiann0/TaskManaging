using System.ComponentModel.DataAnnotations;
using TaskManaging.Api.Enums;
using TaskStatus = TaskManaging.Api.Enums.TaskStatus;

namespace TaskManaging.Api.DTOs
{
    public class CreateTaskDTO
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TaskStatus Status { get; set; } = TaskStatus.Open;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public DateTime? DueDate { get; set; }
        public int ProjectId { get; set; }
    }
}
