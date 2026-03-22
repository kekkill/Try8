using Api.Domain.Entities;

namespace Api.Application.Interfaces;

public interface IUserRepository
{
    Task<bool> UserNameExists(string userName);
    Task<User?> GetByUserName(string userName);
    Task<User?> GetById(int id);
    Task<List<User>> GetWorkers();
    Task Add(User user);
    Task SaveChanges();
}