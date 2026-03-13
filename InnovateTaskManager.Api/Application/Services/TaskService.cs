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
                TaskResponse response = MapToResponse(task);
                result.Add(response);
            }

            return result;
        }

        public async Task<TaskResponse> Create(int userId, CreateTaskRequest request)
        {
            ValidateTitle(request.Title);
            ValidatePriorityId(request.PriorityId);
            await EnsurePriorityExists(request.PriorityId);

            TaskItem task = new TaskItem();
            task.OwnerUserId = userId;
            task.Title = request.Title.Trim();
            task.Description = NormalizeText(request.Description);
            task.Status = TaskItemStatus.New;
            task.PriorityId = request.PriorityId;

            await _tasks.Add(task);
            await _tasks.SaveChanges();

            TaskItem? createdTask = await _tasks.GetById(task.Id);
            if (createdTask == null)
            {
                throw new NotFoundException("Created task not found");
            }

            TaskResponse response = MapToResponse(createdTask);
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

            TaskResponse response = MapToResponse(task);
            return response;
        }

        public async Task Update(int userId, int id, UpdateTaskRequest request)
        {
            ValidateTitle(request.Title);
            ValidatePriorityId(request.PriorityId);
            await EnsurePriorityExists(request.PriorityId);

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

        private static string? NormalizeText(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return value.Trim();
        }

        private static TaskResponse MapToResponse(TaskItem task)
        {
            TaskResponse response = new TaskResponse();
            response.Id = task.Id;
            response.Title = task.Title;
            response.Description = task.Description;
            response.Status = task.Status.ToString();
            response.PriorityId = task.PriorityId;
            response.PriorityName = task.Priority != null ? task.Priority.Name : null;

            return response;
        }
    }
}