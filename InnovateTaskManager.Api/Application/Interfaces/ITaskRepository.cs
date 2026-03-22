using Api.Domain.Entities;

namespace Api.Application.Interfaces;

public interface ITaskRepository
{
    Task<List<TaskItem>> GetAllWithDetails();
    Task<List<TaskItem>> GetAssignedToUserWithDetails(int userId);
    Task<TaskItem?> GetByIdWithDetails(int id);
    Task Add(TaskItem task);
    void Remove(TaskItem task);
    Task SaveChanges();
}