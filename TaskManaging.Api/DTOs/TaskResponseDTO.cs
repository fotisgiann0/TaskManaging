using TaskManaging.Api.Enums;
using TaskStatus = TaskManaging.Api.Enums.TaskStatus;

namespace TaskManaging.Api.DTOs
{
    public class TaskResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TaskStatus Status { get; set; } 
        public TaskPriority Priority { get; set; } 
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
    }
}
