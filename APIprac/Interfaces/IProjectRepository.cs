using APIprac.Models;
using APIprac.DTOs;

namespace APIprac.Interfaces
{
    public interface IProjectRepository
    {
        Task<IEnumerable<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(int id);
        Task<Project> CreateAsync(Project project);
        Task<Project?> UpdateAsync(int id, UpdateProjectDto projectDto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<ProjectTask>> GetProjectTasksAsync(int projectId);
        Task<ProjectStatsDto> GetProjectStatsAsync(int projectId);
        Task<bool> ExistsAsync(int id);
    }
}