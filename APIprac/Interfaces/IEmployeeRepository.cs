using APIprac.DTOs;
using APIprac.Models;

namespace APIprac.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto?> GetByIdAsync(int id);
        Task<EmployeeDto?> UpdateAsync(int id, UpdateEmployeeDto employeeDto);
        Task<bool> DeactivateAsync(int id);
        Task<IEnumerable<TaskDto>> GetEmployeeTasksAsync(int employeeId);
        Task<bool> ExistsAsync(int id);
    }
}