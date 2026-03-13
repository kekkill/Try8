using System.Collections.Generic;
using System.Threading.Tasks;
using Api.Dtos;

namespace Api.Application.Interfaces
{
    public interface IProcessService
    {
        Task<List<ProcessResponse>> GetMyProcesses(int userId);

        Task<ProcessResponse> Create(int userId, CreateProcessRequest request);

        Task<ProcessResponse> GetById(int userId, int id);

        Task Update(int userId, int id, UpdateProcessRequest request);

        Task Delete(int userId, int id);
    }
}