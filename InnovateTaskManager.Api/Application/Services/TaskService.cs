using Api.Application.Interfaces;
using Api.Data;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Domain.Exceptions;
using Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _tasks;
        private readonly AppDbContext _dbContext;

        public TaskService(ITaskRepository tasks, AppDbContext dbContext)
        {
            _tasks = tasks;
            _dbContext = dbContext;
        }

        public async Task<List<TaskResponse>> GetMyTasks(int userId)
        {
            List<TaskItem> tasks = await _tasks.GetByOwnerUserId(userId);
            List<TaskResponse> result = new List<TaskResponse>();

            foreach (TaskItem task in tasks)
            {
                TaskResponse response = await MapToResponse(task);
                result.Add(response);
            }

            return result;
        }

        public async Task<TaskResponse> Create(int userId, CreateTaskRequest request)
        {
            ValidateTitle(request.Title);
            ValidatePriorityId(request.PriorityId);
            ValidateProcessId(request.ProcessId);

            await EnsurePriorityExists(request.PriorityId);
            await EnsureProcessExistsAndAccessible(userId, request.ProcessId);

            TaskItem task = new TaskItem();
            task.OwnerUserId = userId;
            task.Title = request.Title.Trim();
            task.Description = NormalizeText(request.Description);
            task.Status = TaskItemStatus.New;
            task.PriorityId = request.PriorityId;
            task.ProcessId = request.ProcessId;

            await _tasks.Add(task);
            await _tasks.SaveChanges();

            TaskItem? createdTask = await _tasks.GetById(task.Id);
            if (createdTask == null)
            {
                throw new NotFoundException("Created task not found");
            }

            TaskResponse response = await MapToResponse(createdTask);
            return response;
        }

        public async Task<TaskResponse> GetById(int userId, int id)
        {
            TaskItem? task = await _tasks.GetById(id);
            if (task == null)
            {
                throw new NotFoundException("Task not found");
            }

            if (task.OwnerUserId != userId)
            {
                throw new ForbiddenException("You do not have access to this task");
            }

            TaskResponse response = await MapToResponse(task);
            return response;
        }

        public async Task Update(int userId, int id, UpdateTaskRequest request)
        {
            ValidateTitle(request.Title);
            ValidatePriorityId(request.PriorityId);
            ValidateProcessId(request.ProcessId);

            await EnsurePriorityExists(request.PriorityId);
            await EnsureProcessExistsAndAccessible(userId, request.ProcessId);

            TaskItem? task = await _tasks.GetById(id);
            if (task == null)
            {
                throw new NotFoundException("Task not found");
            }

            if (task.OwnerUserId != userId)
            {
                throw new ForbiddenException("You do not have access to this task");
            }

            task.Title = request.Title.Trim();
            task.Description = NormalizeText(request.Description);
            task.PriorityId = request.PriorityId;
            task.ProcessId = request.ProcessId;

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                TaskItemStatus parsedStatus;
                bool parsed = Enum.TryParse<TaskItemStatus>(request.Status, true, out parsedStatus);

                if (!parsed)
                {
                    throw new ValidationException("Invalid status");
                }

                task.Status = parsedStatus;
            }

            await _tasks.SaveChanges();
        }

        public async Task Delete(int userId, int id)
        {
            TaskItem? task = await _tasks.GetById(id);
            if (task == null)
            {
                throw new NotFoundException("Task not found");
            }

            if (task.OwnerUserId != userId)
            {
                throw new ForbiddenException("You do not have access to this task");
            }

            _tasks.Remove(task);
            await _tasks.SaveChanges();
        }

        private static void ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ValidationException("Title is required");
            }
        }

        private static void ValidatePriorityId(int? priorityId)
        {
            if (priorityId.HasValue && priorityId.Value <= 0)
            {
                throw new ValidationException("PriorityId must be greater than 0");
            }
        }

        private static void ValidateProcessId(int? processId)
        {
            if (processId.HasValue && processId.Value <= 0)
            {
                throw new ValidationException("ProcessId must be greater than 0");
            }
        }

        private async Task EnsurePriorityExists(int? priorityId)
        {
            if (!priorityId.HasValue)
            {
                return;
            }

            bool exists = await _dbContext.Priorities.AnyAsync(priority => priority.Id == priorityId.Value);
            if (!exists)
            {
                throw new ValidationException("Priority not found");
            }
        }

        private async Task EnsureProcessExistsAndAccessible(int userId, int? processId)
        {
            if (!processId.HasValue)
            {
                return;
            }

            ProcessItem? process = await _dbContext.Processes.FirstOrDefaultAsync(x => x.Id == processId.Value);
            if (process == null)
            {
                throw new ValidationException("Process not found");
            }

            if (process.OwnerUserId != userId)
            {
                throw new ForbiddenException("You do not have access to this process");
            }
        }

        private static string? NormalizeText(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return value.Trim();
        }

        private async Task<TaskResponse> MapToResponse(TaskItem task)
        {
            string? processName = null;

            if (task.ProcessId.HasValue)
            {
                ProcessItem? process = await _dbContext.Processes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == task.ProcessId.Value);

                if (process != null)
                {
                    processName = process.Name;
                }
            }

            TaskResponse response = new TaskResponse();
            response.Id = task.Id;
            response.Title = task.Title;
            response.Description = task.Description;
            response.Status = task.Status.ToString();
            response.PriorityId = task.PriorityId;
            response.PriorityName = task.Priority != null ? task.Priority.Name : null;
            response.ProcessId = task.ProcessId;
            response.ProcessName = processName;

            return response;
        }
    }
}