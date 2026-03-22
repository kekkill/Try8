using System.Net.Http;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using InnovateTaskManagerApp.Application.Session;

namespace InnovateTaskManagerApp.Application.Services
{
    public class PrioritiesClient : ApiClientBase, IPrioritiesClient
    {
        public PrioritiesClient(HttpClient httpClient, AuthSession session)
            : base(httpClient, session)
        {
        }

        public async Task<List<PriorityResponse>> GetAll()
        {
            return await GetAsync<List<PriorityResponse>>("api/priorities");
        }

        public async Task<PriorityResponse> Create(CreatePriorityRequest request)
        {
            return await PostAsync<CreatePriorityRequest, PriorityResponse>("api/priorities", request);
        }
    }
}