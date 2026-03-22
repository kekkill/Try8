using Api.Application.Interfaces;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Api.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> UserNameExists(string userName)
    {
        string normalized = userName.Trim().ToLower();
        return await _db.Users.AnyAsync(x => x.UserName.ToLower() == normalized);
    }

    public async Task<User?> GetByUserName(string userName)
    {
        string normalized = userName.Trim().ToLower();
        return await _db.Users.SingleOrDefaultAsync(x => x.UserName.ToLower() == normalized);
    }

    public Task<User?> GetById(int id)
    {
        return _db.Users.SingleOrDefaultAsync(x => x.Id == id);
    }

    public Task<List<User>> GetWorkers()
    {
        return _db.Users
            .AsNoTracking()
            .Where(x => x.Role == UserRoles.Worker)
            .OrderBy(x => x.UserName)
            .ToListAsync();
    }

    public async Task Add(User user)
    {
        await _db.Users.AddAsync(user);
    }

    public Task SaveChanges()
    {
        return _db.SaveChangesAsync();
    }
}