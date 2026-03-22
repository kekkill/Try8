using Api.Application.Interfaces;
using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _db;

    public TaskRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<TaskItem>> GetAllWithDetails()
    {
        return _db.Tasks
            .AsNoTracking()
            .Include(x => x.Priority)
            .Include(x => x.Process)
            .Include(x => x.AssignedToUser)
            .Include(x => x.CreatedByUser)
            .OrderByDescending(x => x.Id)
            .ToListAsync();
    }

    public Task<List<TaskItem>> GetAssignedToUserWithDetails(int userId)
    {
        return _db.Tasks
            .AsNoTracking()
            .Include(x => x.Priority)
            .Include(x => x.Process)
            .Include(x => x.AssignedToUser)
            .Include(x => x.CreatedByUser)
            .Where(x => x.AssignedToUserId == userId)
            .OrderByDescending(x => x.Id)
            .ToListAsync();
    }

    public Task<TaskItem?> GetByIdWithDetails(int id)
    {
        return _db.Tasks
            .Include(x => x.Priority)
            .Include(x => x.Process)
            .Include(x => x.AssignedToUser)
            .Include(x => x.CreatedByUser)
            .SingleOrDefaultAsync(x => x.Id == id);
    }

    public async Task Add(TaskItem task)
    {
        await _db.Tasks.AddAsync(task);
    }

    public void Remove(TaskItem task)
    {
        _db.Tasks.Remove(task);
    }

    public Task SaveChanges()
    {
        return _db.SaveChangesAsync();
    }
}