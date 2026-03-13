using Api.Application.Interfaces;
using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _db;

        public TaskRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<TaskItem>> GetByOwnerUserId(int ownerUserId)
        {
            IQueryable<TaskItem> query = _db.Tasks
                .Include(task => task.Priority)
                .Where(task => task.OwnerUserId == ownerUserId)
                .OrderByDescending(task => task.Id);

            List<TaskItem> tasks = await query.ToListAsync();
            return tasks;
        }

        public async Task<TaskItem?> GetById(int id)
        {
            IQueryable<TaskItem> query = _db.Tasks
                .Include(task => task.Priority)
                .Where(task => task.Id == id);

            TaskItem? task = await query.SingleOrDefaultAsync();
            return task;
        }

        public async Task Add(TaskItem task)
        {
            await _db.Tasks.AddAsync(task);
        }

        public void Remove(TaskItem task)
        {
            _db.Tasks.Remove(task);
        }

        public async Task SaveChanges()
        {
            await _db.SaveChangesAsync();
        }
    }
}