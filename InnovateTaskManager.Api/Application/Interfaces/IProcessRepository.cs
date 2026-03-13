using System.Collections.Generic;
using System.Threading.Tasks;
using Api.Domain.Entities;

namespace Api.Application.Interfaces
{
    public interface IProcessRepository
    {
        Task<List<ProcessItem>> GetByOwnerUserId(int ownerUserId);

        Task<ProcessItem?> GetById(int id);

        Task Add(ProcessItem process);

        void Remove(ProcessItem process);

        Task<bool> NameExists(int ownerUserId, string name, int? excludedId);

        Task SaveChanges();
    }
}