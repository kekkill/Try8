using Api.Domain.Entities;

namespace Api.Application.Interfaces;

public interface IPriorityRepository
{
    Task<List<PriorityItem>> GetAll();
    Task<bool> Exists(int id);
    Task<bool> NameExists(string name);
    Task Add(PriorityItem priority);
    Task SaveChanges();
}