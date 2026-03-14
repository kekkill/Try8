using Api.Application.Interfaces;
using Api.Data;
using Api.Domain.Entities;
using Api.Domain.Exceptions;
using Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Services
{
    public class ProcessService : IProcessService
    {
        private readonly IProcessRepository _processes;
        private readonly AppDbContext _dbContext;

        public ProcessService(IProcessRepository processes, AppDbContext dbContext)
        {
            _processes = processes;
            _dbContext = dbContext;
        }

        public async Task<List<ProcessResponse>> GetMyProcesses(int userId)
        {
            List<ProcessItem> processes = await _processes.GetByOwnerUserId(userId);
            List<ProcessResponse> result = new List<ProcessResponse>();

            foreach (ProcessItem process in processes)
            {
                ProcessResponse response = await MapToResponse(process);
                result.Add(response);
            }

            return result;
        }

        public async Task<ProcessResponse> Create(int userId, CreateProcessRequest request)
        {
            string name = NormalizeRequiredName(request.Name);
            string? description = NormalizeOptionalText(request.Description);

            bool exists = await _processes.NameExists(userId, name, null);
            if (exists)
            {
                throw new ValidationException("Process with this name already exists.");
            }

            ProcessItem process = new ProcessItem();
            process.OwnerUserId = userId;
            process.Name = name;
            process.Description = description;
            process.CreatedAt = DateTime.UtcNow;
            process.UpdatedAt = null;

            await _processes.Add(process);
            await _processes.SaveChanges();

            ProcessResponse response = await MapToResponse(process);
            return response;
        }

        public async Task<ProcessResponse> GetById(int userId, int id)
        {
            ProcessItem? process = await _processes.GetById(id);
            if (process == null)
            {
                throw new NotFoundException("Process not found.");
            }

            if (process.OwnerUserId != userId)
            {
                throw new ForbiddenException("You do not have access to this process.");
            }

            ProcessResponse response = await MapToResponse(process);
            return response;
        }

        public async Task Update(int userId, int id, UpdateProcessRequest request)
        {
            string name = NormalizeRequiredName(request.Name);
            string? description = NormalizeOptionalText(request.Description);

            ProcessItem? process = await _processes.GetById(id);
            if (process == null)
            {
                throw new NotFoundException("Process not found.");
            }

            if (process.OwnerUserId != userId)
            {
                throw new ForbiddenException("You do not have access to this process.");
            }

            bool exists = await _processes.NameExists(userId, name, id);
            if (exists)
            {
                throw new ValidationException("Process with this name already exists.");
            }

            process.Name = name;
            process.Description = description;
            process.UpdatedAt = DateTime.UtcNow;

            await _processes.SaveChanges();
        }

        public async Task Delete(int userId, int id)
        {
            ProcessItem? process = await _processes.GetById(id);
            if (process == null)
            {
                throw new NotFoundException("Process not found.");
            }

            if (process.OwnerUserId != userId)
            {
                throw new ForbiddenException("You do not have access to this process.");
            }

            _processes.Remove(process);
            await _processes.SaveChanges();
        }

        private static string NormalizeRequiredName(string? value)
        {
            string result = value?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(result))
            {
                throw new ValidationException("Process name is required.");
            }

            return result;
        }

        private static string? NormalizeOptionalText(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return value.Trim();
        }

        private async Task<ProcessResponse> MapToResponse(ProcessItem process)
        {
            List<TaskItem> tasks = await _dbContext.Tasks
                .AsNoTracking()
                .Include(x => x.Priority)
                .Where(x => x.ProcessId == process.Id)
                .ToListAsync();

            ProcessResponse response = new ProcessResponse();
            response.Id = process.Id;
            response.Name = process.Name;
            response.Description = process.Description;
            response.CreatedAt = process.CreatedAt;
            response.UpdatedAt = process.UpdatedAt;

            foreach (TaskItem task in tasks)
            {
                ProcessTaskResponse taskResponse = new ProcessTaskResponse();
                taskResponse.Id = task.Id;
                taskResponse.Title = task.Title;
                taskResponse.Description = task.Description;
                taskResponse.Status = task.Status.ToString();
                taskResponse.PriorityId = task.PriorityId;
                taskResponse.PriorityName = task.Priority != null ? task.Priority.Name : null;
                taskResponse.ProcessId = task.ProcessId;

                response.Tasks.Add(taskResponse);
            }

            return response;
        }
    }
}