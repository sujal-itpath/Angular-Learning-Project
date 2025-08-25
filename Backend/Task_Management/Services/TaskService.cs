using Microsoft.EntityFrameworkCore;
using Task_Management.Data;
using Task_Management.Dtos;
using Task_Management.EntityModel;
using Task_Management.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    // Get tasks based on role
    public async Task<List<TaskDto>> GetTasksAsync(int loggedInUserId, string role)
    {
        IQueryable<TaskEntity> query = _context.Tasks
            .Include(t => t.Status)
            .Include(t => t.User)
            .Where(t => !t.IsDelete);

        if (role == "Admin")
        {
            // Admin only sees tasks he created for others
            query = query.Where(t => t.CreatedBy == loggedInUserId && t.UserId != loggedInUserId);
        }
        else
        {
            // User sees:
            // 1. Tasks assigned to him by admin
            // 2. Tasks he created for himself
            query = query.Where(t =>
                (t.UserId == loggedInUserId && t.CreatedBy != loggedInUserId) || // assigned by admin
                (t.UserId == loggedInUserId && t.CreatedBy == loggedInUserId)    // created by self
            );
        }

        return await query.Select(t => new TaskDto
        {
            Id = t.Id,
            TaskName = t.TaskName,
            Description = t.Description,
            StartDate = t.StartDate,
            EndDate = t.EndDate,
            StatusId = t.StatusId,
            UserId = t.UserId,
            CreatedByAdmin = t.CreatedBy != t.UserId
        }).ToListAsync();
    }


    // Create task
    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, int loggedInUserId, string role)
    {
        var task = new TaskEntity
        {
            TaskName = dto.TaskName,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            StatusId = dto.StatusId,
            CreateDate = DateTime.UtcNow,
            CreatedBy = loggedInUserId,
            IsDelete = false
        };

        if (role == "Admin")
        {
            if (!dto.UserId.HasValue)
                throw new Exception("Admin must assign task to a user.");

            task.UserId = dto.UserId.Value; // assign to someone
        }
        else
        {
            // User: force self-assignment
            task.UserId = loggedInUserId;
        }

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return new TaskDto
        {
            Id = task.Id,
            TaskName = task.TaskName,
            Description = task.Description,
            StartDate = task.StartDate,
            EndDate = task.EndDate,
            StatusId = task.StatusId,
            UserId = task.UserId,
            CreatedByAdmin = task.CreatedBy != task.UserId
        };
    }

    // Update task
    public async Task<TaskDto> UpdateTaskAsync(UpdateTaskDto dto, int loggedInUserId, string role)
    {
        var task = await _context.Tasks.FindAsync(dto.Id);

        if (task == null || task.IsDelete)
            throw new Exception("Task not found.");

        // Permission check
        if (role == "Admin")
        {
            if (task.CreatedBy != loggedInUserId)
                throw new Exception("You can only edit tasks you created.");
        }
        else
        {
            if (!(task.UserId == loggedInUserId && task.CreatedBy == loggedInUserId))
                throw new Exception("You can only edit your own tasks.");
        }

        task.TaskName = dto.TaskName;
        task.Description = dto.Description;
        task.StartDate = dto.StartDate;
        task.EndDate = dto.EndDate;
        task.StatusId = dto.StatusId;
        task.ModifyBy = loggedInUserId;
        task.ModifyDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new TaskDto
        {
            Id = task.Id,
            TaskName = task.TaskName,
            Description = task.Description,
            StartDate = task.StartDate,
            EndDate = task.EndDate,
            StatusId = task.StatusId,
            UserId = task.UserId,
            CreatedByAdmin = task.CreatedBy != task.UserId
        };
    }

    // Delete task (soft delete)
    public async Task DeleteTaskAsync(int id, int loggedInUserId, string role)
    {
        var task = await _context.Tasks.FindAsync(id);

        if (task == null || task.IsDelete)
            throw new Exception("Task not found.");

        // Permission check
        if (role == "Admin")
        {
            if (task.CreatedBy != loggedInUserId)
                throw new Exception("You can only delete tasks you created.");
        }
        else
        {
            if (!(task.UserId == loggedInUserId && task.CreatedBy == loggedInUserId))
                throw new Exception("You can only delete your own tasks.");
        }

        task.IsDelete = true;
        await _context.SaveChangesAsync();
    }
}
