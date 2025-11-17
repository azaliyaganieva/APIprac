using Microsoft.EntityFrameworkCore;
using APIprac.Data;
using APIprac.Models;
using APIprac.Interfaces;
using APIprac.DTOs;

namespace APIprac.Services
{
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext _context;

        public CommentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CommentDto>> GetCommentsByTaskAsync(int taskId)
        {
            return await _context.Comments
                .Where(c => c.TaskId == taskId)
                .Include(c => c.Author)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new CommentDto
                {
                    Id = c.Id,
                    Content = c.Content,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    TaskId = c.TaskId,
                    AuthorId = c.AuthorId,
                    AuthorName = $"{c.Author.FirstName} {c.Author.LastName}"
                })
                .ToListAsync();
        }

        public async Task<CommentDto?> GetByIdAsync(int id)
        {
            var comment = await _context.Comments
                .Include(c => c.Author)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null) return null;

            return new CommentDto
            {
                Id = comment.Id,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = comment.UpdatedAt,
                TaskId = comment.TaskId,
                AuthorId = comment.AuthorId,
                AuthorName = $"{comment.Author.FirstName} {comment.Author.LastName}"
            };
        }

        public async Task<CommentDto> CreateAsync(int taskId, int authorId, CreateCommentDto commentDto)
        {
            var comment = new Comment
            {
                Content = commentDto.Content,
                TaskId = taskId,
                AuthorId = authorId
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            // Reload with author data
            await _context.Entry(comment)
                .Reference(c => c.Author)
                .LoadAsync();

            return new CommentDto
            {
                Id = comment.Id,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = comment.UpdatedAt,
                TaskId = comment.TaskId,
                AuthorId = comment.AuthorId,
                AuthorName = $"{comment.Author.FirstName} {comment.Author.LastName}"
            };
        }

        public async Task<CommentDto?> UpdateAsync(int id, UpdateCommentDto commentDto)
        {
            var comment = await _context.Comments
                .Include(c => c.Author)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null) return null;

            comment.Content = commentDto.Content;
            comment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new CommentDto
            {
                Id = comment.Id,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = comment.UpdatedAt,
                TaskId = comment.TaskId,
                AuthorId = comment.AuthorId,
                AuthorName = $"{comment.Author.FirstName} {comment.Author.LastName}"
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null) return false;

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Comments.AnyAsync(c => c.Id == id);
        }
    }
}