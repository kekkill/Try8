using System.Collections.Generic;
using System.Threading.Tasks;
using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Interfaces
{
    public interface IProcessesClient
    {
        Task<List<ProcessResponse>> GetMyProcesses();

        Task<ProcessResponse> Create(CreateProcessRequest request);

        Task Update(int id, UpdateProcessRequest request);

        Task Delete(int id);
    }
}