using Moq;
using Microsoft.AspNetCore.Mvc;
using TaskManaging.Api.Controllers;
using TaskManaging.Api.Services.Interfaces;
using TaskManaging.Api.DTOs;
using TaskManaging.Api.Enums;
using TaskStatus = TaskManaging.Api.Enums.TaskStatus;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace TaskManaging.Tests.Controllers
{
    public class TasksControllerTests
    {
        private readonly Mock<ITaskService> _mockTaskService;
        private readonly TasksController _controller;

        public TasksControllerTests()
        {
            _mockTaskService = new Mock<ITaskService>();
            _controller = new TasksController(_mockTaskService.Object);

            var user = new ClaimsPrincipal(
                new ClaimsIdentity(
                    new[]
                    {
                new Claim(ClaimTypes.NameIdentifier, "test-user-1")
                    },
                    "TestAuthentication"
                )
            );

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = user
                }
            };
        }
        [Fact]
        public async Task GetTask_ExistingTask_ReturnsOk()
        {
            // Arrange
            var task = new TaskResponseDTO
            {
                Id = 1,
                Title = "Test task",
                Status = TaskStatus.Open,
                Priority = TaskPriority.Medium,
                ProjectId = 1,
                ProjectName = "Test project"
            };
            var userId = "test-user-1";

            _mockTaskService
                .Setup(s => s.GetTaskByIdAsync(1, userId))
                .ReturnsAsync(task);

            // Act
            var result = await _controller.GetTask(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedTask = Assert.IsType<TaskResponseDTO>(okResult.Value);

            Assert.Equal(task.Id, returnedTask.Id);
            Assert.Equal(task.Title, returnedTask.Title);
        }
        [Fact]
        public async Task GetTask_NonExistingTask_ReturnsNotFound()
        {
            // Arrange
            var userId = "test-user-1";
            _mockTaskService
                .Setup(s => s.GetTaskByIdAsync(999, userId))
                .ReturnsAsync((TaskResponseDTO?)null);

            // Act
            var result = await _controller.GetTask(999);
            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal("Task not found", notFoundResult.Value);
        }
        [Fact]
        public async Task CreateTask_ValidData_ReturnsCreated()
        {
            // Arrange
            var taskDto = new CreateTaskDTO
            {
                Title = "Title",
                Status = TaskStatus.Open,
                Priority = TaskPriority.Low

            };
            var createdTask = new TaskResponseDTO
            {
                Id = 1,
                Title = taskDto.Title,
                Status = taskDto.Status,
                Priority = taskDto.Priority,
            };
            var userId = "test-user-1";
            _mockTaskService
                .Setup(s => s.CreateTaskAsync(taskDto, userId))
                .ReturnsAsync(createdTask);
            // Act
            var result = await _controller.CreateTask(taskDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var returnedTask = Assert.IsType<TaskResponseDTO>(createdResult.Value);
            Assert.Equal(nameof(TasksController.GetTask), createdResult.ActionName);
            Assert.Equal(1, createdResult.RouteValues?["id"]);
            Assert.Equal(createdTask.Id, returnedTask.Id);
            Assert.Equal(createdTask.Title, returnedTask.Title);
        }
        [Fact]
        public async Task CreateTask_ProjectNotFound_ReturnsNotFound()
        {
            // Arrange
            var taskDto = new CreateTaskDTO
            {
                Title = "Title",
                Status = TaskStatus.Open,
                Priority = TaskPriority.Low,
                ProjectId = 1

            };
            var userId = "test-user-1";
            _mockTaskService
                .Setup(s => s.CreateTaskAsync(taskDto, userId))
                .ReturnsAsync((TaskResponseDTO?)null);
            // Act
            var result = await _controller.CreateTask(taskDto);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal("Project not found", notFoundResult.Value);
        }
    }
}