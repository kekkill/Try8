using System.Net.Http;
using InnovateTaskManagerApp.Application.Models;
using InnovateTaskManagerApp.Application.Session;

namespace InnovateTaskManagerApp.Application.Services
{
    public class SystemClient : ApiClientBase
    {
        public SystemClient(HttpClient httpClient, AuthSession session)
            : base(httpClient, session)
        {
        }

        public async Task<PingResponse> Ping()
        {
            return await GetAsync<PingResponse>("api/ping", false);
        }
    }
}