using APIprac.DTOs;
using APIprac.Models;

namespace APIprac.Interfaces
{
    public interface ICommentRepository
    {
        Task<IEnumerable<CommentDto>> GetCommentsByTaskAsync(int taskId);
        Task<CommentDto?> GetByIdAsync(int id);
        Task<CommentDto> CreateAsync(int taskId, int authorId, CreateCommentDto commentDto);
        Task<CommentDto?> UpdateAsync(int id, UpdateCommentDto commentDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}