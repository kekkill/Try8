namespace InnovateTaskManagerApp.Api
{
    internal class AuthApi
    {
        private readonly ApiClient _apiClient;
        private const string AuthBasePath = "api/auth";

        public AuthApi(ApiClient apiClient)
        {
            _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        }

        public string? GetCurrentToken()
        {
            return _apiClient.GetBearerToken();
        }

        public bool IsAuthorized()
        {
            return !string.IsNullOrWhiteSpace(_apiClient.GetBearerToken());
        }

        public void SetToken(string token)
        {
            _apiClient.SetBearerToken(token);
        }

        public void Logout()
        {
            _apiClient.ClearBearerToken();
        }

        public async Task<TResponse?> LoginAsync<TRequest, TResponse>(
            TRequest requestBody,
            Func<TResponse, string?> tokenSelector,
            CancellationToken cancellationToken = default)
            where TResponse : class
        {
            if (tokenSelector == null)
            {
                throw new ArgumentNullException(nameof(tokenSelector));
            }

            TResponse? response = await _apiClient.PostAsync<TRequest, TResponse>(
                $"{AuthBasePath}/login",
                requestBody,
                cancellationToken);

            if (response != null)
            {
                string? token = tokenSelector(response);

                if (!string.IsNullOrWhiteSpace(token))
                {
                    _apiClient.SetBearerToken(token);
                }
            }

            return response;
        }

        public async Task<TResponse?> RegisterAsync<TRequest, TResponse>(
            TRequest requestBody,
            CancellationToken cancellationToken = default)
        {
            return await _apiClient.PostAsync<TRequest, TResponse>(
                $"{AuthBasePath}/register",
                requestBody,
                cancellationToken);
        }

        public async Task RegisterAsync<TRequest>(
            TRequest requestBody,
            CancellationToken cancellationToken = default)
        {
            await _apiClient.PostAsync(
                $"{AuthBasePath}/register",
                requestBody,
                cancellationToken);
        }
    }
}