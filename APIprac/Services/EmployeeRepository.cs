using Microsoft.EntityFrameworkCore;
using APIprac.Data;
using APIprac.DTOs;
using APIprac.Interfaces;
using APIprac.Models;

namespace APIprac.Services
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
        {
            return await _context.Employees
                .Where(e => e.IsActive)
                .Include(e => e.Role)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Phone = e.Phone,
                    Position = e.Position,
                    Role = e.Role.Name,
                    RoleId = e.RoleId,
                    IsActive = e.IsActive,
                    CreatedAt = e.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Role)
                .FirstOrDefaultAsync(e => e.Id == id && e.IsActive);

            if (employee == null) return null;

            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Phone = employee.Phone,
                Position = employee.Position,
                Role = employee.Role.Name,
                RoleId = employee.RoleId,
                IsActive = employee.IsActive,
                CreatedAt = employee.CreatedAt
            };
        }

        public async Task<EmployeeDto?> UpdateAsync(int id, UpdateEmployeeDto employeeDto)
        {
            var employee = await _context.Employees
                .Include(e => e.Role)
                .FirstOrDefaultAsync(e => e.Id == id && e.IsActive);

            if (employee == null) return null;

            if (!string.IsNullOrEmpty(employeeDto.FirstName))
                employee.FirstName = employeeDto.FirstName;

            if (!string.IsNullOrEmpty(employeeDto.LastName))
                employee.LastName = employeeDto.LastName;

            if (!string.IsNullOrEmpty(employeeDto.Position))
                employee.Position = employeeDto.Position;

            if (!string.IsNullOrEmpty(employeeDto.Phone))
                employee.Phone = employeeDto.Phone;

            if (employeeDto.RoleId.HasValue)
                employee.RoleId = employeeDto.RoleId.Value;

            if (employeeDto.IsActive.HasValue)
                employee.IsActive = employeeDto.IsActive.Value;

            employee.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Phone = employee.Phone,
                Position = employee.Position,
                Role = employee.Role.Name,
                RoleId = employee.RoleId,
                IsActive = employee.IsActive,
                CreatedAt = employee.CreatedAt
            };
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null || !employee.IsActive) return false;

            employee.IsActive = false;
            employee.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TaskDto>> GetEmployeeTasksAsync(int employeeId)
        {
            return await _context.Tasks
                .Where(t => t.AssignedToId == employeeId)
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Select(t => new TaskDto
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
                })
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Employees.AnyAsync(e => e.Id == id && e.IsActive);
        }
    }
}