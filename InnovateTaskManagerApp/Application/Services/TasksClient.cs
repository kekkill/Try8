using System.Net.Http;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using InnovateTaskManagerApp.Application.Session;

namespace InnovateTaskManagerApp.Application.Services
{
    public class TasksClient : ApiClientBase, ITasksClient
    {
        public TasksClient(HttpClient httpClient, AuthSession session)
            : base(httpClient, session)
        {
        }

        public async Task<List<TaskResponse>> GetMyTasks()
        {
            return await GetAsync<List<TaskResponse>>("api/tasks");
        }

        public async Task<TaskResponse> Create(CreateTaskRequest request)
        {
            return await PostAsync<CreateTaskRequest, TaskResponse>("api/tasks", request);
        }

        public async Task Update(int id, UpdateTaskRequest request)
        {
            await PutAsync("api/tasks/" + id, request);
        }

        public async Task Delete(int id)
        {
            await DeleteAsync("api/tasks/" + id);
        }
    }
}