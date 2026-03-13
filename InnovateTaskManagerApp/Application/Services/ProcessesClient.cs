using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Client.Application.Services;
using Client.Application.Session;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Services
{
    public class ProcessesClient : ApiClientBase, IProcessesClient
    {
        public ProcessesClient(HttpClient httpClient, AuthSession session)
            : base(httpClient, session)
        {
        }

        public async Task<List<ProcessResponse>> GetMyProcesses()
        {
            return await GetAsync<List<ProcessResponse>>("api/processes");
        }

        public async Task<ProcessResponse> Create(CreateProcessRequest request)
        {
            return await PostAsync<CreateProcessRequest, ProcessResponse>("api/processes", request);
        }

        public async Task Update(int id, UpdateProcessRequest request)
        {
            await PutAsync("api/processes/" + id, request);
        }

        public async Task Delete(int id)
        {
            await DeleteAsync("api/processes/" + id);
        }
    }
}