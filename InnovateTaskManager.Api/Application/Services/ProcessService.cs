using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Api.Application.Interfaces;
using Api.Domain.Entities;
using Api.Domain.Exceptions;
using Api.Dtos;

namespace Api.Application.Services
{
    public class ProcessService : IProcessService
    {
        private readonly IProcessRepository _processes;

        public ProcessService(IProcessRepository processes)
        {
            _processes = processes;
        }

        public async Task<List<ProcessResponse>> GetMyProcesses(int userId)
        {
            List<ProcessItem> processes = await _processes.GetByOwnerUserId(userId);
            List<ProcessResponse> result = new List<ProcessResponse>();

            foreach (ProcessItem process in processes)
            {
                ProcessResponse response = MapToResponse(process);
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

            ProcessResponse response = MapToResponse(process);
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

            ProcessResponse response = MapToResponse(process);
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

        private static ProcessResponse MapToResponse(ProcessItem process)
        {
            ProcessResponse response = new ProcessResponse();
            response.Id = process.Id;
            response.Name = process.Name;
            response.Description = process.Description;
            response.CreatedAt = process.CreatedAt;
            response.UpdatedAt = process.UpdatedAt;

            return response;
        }
    }
}