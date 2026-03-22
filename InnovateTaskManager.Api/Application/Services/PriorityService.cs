using Api.Application.Interfaces;
using Api.Domain.Entities;
using Api.Domain.Exceptions;
using Api.Dtos;

namespace Api.Application.Services;

public class PriorityService : IPriorityService
{
    private readonly IPriorityRepository _priorities;

    public PriorityService(IPriorityRepository priorities)
    {
        _priorities = priorities;
    }

    public async Task<List<PriorityResponse>> GetAll()
    {
        List<PriorityItem> priorities = await _priorities.GetAll();
        return priorities.Select(MapToResponse).ToList();
    }

    public async Task<PriorityResponse> Create(CreatePriorityRequest request)
    {
        string name = request.Name?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("Priority name is required.");

        if (request.Level <= 0)
            throw new ValidationException("Priority level must be greater than 0.");

        bool exists = await _priorities.NameExists(name);
        if (exists)
            throw new ValidationException("Priority with this name already exists.");

        PriorityItem priority = new()
        {
            Name = name,
            Level = request.Level
        };

        await _priorities.Add(priority);
        await _priorities.SaveChanges();

        return MapToResponse(priority);
    }

    private static PriorityResponse MapToResponse(PriorityItem priority)
    {
        return new PriorityResponse
        {
            Id = priority.Id,
            Name = priority.Name,
            Level = priority.Level
        };
    }
}