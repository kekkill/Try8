using Api.Application.Interfaces;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Domain.Exceptions;
using Api.Dtos;

namespace Api.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _tasks;
    private readonly IProcessRepository _processes;
    private readonly IPriorityRepository _priorities;
    private readonly IUserRepository _users;

    public TaskService(
        ITaskRepository tasks,
        IProcessRepository processes,
        IPriorityRepository priorities,
        IUserRepository users)
    {
        _tasks = tasks;
        _processes = processes;
        _priorities = priorities;
        _users = users;
    }

    public async Task<List<TaskResponse>> GetMyTasks(int userId)
    {
        User currentUser = await GetCurrentUser(userId);

        List<TaskItem> tasks = CanManageAllTasks(currentUser.Role)
            ? await _tasks.GetAllWithDetails()
            : await _tasks.GetAssignedToUserWithDetails(userId);

        return tasks.Select(MapToResponse).ToList();
    }

    public async Task<TaskResponse> Create(int userId, CreateTaskRequest request)
    {
        User currentUser = await GetCurrentUser(userId);

        string title = NormalizeRequiredTitle(request.Title);
        string? description = NormalizeOptionalText(request.Description);
        int assignedToUserId = request.AssignedToUserId ?? userId;

        ValidateOptionalPositiveId(request.PriorityId, "PriorityId");
        ValidateOptionalPositiveId(request.ProcessId, "ProcessId");

        await EnsurePriorityExists(request.PriorityId);
        await EnsureProcessExists(request.ProcessId);
        await EnsureAssignedUserAllowed(currentUser, assignedToUserId);

        TaskItem task = new()
        {
            Title = title,
            Description = description,
            Status = TaskItemStatus.New,
            PriorityId = request.PriorityId,
            ProcessId = request.ProcessId,
            AssignedToUserId = assignedToUserId,
            CreatedByUserId = currentUser.Id,
            DueDate = request.DueDate
        };

        await _tasks.Add(task);
        await _tasks.SaveChanges();

        TaskItem? createdTask = await _tasks.GetByIdWithDetails(task.Id);
        if (createdTask is null)
            throw new NotFoundException("Created task not found.");

        return MapToResponse(createdTask);
    }

    public async Task<TaskResponse> GetById(int userId, int id)
    {
        User currentUser = await GetCurrentUser(userId);

        TaskItem? task = await _tasks.GetByIdWithDetails(id);
        if (task is null)
            throw new NotFoundException("Task not found.");

        EnsureTaskVisible(currentUser, task);

        return MapToResponse(task);
    }

    public async Task Update(int userId, int id, UpdateTaskRequest request)
    {
        User currentUser = await GetCurrentUser(userId);

        TaskItem? task = await _tasks.GetByIdWithDetails(id);
        if (task is null)
            throw new NotFoundException("Task not found.");

        EnsureTaskVisible(currentUser, task);

        string title = NormalizeRequiredTitle(request.Title);
        string? description = NormalizeOptionalText(request.Description);

        ValidateOptionalPositiveId(request.PriorityId, "PriorityId");
        ValidateOptionalPositiveId(request.ProcessId, "ProcessId");

        await EnsurePriorityExists(request.PriorityId);
        await EnsureProcessExists(request.ProcessId);

        int assignedToUserId = request.AssignedToUserId ?? task.AssignedToUserId;
        await EnsureAssignedUserAllowed(currentUser, assignedToUserId);

        task.Title = title;
        task.Description = description;
        task.PriorityId = request.PriorityId;
        task.ProcessId = request.ProcessId;
        task.AssignedToUserId = assignedToUserId;
        task.DueDate = request.DueDate;

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            bool parsed = Enum.TryParse(request.Status, true, out TaskItemStatus parsedStatus);
            if (!parsed)
                throw new ValidationException("Invalid status.");

            task.Status = parsedStatus;
        }

        if (task.Status == TaskItemStatus.Done)
        {
            task.CompletedAt ??= DateTime.UtcNow;
        }
        else
        {
            task.CompletedAt = null;
        }

        await _tasks.SaveChanges();
    }

    public async Task Delete(int userId, int id)
    {
        User currentUser = await GetCurrentUser(userId);

        TaskItem? task = await _tasks.GetByIdWithDetails(id);
        if (task is null)
            throw new NotFoundException("Task not found.");

        EnsureTaskVisible(currentUser, task);

        _tasks.Remove(task);
        await _tasks.SaveChanges();
    }

    private async Task<User> GetCurrentUser(int userId)
    {
        User? user = await _users.GetById(userId);
        if (user is null)
            throw new UnauthorizedAccessException();

        return user;
    }

    private static bool CanManageAllTasks(string role)
    {
        return role == UserRoles.Admin || role == UserRoles.Manager;
    }

    private static void EnsureTaskVisible(User currentUser, TaskItem task)
    {
        if (CanManageAllTasks(currentUser.Role))
            return;

        if (task.AssignedToUserId == currentUser.Id)
            return;

        throw new ForbiddenException("You do not have access to this task.");
    }

    private async Task EnsureAssignedUserAllowed(User currentUser, int assignedToUserId)
    {
        if (currentUser.Role == UserRoles.Worker && assignedToUserId != currentUser.Id)
            throw new ForbiddenException("Worker can assign tasks only to themselves.");

        User? assignedUser = await _users.GetById(assignedToUserId);
        if (assignedUser is null)
            throw new ValidationException("Assigned user not found.");
    }

    private async Task EnsurePriorityExists(int? priorityId)
    {
        if (!priorityId.HasValue)
            return;

        bool exists = await _priorities.Exists(priorityId.Value);
        if (!exists)
            throw new ValidationException("Priority not found.");
    }

    private async Task EnsureProcessExists(int? processId)
    {
        if (!processId.HasValue)
            return;

        bool exists = await _processes.Exists(processId.Value);
        if (!exists)
            throw new ValidationException("Process not found.");
    }

    private static string NormalizeRequiredTitle(string? value)
    {
        string result = value?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(result))
            throw new ValidationException("Title is required.");

        return result;
    }

    private static string? NormalizeOptionalText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return value.Trim();
    }

    private static void ValidateOptionalPositiveId(int? value, string fieldName)
    {
        if (value.HasValue && value.Value <= 0)
            throw new ValidationException($"{fieldName} must be greater than 0.");
    }

    private static TaskResponse MapToResponse(TaskItem task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status.ToString(),
            PriorityId = task.PriorityId,
            PriorityName = task.Priority?.Name,
            ProcessId = task.ProcessId,
            ProcessName = task.Process?.Name,
            AssignedToUserId = task.AssignedToUserId,
            AssignedToUserName = task.AssignedToUser.UserName,
            CreatedByUserId = task.CreatedByUserId,
            CreatedByUserName = task.CreatedByUser.UserName,
            CreatedAt = task.CreatedAt,
            DueDate = task.DueDate,
            CompletedAt = task.CompletedAt
        };
    }
}