namespace InnovateTaskManagerApp.Api
{
    internal class TasksApi
    {
        private readonly ApiClient _apiClient;
        private const string TasksBasePath = "api/tasks";

        public TasksApi(ApiClient apiClient)
        {
            _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        }

        public async Task<TResponse?> GetAllAsync<TResponse>(
            CancellationToken cancellationToken = default)
        {
            return await _apiClient.GetAsync<TResponse>(
                TasksBasePath,
                cancellationToken);
        }

        public async Task<TResponse?> GetByIdAsync<TResponse>(
            int taskId,
            CancellationToken cancellationToken = default)
        {
            return await _apiClient.GetAsync<TResponse>(
                $"{TasksBasePath}/{taskId}",
                cancellationToken);
        }

        public async Task<TResponse?> CreateAsync<TRequest, TResponse>(
            TRequest requestBody,
            CancellationToken cancellationToken = default)
        {
            return await _apiClient.PostAsync<TRequest, TResponse>(
                TasksBasePath,
                requestBody,
                cancellationToken);
        }

        public async Task CreateAsync<TRequest>(
            TRequest requestBody,
            CancellationToken cancellationToken = default)
        {
            await _apiClient.PostAsync(
                TasksBasePath,
                requestBody,
                cancellationToken);
        }

        public async Task<TResponse?> UpdateAsync<TRequest, TResponse>(
            int taskId,
            TRequest requestBody,
            CancellationToken cancellationToken = default)
        {
            return await _apiClient.PutAsync<TRequest, TResponse>(
                $"{TasksBasePath}/{taskId}",
                requestBody,
                cancellationToken);
        }

        public async Task UpdateAsync<TRequest>(
            int taskId,
            TRequest requestBody,
            CancellationToken cancellationToken = default)
        {
            await _apiClient.PutAsync(
                $"{TasksBasePath}/{taskId}",
                requestBody,
                cancellationToken);
        }

        public async Task DeleteAsync(
            int taskId,
            CancellationToken cancellationToken = default)
        {
            await _apiClient.DeleteAsync(
                $"{TasksBasePath}/{taskId}",
                cancellationToken);
        }

        public async Task<TResponse?> DeleteAsync<TResponse>(
            int taskId,
            CancellationToken cancellationToken = default)
        {
            return await _apiClient.DeleteAsync<TResponse>(
                $"{TasksBasePath}/{taskId}",
                cancellationToken);
        }
    }
}