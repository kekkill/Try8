using Api.Application.Interfaces;
using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data.Repositories;

public class ProcessRepository : IProcessRepository
{
    private readonly AppDbContext _db;

    public ProcessRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<ProcessItem>> GetAllWithTasksAndDetails()
    {
        return _db.Processes
            .AsNoTracking()
            .Include(x => x.Tasks)
                .ThenInclude(x => x.Priority)
            .Include(x => x.Tasks)
                .ThenInclude(x => x.AssignedToUser)
            .Include(x => x.Tasks)
                .ThenInclude(x => x.CreatedByUser)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .AsSplitQuery()
            .ToListAsync();
    }

    public Task<ProcessItem?> GetById(int id)
    {
        return _db.Processes.SingleOrDefaultAsync(x => x.Id == id);
    }

    public Task<ProcessItem?> GetByIdWithTasksAndDetails(int id)
    {
        return _db.Processes
            .AsNoTracking()
            .Include(x => x.Tasks)
                .ThenInclude(x => x.Priority)
            .Include(x => x.Tasks)
                .ThenInclude(x => x.AssignedToUser)
            .Include(x => x.Tasks)
                .ThenInclude(x => x.CreatedByUser)
            .AsSplitQuery()
            .SingleOrDefaultAsync(x => x.Id == id);
    }

    public Task<bool> Exists(int id)
    {
        return _db.Processes.AnyAsync(x => x.Id == id);
    }

    public Task<bool> NameExists(string name, int? excludedId)
    {
        string normalized = name.Trim().ToLower();

        IQueryable<ProcessItem> query = _db.Processes
            .Where(x => x.Name.ToLower() == normalized);

        if (excludedId.HasValue)
        {
            query = query.Where(x => x.Id != excludedId.Value);
        }

        return query.AnyAsync();
    }

    public async Task Add(ProcessItem process)
    {
        await _db.Processes.AddAsync(process);
    }

    public void Remove(ProcessItem process)
    {
        _db.Processes.Remove(process);
    }

    public Task SaveChanges()
    {
        return _db.SaveChangesAsync();
    }
}