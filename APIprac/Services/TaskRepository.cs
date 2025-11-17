using Microsoft.EntityFrameworkCore;
using APIprac.Data;
using APIprac.Models;
using APIprac.Interfaces;
using APIprac.DTOs;

namespace APIprac.Services
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskDto>> GetAllAsync(TaskQueryParams queryParams)
        {
            var query = _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .AsQueryable();

            if (!string.IsNullOrEmpty(queryParams.Status))
                query = query.Where(t => t.Status == queryParams.Status);

            if (!string.IsNullOrEmpty(queryParams.Priority))
                query = query.Where(t => t.Priority == queryParams.Priority);

            if (queryParams.AssigneeId.HasValue)
                query = query.Where(t => t.AssignedToId == queryParams.AssigneeId);

            if (queryParams.ProjectId.HasValue)
                query = query.Where(t => t.ProjectId == queryParams.ProjectId);

            var tasks = await query
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return tasks.Select(t => new TaskDto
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
        }

        public async Task<TaskDto?> GetByIdAsync(int id)
        {
            var task = await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return null;

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                Status = task.Status,
                CreatedAt = task.CreatedAt,
                Deadline = task.Deadline,
                ProjectId = task.ProjectId,
                ProjectName = task.Project.Name,
                AssignedToId = task.AssignedToId,
                AssignedToName = task.AssignedTo != null ?
                    $"{task.AssignedTo.FirstName} {task.AssignedTo.LastName}" : null
            };
        }

        public async Task<TaskDto> CreateAsync(CreateTaskDto taskDto)
        {
            var task = new ProjectTask
            {
                Title = taskDto.Title,
                Description = taskDto.Description,
                Priority = taskDto.Priority,
                Status = taskDto.Status,
                Deadline = taskDto.Deadline,
                ProjectId = taskDto.ProjectId,
                AssignedToId = taskDto.AssignedToId
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            await _context.Entry(task)
                .Reference(t => t.Project)
                .LoadAsync();

            await _context.Entry(task)
                .Reference(t => t.AssignedTo)
                .LoadAsync();

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                Status = task.Status,
                CreatedAt = task.CreatedAt,
                Deadline = task.Deadline,
                ProjectId = task.ProjectId,
                ProjectName = task.Project.Name,
                AssignedToId = task.AssignedToId,
                AssignedToName = task.AssignedTo != null ?
                    $"{task.AssignedTo.FirstName} {task.AssignedTo.LastName}" : null
            };
        }

        public async Task<TaskDto?> UpdateAsync(int id, UpdateTaskDto taskDto)
        {
            var task = await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return null;

            if (!string.IsNullOrEmpty(taskDto.Title))
                task.Title = taskDto.Title;

            if (!string.IsNullOrEmpty(taskDto.Description))
                task.Description = taskDto.Description;

            if (!string.IsNullOrEmpty(taskDto.Priority))
                task.Priority = taskDto.Priority;

            if (!string.IsNullOrEmpty(taskDto.Status))
                task.Status = taskDto.Status;

            if (taskDto.Deadline.HasValue)
                task.Deadline = taskDto.Deadline;

            if (taskDto.AssignedToId.HasValue)
                task.AssignedToId = taskDto.AssignedToId;

            task.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                Status = task.Status,
                CreatedAt = task.CreatedAt,
                Deadline = task.Deadline,
                ProjectId = task.ProjectId,
                ProjectName = task.Project.Name,
                AssignedToId = task.AssignedToId,
                AssignedToName = task.AssignedTo != null ?
                    $"{task.AssignedTo.FirstName} {task.AssignedTo.LastName}" : null
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TaskDto>> GetTasksByProjectAsync(int projectId)
        {
            var tasks = await _context.Tasks
                .Where(t => t.ProjectId == projectId)
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return tasks.Select(t => new TaskDto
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
        }

        public async Task<IEnumerable<TaskDto>> GetTasksByEmployeeAsync(int employeeId)
        {
            var tasks = await _context.Tasks
                .Where(t => t.AssignedToId == employeeId)
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return tasks.Select(t => new TaskDto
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
        }

        public async Task<IEnumerable<TaskDto>> SearchTasksAsync(string query)
        {
            var tasks = await _context.Tasks
                .Where(t => t.Title.Contains(query) ||
                           (t.Description != null && t.Description.Contains(query)))
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return tasks.Select(t => new TaskDto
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
        }
    }
}