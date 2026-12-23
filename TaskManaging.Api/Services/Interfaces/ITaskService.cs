using TaskManaging.Api.DTOs;
using TaskManaging.Api.Enums;
using TaskStatus = TaskManaging.Api.Enums.TaskStatus;

namespace TaskManaging.Api.Services.Interfaces
{
    public interface ITaskService
    {
        Task<PagedResponseDTO<TaskResponseDTO>> GetTasksAsync(
            TaskStatus? status,
            TaskPriority? priority,
            int? projectId,
            string? search,
            int page,
            int pageSize, string userId);
        Task<TaskResponseDTO?> GetTaskByIdAsync(int id, string userId);
        Task<TaskResponseDTO?> CreateTaskAsync(CreateTaskDTO taskDTO, string userId);
        Task<TaskResponseDTO?> UpdateTaskAsync(int id, UpdateTaskDTO dto, string userId);
        Task<bool> DeleteTaskAsync(int id, string userId);
    }
}
