using System.Net.Http;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using InnovateTaskManagerApp.Application.Session;

namespace InnovateTaskManagerApp.Application.Services
{
    public class UsersClient : ApiClientBase, IUsersClient
    {
        public UsersClient(HttpClient httpClient, AuthSession session)
            : base(httpClient, session)
        {
        }

        public async Task<List<UserLookupResponse>> GetWorkers()
        {
            return await GetAsync<List<UserLookupResponse>>("api/users/workers");
        }
    }
}