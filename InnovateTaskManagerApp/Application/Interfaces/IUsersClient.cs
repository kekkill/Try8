using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Interfaces
{
    public interface IUsersClient
    {
        Task<List<UserLookupResponse>> GetWorkers();
    }
}