using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace InnovateTaskManagerApp.Api
{
    public class ApiClient
    {
        private static readonly TokenStore SharedTokenStore = new TokenStore();

        private readonly HttpClient _httpClient;
        private readonly TokenStore _tokenStore;
        private readonly JsonSerializerOptions _jsonSerializerOptions;

        public ApiClient(string baseAddress)
            : this(CreateHttpClient(baseAddress), SharedTokenStore)
        {
        }

        public ApiClient(string baseAddress, TokenStore? tokenStore)
            : this(CreateHttpClient(baseAddress), tokenStore ?? SharedTokenStore)
        {
        }

        public ApiClient(HttpClient httpClient)
            : this(httpClient, SharedTokenStore)
        {
        }

        public ApiClient(HttpClient httpClient, TokenStore? tokenStore)
        {
            if (httpClient == null)
            {
                throw new ArgumentNullException(nameof(httpClient));
            }

            _httpClient = httpClient;
            _tokenStore = tokenStore ?? SharedTokenStore;

            _jsonSerializerOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public string? GetBearerToken()
        {
            return _tokenStore.GetToken();
        }

        public void SetBearerToken(string token)
        {
            _tokenStore.SetToken(token);
        }

        public void ClearBearerToken()
        {
            _tokenStore.ClearToken();
        }

        public async Task<TResponse?> GetAsync<TResponse>(
            string relativeUrl,
            CancellationToken cancellationToken = default)
        {
            using HttpRequestMessage request = CreateRequestMessage(HttpMethod.Get, relativeUrl);
            return await SendAsync<TResponse>(request, cancellationToken);
        }

        public async Task<TResponse?> PostAsync<TRequest, TResponse>(
            string relativeUrl,
            TRequest requestBody,
            CancellationToken cancellationToken = default)
        {
            using HttpRequestMessage request = CreateRequestMessage(HttpMethod.Post, relativeUrl, requestBody);
            return await SendAsync<TResponse>(request, cancellationToken);
        }

        public async Task PostAsync<TRequest>(
            string relativeUrl,
            TRequest requestBody,
            CancellationToken cancellationToken = default)
        {
            using HttpRequestMessage request = CreateRequestMessage(HttpMethod.Post, relativeUrl, requestBody);
            await SendWithoutResponseAsync(request, cancellationToken);
        }

        public async Task<TResponse?> PutAsync<TRequest, TResponse>(
            string relativeUrl,
            TRequest requestBody,
            CancellationToken cancellationToken = default)
        {
            using HttpRequestMessage request = CreateRequestMessage(HttpMethod.Put, relativeUrl, requestBody);
            return await SendAsync<TResponse>(request, cancellationToken);
        }

        public async Task PutAsync<TRequest>(
            string relativeUrl,
            TRequest requestBody,
            CancellationToken cancellationToken = default)
        {
            using HttpRequestMessage request = CreateRequestMessage(HttpMethod.Put, relativeUrl, requestBody);
            await SendWithoutResponseAsync(request, cancellationToken);
        }

        public async Task DeleteAsync(
            string relativeUrl,
            CancellationToken cancellationToken = default)
        {
            using HttpRequestMessage request = CreateRequestMessage(HttpMethod.Delete, relativeUrl);
            await SendWithoutResponseAsync(request, cancellationToken);
        }

        public async Task<TResponse?> DeleteAsync<TResponse>(
            string relativeUrl,
            CancellationToken cancellationToken = default)
        {
            using HttpRequestMessage request = CreateRequestMessage(HttpMethod.Delete, relativeUrl);
            return await SendAsync<TResponse>(request, cancellationToken);
        }

        private static HttpClient CreateHttpClient(string baseAddress)
        {
            if (string.IsNullOrWhiteSpace(baseAddress))
            {
                throw new ArgumentException("Base address cannot be null or empty.", nameof(baseAddress));
            }

            HttpClient httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(baseAddress, UriKind.Absolute);
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            return httpClient;
        }

        private HttpRequestMessage CreateRequestMessage(
            HttpMethod method,
            string relativeUrl,
            object? requestBody = null)
        {
            if (string.IsNullOrWhiteSpace(relativeUrl))
            {
                throw new ArgumentException("Relative URL cannot be null or empty.", nameof(relativeUrl));
            }

            HttpRequestMessage request = new HttpRequestMessage(method, relativeUrl);

            string? token = _tokenStore.GetToken();
            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            if (requestBody != null)
            {
                string json = JsonSerializer.Serialize(requestBody, _jsonSerializerOptions);

                request.Content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");
            }

            return request;
        }

        private async Task<TResponse?> SendAsync<TResponse>(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
            string responseBody = await response.Content.ReadAsStringAsync();

            EnsureSuccessStatusCode(response, responseBody);

            if (typeof(TResponse) == typeof(string))
            {
                return (TResponse?)(object?)responseBody;
            }

            if (string.IsNullOrWhiteSpace(responseBody))
            {
                return default;
            }

            return JsonSerializer.Deserialize<TResponse>(responseBody, _jsonSerializerOptions);
        }

        private async Task SendWithoutResponseAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
            string responseBody = await response.Content.ReadAsStringAsync();

            EnsureSuccessStatusCode(response, responseBody);
        }

        private static void EnsureSuccessStatusCode(
            HttpResponseMessage response,
            string responseBody)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            throw new ApiException(response.StatusCode, responseBody);
        }
    }
}