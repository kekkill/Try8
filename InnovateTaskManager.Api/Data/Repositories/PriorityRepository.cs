using Api.Application.Interfaces;
using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data.Repositories;

public class PriorityRepository : IPriorityRepository
{
    private readonly AppDbContext _db;

    public PriorityRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<PriorityItem>> GetAll()
    {
        return _db.Priorities
            .AsNoTracking()
            .OrderBy(x => x.Level)
            .ThenBy(x => x.Name)
            .ToListAsync();
    }

    public Task<bool> Exists(int id)
    {
        return _db.Priorities.AnyAsync(x => x.Id == id);
    }

    public Task<bool> NameExists(string name)
    {
        string normalized = name.Trim().ToLower();
        return _db.Priorities.AnyAsync(x => x.Name.ToLower() == normalized);
    }

    public async Task Add(PriorityItem priority)
    {
        await _db.Priorities.AddAsync(priority);
    }

    public Task SaveChanges()
    {
        return _db.SaveChangesAsync();
    }
}