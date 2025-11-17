using Microsoft.EntityFrameworkCore;
using APIprac.Data;
using APIprac.Models;
using APIprac.Interfaces;
using APIprac.DTOs;

namespace APIprac.Services
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ApplicationDbContext _context;

        public ProjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _context.Projects
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Project> CreateAsync(Project project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project;
        }

        public async Task<Project?> UpdateAsync(int id, UpdateProjectDto projectDto)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return null;

            if (!string.IsNullOrEmpty(projectDto.Name))
                project.Name = projectDto.Name;

            if (!string.IsNullOrEmpty(projectDto.Description))
                project.Description = projectDto.Description;

            if (projectDto.StartDate.HasValue)
                project.StartDate = projectDto.StartDate.Value;

            if (projectDto.Deadline.HasValue)
                project.Deadline = projectDto.Deadline;

            if (!string.IsNullOrEmpty(projectDto.Status))
                project.Status = projectDto.Status;

            project.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return project;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return false;

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProjectTask>> GetProjectTasksAsync(int projectId) // ИЗМЕНИТЬ на ProjectTask
        {
            return await _context.Tasks
                .Where(t => t.ProjectId == projectId)
                .Include(t => t.AssignedTo)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<ProjectStatsDto> GetProjectStatsAsync(int projectId)
        {
            var tasks = await _context.Tasks
                .Where(t => t.ProjectId == projectId)
                .ToListAsync();

            var totalTasks = tasks.Count;
            var completedTasks = tasks.Count(t => t.Status == "Completed");
            var overdueTasks = tasks.Count(t => t.Deadline.HasValue &&
                                              t.Deadline.Value < DateTime.UtcNow &&
                                              t.Status != "Completed");
            var inProgressTasks = tasks.Count(t => t.Status == "InProgress");
            var completionPercentage = totalTasks > 0 ? (double)completedTasks / totalTasks * 100 : 0;

            return new ProjectStatsDto
            {
                TotalTasks = totalTasks,
                CompletedTasks = completedTasks,
                OverdueTasks = overdueTasks,
                InProgressTasks = inProgressTasks,
                CompletionPercentage = Math.Round(completionPercentage, 2)
            };
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Projects.AnyAsync(p => p.Id == id);
        }
    }
}