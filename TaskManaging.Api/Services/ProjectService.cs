using Microsoft.EntityFrameworkCore;
using TaskManaging.Api.Data;
using TaskManaging.Api.DTOs;
using TaskManaging.Api.Models;
using TaskManaging.Api.Services.Interfaces;

namespace TaskManaging.Api.Services
{
    public class ProjectService : IProjectService
    {
        private readonly TaskDbContext _context;
        public ProjectService(TaskDbContext context)
        {
            _context = context; 
        }
        public async Task<List<Project>> GetProjects(string userId)
        {
            var projects = await _context.Projects.Where(p => !p.IsDeleted && p.UserId == userId).ToListAsync();
            return projects;
        }
        public async Task<Project?> GetProject(int id, string userId)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId && !p.IsDeleted);
            return project;
        }
        
        public async Task<Project> CreateProject(CreateProjectDTO dto, string userId)
        {
            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow,
                UserId = userId
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project;
        }
        public async Task<Project?> UpdateProject(int id, UpdateProjectDTO dto, string userId)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId && !p.IsDeleted);
            if(project == null)
            {
                return null;
            }
            if (dto.Description != null)
            {
                project.Description = dto.Description;
            }
            if (dto.Name != null)
            {
                project.Name = dto.Name;
            }
            project.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return project;
        }
        public async Task<bool> DeleteProject(int id, string userId)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId && !p.IsDeleted);

            if (project == null)
            {
                return false;
            }

            project.IsDeleted = true;
            project.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

    }
}
