using Microsoft.AspNetCore.Mvc;
using APIprac.DTOs;
using APIprac.Interfaces;

namespace APIprac.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentRepository _commentRepository;

        public CommentsController(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        [HttpGet("tasks/{taskId}")]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetTaskComments(int taskId)
        {
            var comments = await _commentRepository.GetCommentsByTaskAsync(taskId);
            return Ok(comments);
        }

        [HttpPost("tasks/{taskId}")]
        public async Task<ActionResult<CommentDto>> CreateComment(int taskId, CreateCommentDto createDto)
        {
            // In real app, get authorId from JWT token
            var authorId = 1; // Temporary - should come from authenticated user

            var comment = await _commentRepository.CreateAsync(taskId, authorId, createDto);
            return CreatedAtAction(nameof(GetTaskComments), new { taskId = taskId }, comment);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CommentDto>> UpdateComment(int id, UpdateCommentDto updateDto)
        {
            // In real app, check if current user is author
            var comment = await _commentRepository.UpdateAsync(id, updateDto);
            if (comment == null)
                return NotFound(new { message = "Comment not found" });

            return Ok(comment);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteComment(int id)
        {
            // In real app, check if current user is author or admin
            var result = await _commentRepository.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "Comment not found" });

            return NoContent();
        }
    }
}