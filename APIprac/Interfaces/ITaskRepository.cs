using APIprac.Models;
using APIprac.DTOs;

namespace APIprac.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskDto>> GetAllAsync(TaskQueryParams queryParams);
        Task<TaskDto?> GetByIdAsync(int id);
        Task<TaskDto> CreateAsync(CreateTaskDto taskDto);
        Task<TaskDto?> UpdateAsync(int id, UpdateTaskDto taskDto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<TaskDto>> GetTasksByProjectAsync(int projectId);
        Task<IEnumerable<TaskDto>> GetTasksByEmployeeAsync(int employeeId);
        Task<IEnumerable<TaskDto>> SearchTasksAsync(string query);
    }
}