using APIprac.DTOs;

namespace APIprac.Interfaces
{
    public interface IRoleRepository
    {
        Task<IEnumerable<RoleDto>> GetAllAsync();
        Task<RoleDto?> GetByIdAsync(int id);
    }
}