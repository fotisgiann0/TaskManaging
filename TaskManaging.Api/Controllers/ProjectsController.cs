using Microsoft.AspNetCore.Mvc;
using TaskManaging.Api.DTOs;
using TaskManaging.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TaskManaging.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProjects()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Unauthorized();
            }

            var projects = await _projectService.GetProjects(userId);

            return Ok(projects);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProject(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Unauthorized();
            }
            var project = await _projectService.GetProject(id, userId);

            if (project == null)
            {
                return NotFound("Project not found");
            }

            return Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject(CreateProjectDTO dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Unauthorized();
            }
            var project = await _projectService.CreateProject(dto, userId);

            return CreatedAtAction(nameof(GetProject),new { id = project.Id },project);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateProject(int id, UpdateProjectDTO dto)
        {
            if (dto.Name != null && string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest("Project name cannot be empty.");
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Unauthorized();
            }
            var project = await _projectService.UpdateProject(id, dto, userId);

            if (project == null)
            {
                return NotFound("Project not found");
            }

            return Ok(project);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Unauthorized();
            }

            var project = await _projectService.DeleteProject(id, userId);

            if (!project)
            {
                return NotFound("Project not found");
            }

            return NoContent();
        }

    }
}
