using Task_Management.Dtos;

namespace Task_Management.Services
{
    public interface ITaskService
    {
        Task<List<TaskDto>> GetTasksAsync(int loggedInUserId, string role);

        Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, int loggedInUserId, string role);

        Task<TaskDto> UpdateTaskAsync(UpdateTaskDto dto, int loggedInUserId, string role);

        Task DeleteTaskAsync(int id, int loggedInUserId, string role);
    }
}
