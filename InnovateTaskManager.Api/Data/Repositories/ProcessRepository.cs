using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Application.Interfaces;
using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data.Repositories
{
    public class ProcessRepository : IProcessRepository
    {
        private readonly AppDbContext _db;

        public ProcessRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<ProcessItem>> GetByOwnerUserId(int ownerUserId)
        {
            IQueryable<ProcessItem> query =
                from process in _db.Processes
                where process.OwnerUserId == ownerUserId
                orderby process.Name, process.Id
                select process;

            List<ProcessItem> processes = await query.ToListAsync();
            return processes;
        }

        public async Task<ProcessItem?> GetById(int id)
        {
            IQueryable<ProcessItem> query =
                from process in _db.Processes
                where process.Id == id
                select process;

            ProcessItem? processItem = await query.SingleOrDefaultAsync();
            return processItem;
        }

        public async Task Add(ProcessItem process)
        {
            await _db.Processes.AddAsync(process);
        }

        public void Remove(ProcessItem process)
        {
            _db.Processes.Remove(process);
        }

        public async Task<bool> NameExists(int ownerUserId, string name, int? excludedId)
        {
            string normalizedName = name.ToLower();

            IQueryable<ProcessItem> query =
                from process in _db.Processes
                where process.OwnerUserId == ownerUserId
                select process;

            query =
                from process in query
                where process.Name.ToLower() == normalizedName
                select process;

            if (excludedId.HasValue)
            {
                query =
                    from process in query
                    where process.Id != excludedId.Value
                    select process;
            }

            bool exists = await query.AnyAsync();
            return exists;
        }

        public async Task SaveChanges()
        {
            await _db.SaveChangesAsync();
        }
    }
}