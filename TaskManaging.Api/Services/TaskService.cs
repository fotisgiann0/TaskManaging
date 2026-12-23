using Microsoft.EntityFrameworkCore;
using TaskManaging.Api.Data;
using TaskManaging.Api.DTOs;
using TaskManaging.Api.Enums;
using TaskManaging.Api.Models;
using TaskManaging.Api.Services.Interfaces;
using TaskStatus = TaskManaging.Api.Enums.TaskStatus;

namespace TaskManaging.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly TaskDbContext _context;
        public TaskService(TaskDbContext context)
        {
            _context = context; 
        }
        public async Task<PagedResponseDTO<TaskResponseDTO>> GetTasksAsync(
            TaskStatus? status,
            TaskPriority? priority,
            int? projectId,
            string? search,
            int page,
            int pageSize, string userId)
        {
            var query = _context.Tasks.Where(t => !t.IsDeleted && t.Project.UserId == userId);
            if (status.HasValue)
            {
                query = query.Where(t => t.Status == status.Value);
            }
            if (priority.HasValue)
            {
                query = query.Where(t => t.Priority == priority.Value);
            }
            if (projectId.HasValue)
            {
                query = query.Where(t => t.ProjectId == projectId.Value);
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(t => t.Title.Contains(search));
            }
            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            query = query.OrderBy(t => t.Id).Skip((page - 1) * pageSize).Take(pageSize);

            var tasks = await query
                .Select(t => new TaskResponseDTO
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    Priority = t.Priority,
                    DueDate = t.DueDate,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    ProjectId = t.ProjectId,
                    ProjectName = t.Project.Name
                }).ToListAsync();
            var response = new PagedResponseDTO<TaskResponseDTO>
            {
                Items = tasks,
                TotalItems = totalItems,
                TotalPages = totalPages,
                PageSize = pageSize,
                CurrentPage = page
            };
            return response;
        }
        public async Task<TaskResponseDTO?> GetTaskByIdAsync(int id, string userId)
        {
            var task = await _context.Tasks.
                Where(t => t.Id == id && !t.IsDeleted && t.Project.UserId == userId).
                Select(t => new TaskResponseDTO
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    Priority = t.Priority,
                    DueDate = t.DueDate,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    ProjectId = t.ProjectId,
                    ProjectName = t.Project.Name
                }).FirstOrDefaultAsync();
            return task;
        }
        public async Task<TaskResponseDTO?> CreateTaskAsync(CreateTaskDTO taskDTO, string userId)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == taskDTO.ProjectId && !p.IsDeleted && p.UserId == userId);
            if (project == null)
            {
                return null;
            }
            var task = new TaskItem
            {
                Title = taskDTO.Title,
                Description = taskDTO.Description,
                Status = taskDTO.Status,
                Priority = taskDTO.Priority,
                DueDate = taskDTO.DueDate,
                ProjectId = taskDTO.ProjectId,
                CreatedAt = DateTime.UtcNow,
                //IsDeleted = false no need bool defaults in to false
            };
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            var resDto = new TaskResponseDTO
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
                ProjectId = task.ProjectId,
                ProjectName = project.Name
            };
            return resDto;
        }
        public async Task<TaskResponseDTO?> UpdateTaskAsync(int id, UpdateTaskDTO dto, string userId)
        {
            var task = await _context.Tasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted && t.Project.UserId == userId);
            if (task == null)
            {
                return null;
            }
            if (dto.Description != null)
            {
                task.Description = dto.Description;
            }
            if (dto.Title != null)
            {
                task.Title = dto.Title;
            }
            if (dto.Priority != null)
            {
                task.Priority = dto.Priority.Value;
            }
            if (dto.Status != null)
            {
                task.Status = dto.Status.Value;
            }
            if (dto.DueDate != null)
            {
                task.DueDate = dto.DueDate;
            }
            task.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            var resDto = new TaskResponseDTO
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
                ProjectId = task.ProjectId,
                ProjectName = task.Project.Name
            };
            return resDto;
        }
        public async Task<bool> DeleteTaskAsync(int id, string userId)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted && t.Project.UserId == userId);
            if (task == null)
            {
                return false;
            }
            task.IsDeleted = true;
            task.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
