using TaskManaging.Api.DTOs;
using TaskManaging.Api.Enums;
using TaskManaging.Api.Models;
using TaskManaging.Api.Services;
using TaskManaging.Tests.Helpers;
using TaskStatus = TaskManaging.Api.Enums.TaskStatus;

namespace TaskManaging.Tests.Services
{
    public class TaskServiceTests
    {
        [Fact]
        public async Task DeleteTaskAsync_ExistingTask_ReturnsTrue()
        {
            // Arrange
            var context = TestDbContextFactory.Create();

            var project = new Project
            {
                Name = "Test Project",
                UserId = "test-user-1"
            };

            context.Projects.Add(project);
            await context.SaveChangesAsync();

            var task = new TaskItem
            {
                Title = "Test task",
                CreatedAt = DateTime.UtcNow,
                ProjectId = project.Id,
                Project = project
            };

            context.Tasks.Add(task);
            await context.SaveChangesAsync();

            var service = new TaskService(context);
            var userId = "test-user-1";

            // Act
            var result = await service.DeleteTaskAsync(task.Id, userId);

            // Assert
            Assert.True(result);

            var deletedTask = await context.Tasks.FindAsync(task.Id);

            Assert.NotNull(deletedTask);
            Assert.True(deletedTask.IsDeleted);
            Assert.NotNull(deletedTask.DeletedAt);

            await context.DisposeAsync();
        }
        [Fact]
        public async Task DeleteTaskAsync_NonExistingTask_ReturnsFalse()
        {
            // Arrange
            var context = TestDbContextFactory.Create();
            var service = new TaskService(context);
            var userId = "test-user-1";
            // Act
            var result = await service.DeleteTaskAsync(999, userId);

            // Assert
            Assert.False(result);

            await context.DisposeAsync();
        }
        [Fact]
        public async Task DeleteTaskAsync_AlreadyDeletedTask_ReturnsFalse()
        {
            // Arrange
            var context = TestDbContextFactory.Create();

            var project = new Project
            {
                Name = "Test Project",
                UserId = "test-user-1"
            };

            context.Projects.Add(project);
            await context.SaveChangesAsync();
            var task = new TaskItem
            {
                Title = "Test task",
                CreatedAt = DateTime.UtcNow,
                IsDeleted = true,
                ProjectId = project.Id,
                Project = project
            };
            context.Tasks.Add(task);
            await context.SaveChangesAsync();

            var service = new TaskService(context);
            var userId = "test-user-1";

            // Act
            var result = await service.DeleteTaskAsync(task.Id, userId);
            var deletedTask = await context.Tasks.FindAsync(task.Id);
            // Assert
            Assert.False(result);
            Assert.NotNull(deletedTask);
            Assert.True(deletedTask.IsDeleted);

            await context.DisposeAsync();

        }
        [Fact]
        public async Task GetTaskByIdAsync_ExistingTask_ReturnsTaskDTO()
        {
            // Arrange
            await using var context = TestDbContextFactory.Create();
            var project = new Project
            {
                Name = "New Project",
                Description = "Some Description for testing",
                UserId = "test-user-1"
            };
            context.Projects.Add(project);
            var task = new TaskItem
            {
                Title = "Test task",
                CreatedAt = DateTime.UtcNow,
                ProjectId= project.Id,
                Project = project
            };
            context.Tasks.Add(task);
            await context.SaveChangesAsync();
            var service = new TaskService(context);
            var userId = "test-user-1";

            // Act
            var result = await service.GetTaskByIdAsync(task.Id, userId);
            Assert.NotNull(result);
            Assert.Equal(task.Id, result.Id);
            Assert.Equal(task.Title, result.Title);
            Assert.Equal(project.Id, result.ProjectId);
            Assert.Equal(project.Name, result.ProjectName);
        }
        [Fact]
        public async Task GetTaskByIdAsync_NonExistingTask_ReturnsNull()
        {
            // Arrange
            await using var context = TestDbContextFactory.Create();
            var service = new TaskService(context);
            var userId = "test-user-1";

            // Act
            var result = await service.GetTaskByIdAsync(999, userId);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        public async Task GetTaskByIdAsync_DeletedTask_ReturnsNull()
        {
            // Arrange
            await using var context = TestDbContextFactory.Create();
            var project = new Project
            {
                Name = "Test Project",
                UserId = "test-user-1"
            };

            context.Projects.Add(project);
            await context.SaveChangesAsync();
            var task = new TaskItem
            {
                Title = "Test task",
                CreatedAt = DateTime.UtcNow,
                IsDeleted = true,
                ProjectId = project.Id,
                Project = project
            };

            context.Tasks.Add(task);
            await context.SaveChangesAsync();
            var userId = "test-user-1";

            var service = new TaskService(context);
            // Act
            var result = await service.GetTaskByIdAsync(task.Id, userId);
            // Assert
            Assert.Null(result);
        }
        [Fact]
        public async Task CreateTaskAsync_ValidData_ReturnsCreatedTask()
        {
            // Arrange
            await using var context = TestDbContextFactory.Create();
            var project = new Project
            {
                Name = "New Project",
                Description = "Some Description for testing",
                UserId = "test-user-1"
            };
            context.Projects.Add(project);
            await context.SaveChangesAsync();

            var taskDto = new CreateTaskDTO
            {
                Title = "Test task",
                Description = "Test description",
                ProjectId = project.Id,

            };
            var userId = "test-user-1";

            var service = new TaskService(context);
            // Act
            var result = await service.CreateTaskAsync(taskDto, userId);
            // Assert
            Assert.NotNull(result);
            Assert.Equal(taskDto.Title, result.Title);
            Assert.Equal(taskDto.Description, result.Description);
            Assert.Equal(project.Id, result.ProjectId);
            Assert.Equal(project.Name, result.ProjectName);
            Assert.Equal(TaskStatus.Open, result.Status);
            Assert.Equal(TaskPriority.Medium, result.Priority);
            Assert.NotEqual(default(DateTime), result.CreatedAt);

            var savedTask = await context.Tasks.FindAsync(result.Id);
            Assert.NotNull(savedTask);
        }
        [Fact]
        public async Task GetTaskByIdAsync_OtherUsersTask_ReturnsNull()
        {
            // Arrange
            await using var context = TestDbContextFactory.Create();

            var project = new Project
            {
                Name = "User A Project",
                UserId = "user-A"
            };

            context.Projects.Add(project);
            await context.SaveChangesAsync();

            var task = new TaskItem
            {
                Title = "User A Task",
                CreatedAt = DateTime.UtcNow,
                ProjectId = project.Id,
                Project = project
            };

            context.Tasks.Add(task);
            await context.SaveChangesAsync();

            var service = new TaskService(context);

            // Act
            var result = await service.GetTaskByIdAsync(task.Id, "user-B");

            // Assert
            Assert.Null(result);
        }
    }
}