using TaskManaging.Api.DTOs;
using TaskManaging.Api.Models;

namespace TaskManaging.Api.Services.Interfaces
{
    public interface IProjectService
    {
        Task<List<Project>> GetProjects(string userId);
        Task<Project?> GetProject(int id, string userId);
        Task<Project> CreateProject(CreateProjectDTO dto, string userId);
        Task<Project?> UpdateProject(int id, UpdateProjectDTO dto, string userId);
        Task<bool> DeleteProject(int id, string userId);

    }
}
