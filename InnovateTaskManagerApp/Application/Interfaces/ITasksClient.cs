using System.Collections.Generic;
using System.Threading.Tasks;
using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Interfaces
{
    public interface ITasksClient
    {
        Task<List<TaskResponse>> GetMyTasks();

        Task<TaskResponse> Create(CreateTaskRequest request);

        Task Update(int id, UpdateTaskRequest request);

        Task Delete(int id);
    }
}