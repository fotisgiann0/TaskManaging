using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManaging.Api.DTOs;
using TaskManaging.Api.Enums;
using TaskManaging.Api.Models;
using TaskManaging.Api.Services;
using TaskManaging.Api.Services.Interfaces;
using TaskStatus = TaskManaging.Api.Enums.TaskStatus;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TaskManaging.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks(TaskStatus? status, TaskPriority? priority, 
            int? projectId, string? search, int page=1, int pageSize=10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest("Invalid pagination parameters");
            }

            var result = await _taskService.GetTasksAsync(
                status, priority, projectId, search, page, pageSize, userId);
            
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var task = await _taskService.GetTaskByIdAsync(id, userId);
            if(task == null)
            {
                return NotFound("Task not found");
            }
            return Ok(task);
        }
        [HttpPost]
        public async Task<IActionResult> CreateTask(CreateTaskDTO taskDTO)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            if (!Enum.IsDefined(typeof(TaskPriority), taskDTO.Priority))
            {
                return BadRequest("Invalid task priority");
            }
            if (!Enum.IsDefined(typeof(TaskStatus), taskDTO.Status))
            {
                return BadRequest("Invalid task status");
            }
            var task = await  _taskService.CreateTaskAsync(taskDTO, userId);
            if (task == null)
            {
                return NotFound("Project not found");
            }

            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateTask(int id, UpdateTaskDTO dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            if (dto.Title != null && string.IsNullOrWhiteSpace(dto.Title))
            {
                return BadRequest("Task title cannot be empty");
            }
          
            if (dto.Priority != null && !Enum.IsDefined(typeof(TaskPriority), dto.Priority.Value))
            {
                return BadRequest("Invalid task priority");
            }
           
            if (dto.Status != null && !Enum.IsDefined(typeof(TaskStatus), dto.Status.Value))
            {
                return BadRequest("Invalid task status");
            }
            var task = await _taskService.UpdateTaskAsync(id, dto, userId);
            if (task == null)
            {
                return NotFound("Task was not found");
            }

            return Ok(task);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var task = await _taskService.DeleteTaskAsync(id, userId);
            if(!task)
            {
                return NotFound("Task was not found");
            }
            
            return NoContent();
        }
    }
}
