using System.ComponentModel.DataAnnotations;
using TaskManaging.Api.Enums;
using TaskStatus = TaskManaging.Api.Enums.TaskStatus;

namespace TaskManaging.Api.DTOs
{
    public class UpdateTaskDTO  
    {
        [MaxLength(150)]
        public string? Title { get; set; }
        public string? Description { get; set; }
        public TaskStatus? Status { get; set; }
        public TaskPriority? Priority { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
