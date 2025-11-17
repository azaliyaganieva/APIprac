using Microsoft.AspNetCore.Mvc;
using APIprac.DTOs;
using APIprac.Interfaces;

namespace APIprac.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _taskRepository;

        public TasksController(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasks([FromQuery] TaskQueryParams queryParams)
        {
            var tasks = await _taskRepository.GetAllAsync(queryParams);
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetTask(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
                return NotFound(new { message = "Task not found" });

            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<TaskDto>> CreateTask(CreateTaskDto createDto)
        {
            var task = await _taskRepository.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskDto>> UpdateTask(int id, UpdateTaskDto updateDto)
        {
            var task = await _taskRepository.UpdateAsync(id, updateDto);
            if (task == null)
                return NotFound(new { message = "Task not found" });

            return Ok(task);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTask(int id)
        {
            var result = await _taskRepository.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "Task not found" });

            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<TaskDto>>> SearchTasks([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(new { message = "Search query is required" });

            var tasks = await _taskRepository.SearchTasksAsync(query);
            return Ok(tasks);
        }
    }
}