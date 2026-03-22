using Api.Application.Interfaces;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Domain.Exceptions;
using Api.Dtos;

namespace Api.Application.Services;

public class ProcessService : IProcessService
{
    private readonly IProcessRepository _processes;
    private readonly IUserRepository _users;

    public ProcessService(
        IProcessRepository processes,
        IUserRepository users)
    {
        _processes = processes;
        _users = users;
    }

    public async Task<List<ProcessResponse>> GetMyProcesses(int userId)
    {
        User currentUser = await GetCurrentUser(userId);
        List<ProcessItem> processes = await _processes.GetAllWithTasksAndDetails();

        return processes
            .Select(x => MapToResponse(x, currentUser))
            .ToList();
    }

    public async Task<ProcessResponse> Create(int userId, CreateProcessRequest request)
    {
        User currentUser = await GetCurrentUser(userId);
        EnsureAdminOnly(currentUser);

        string name = NormalizeRequiredName(request.Name);
        string? description = NormalizeOptionalText(request.Description);

        bool exists = await _processes.NameExists(name, null);
        if (exists)
            throw new ValidationException("Process with this name already exists.");

        ProcessItem process = new()
        {
            OwnerUserId = currentUser.Id,
            Name = name,
            Description = description,
            CreatedAt = DateTime.UtcNow
        };

        await _processes.Add(process);
        await _processes.SaveChanges();

        ProcessItem? created = await _processes.GetByIdWithTasksAndDetails(process.Id);
        if (created is null)
            throw new NotFoundException("Created process not found.");

        return MapToResponse(created, currentUser);
    }

    public async Task<ProcessResponse> GetById(int userId, int id)
    {
        User currentUser = await GetCurrentUser(userId);

        ProcessItem? process = await _processes.GetByIdWithTasksAndDetails(id);
        if (process is null)
            throw new NotFoundException("Process not found.");

        return MapToResponse(process, currentUser);
    }

    public async Task Update(int userId, int id, UpdateProcessRequest request)
    {
        User currentUser = await GetCurrentUser(userId);
        EnsureAdminOnly(currentUser);

        ProcessItem? process = await _processes.GetById(id);
        if (process is null)
            throw new NotFoundException("Process not found.");

        string name = NormalizeRequiredName(request.Name);
        string? description = NormalizeOptionalText(request.Description);

        bool exists = await _processes.NameExists(name, id);
        if (exists)
            throw new ValidationException("Process with this name already exists.");

        process.Name = name;
        process.Description = description;
        process.UpdatedAt = DateTime.UtcNow;

        await _processes.SaveChanges();
    }

    public async Task Delete(int userId, int id)
    {
        User currentUser = await GetCurrentUser(userId);
        EnsureAdminOnly(currentUser);

        ProcessItem? process = await _processes.GetById(id);
        if (process is null)
            throw new NotFoundException("Process not found.");

        _processes.Remove(process);
        await _processes.SaveChanges();
    }

    private async Task<User> GetCurrentUser(int userId)
    {
        User? user = await _users.GetById(userId);
        if (user is null)
            throw new UnauthorizedAccessException();

        return user;
    }

    private static void EnsureAdminOnly(User currentUser)
    {
        if (currentUser.Role != UserRoles.Admin)
            throw new ForbiddenException("Only admin can manage processes.");
    }

    private static string NormalizeRequiredName(string? value)
    {
        string result = value?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(result))
            throw new ValidationException("Process name is required.");

        return result;
    }

    private static string? NormalizeOptionalText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return value.Trim();
    }

    private static ProcessResponse MapToResponse(ProcessItem process, User currentUser)
    {
        IEnumerable<TaskItem> tasks = process.Tasks.OrderByDescending(x => x.Id);

        if (currentUser.Role == UserRoles.Worker)
        {
            tasks = tasks.Where(x => x.AssignedToUserId == currentUser.Id);
        }

        return new ProcessResponse
        {
            Id = process.Id,
            Name = process.Name,
            Description = process.Description,
            CreatedAt = process.CreatedAt,
            UpdatedAt = process.UpdatedAt,
            Tasks = tasks.Select(x => new ProcessTaskResponse
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Status = x.Status.ToString(),
                PriorityId = x.PriorityId,
                PriorityName = x.Priority?.Name,
                ProcessId = x.ProcessId,
                AssignedToUserId = x.AssignedToUserId,
                AssignedToUserName = x.AssignedToUser.UserName,
                CreatedByUserId = x.CreatedByUserId,
                CreatedByUserName = x.CreatedByUser.UserName,
                CreatedAt = x.CreatedAt,
                DueDate = x.DueDate,
                CompletedAt = x.CompletedAt
            }).ToList()
        };
    }
}