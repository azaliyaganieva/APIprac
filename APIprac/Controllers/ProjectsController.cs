using Microsoft.AspNetCore.Mvc;
using APIprac.Models;
using APIprac.DTOs;
using APIprac.Interfaces;

namespace APIprac.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectsController(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetProjects()
        {
            var projects = await _projectRepository.GetAllAsync();
            var projectDtos = projects.Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                StartDate = p.StartDate,
                Deadline = p.Deadline,
                Status = p.Status,
                CreatedAt = p.CreatedAt
            });

            return Ok(projectDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectDto>> GetProject(int id)
        {
            var project = await _projectRepository.GetByIdAsync(id);
            if (project == null)
                return NotFound(new { message = "Project not found" });

            var projectDto = new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                Deadline = project.Deadline,
                Status = project.Status,
                CreatedAt = project.CreatedAt
            };

            return Ok(projectDto);
        }

        [HttpPost]
        public async Task<ActionResult<ProjectDto>> CreateProject(CreateProjectDto createDto)
        {
            if (string.IsNullOrWhiteSpace(createDto.Name))
                return BadRequest(new { message = "Project name is required" });

            var project = new Project
            {
                Name = createDto.Name,
                Description = createDto.Description,
                StartDate = createDto.StartDate,
                Deadline = createDto.Deadline,
                Status = createDto.Status
            };

            var createdProject = await _projectRepository.CreateAsync(project);

            var projectDto = new ProjectDto
            {
                Id = createdProject.Id,
                Name = createdProject.Name,
                Description = createdProject.Description,
                StartDate = createdProject.StartDate,
                Deadline = createdProject.Deadline,
                Status = createdProject.Status,
                CreatedAt = createdProject.CreatedAt
            };

            return CreatedAtAction(nameof(GetProject), new { id = projectDto.Id }, projectDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProjectDto>> UpdateProject(int id, UpdateProjectDto updateDto)
        {
            var project = await _projectRepository.UpdateAsync(id, updateDto);
            if (project == null)
                return NotFound(new { message = "Project not found" });

            var projectDto = new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                Deadline = project.Deadline,
                Status = project.Status,
                CreatedAt = project.CreatedAt
            };

            return Ok(projectDto);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProject(int id)
        {
            var result = await _projectRepository.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "Project not found" });

            return NoContent();
        }

        [HttpGet("{id}/tasks")]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetProjectTasks(int id)
        {
            if (!await _projectRepository.ExistsAsync(id))
                return NotFound(new { message = "Project not found" });

            var tasks = await _projectRepository.GetProjectTasksAsync(id);
            var taskDtos = tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Priority = t.Priority,
                Status = t.Status,
                CreatedAt = t.CreatedAt,
                Deadline = t.Deadline,
                ProjectId = t.ProjectId,
                ProjectName = t.Project.Name,
                AssignedToId = t.AssignedToId,
                AssignedToName = t.AssignedTo != null ?
                    $"{t.AssignedTo.FirstName} {t.AssignedTo.LastName}" : null
            });

            return Ok(taskDtos);
        }

        [HttpGet("{id}/stats")]
        public async Task<ActionResult<ProjectStatsDto>> GetProjectStats(int id)
        {
            if (!await _projectRepository.ExistsAsync(id))
                return NotFound(new { message = "Project not found" });

            var stats = await _projectRepository.GetProjectStatsAsync(id);
            return Ok(stats);
        }
    }
}