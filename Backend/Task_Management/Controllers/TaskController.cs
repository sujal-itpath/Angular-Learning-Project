using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Task_Management.Dtos;
using Task_Management.Services;

namespace Task_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // Helper: get logged-in user ID and role from JWT
        private (int userId, string role) GetLoggedInUser()
        {
            var claimsIdentity = User.Identity as ClaimsIdentity;

            var idClaim = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var roleClaim = claimsIdentity?.FindFirst(ClaimTypes.Role)?.Value;

            return (idClaim != null ? int.Parse(idClaim) : 0, roleClaim ?? "User");
        }

        // GET all tasks (Admin: tasks created by admin, User: own tasks)
        [HttpGet("all")]
        [Authorize]
        public async Task<IActionResult> GetTasks()
        {
            var (userId, role) = GetLoggedInUser();
            var tasks = await _taskService.GetTasksAsync(userId, role);
            return Ok(tasks);
        }

        // CREATE task
        [HttpPost("create")]
        [Authorize]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto)
        {
            var (userId, role) = GetLoggedInUser();
            try
            {
                var task = await _taskService.CreateTaskAsync(dto, userId, role);
                return Ok(task);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // UPDATE task
        [HttpPut("edit/{id}")]
        [Authorize]
        public async Task<IActionResult> EditTask(int id, [FromBody] UpdateTaskDto dto)
        {
            var (userId, role) = GetLoggedInUser();
            dto.Id = id;
            try
            {
                var task = await _taskService.UpdateTaskAsync(dto, userId, role);
                return Ok(task);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE task
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var (userId, role) = GetLoggedInUser();
            try
            {
                await _taskService.DeleteTaskAsync(id, userId, role);
                return Ok(new { message = "Task deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
