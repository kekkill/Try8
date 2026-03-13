using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Client.Application.Session;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Client.Application.Services
{
    public abstract class ApiClientBase
    {
        private readonly AuthSession _session;

        protected ApiClientBase(HttpClient httpClient, AuthSession session)
        {
            HttpClient = httpClient;
            _session = session;
        }

        protected HttpClient HttpClient { get; }

        protected async Task<TResponse> GetAsync<TResponse>(string url, bool requiresAuthorization = true)
        {
            using (HttpRequestMessage request = CreateRequest(HttpMethod.Get, url, requiresAuthorization))
            using (HttpResponseMessage response = await HttpClient.SendAsync(request))
            {
                return await ReadResponseAsync<TResponse>(response);
            }
        }

        protected async Task<TResponse> PostAsync<TRequest, TResponse>(
            string url,
            TRequest requestBody,
            bool requiresAuthorization = true)
        {
            using (HttpRequestMessage request = CreateRequestWithBody(HttpMethod.Post, url, requestBody, requiresAuthorization))
            using (HttpResponseMessage response = await HttpClient.SendAsync(request))
            {
                return await ReadResponseAsync<TResponse>(response);
            }
        }

        protected async Task PostAsync<TRequest>(
            string url,
            TRequest requestBody,
            bool requiresAuthorization = true)
        {
            using (HttpRequestMessage request = CreateRequestWithBody(HttpMethod.Post, url, requestBody, requiresAuthorization))
            using (HttpResponseMessage response = await HttpClient.SendAsync(request))
            {
                await EnsureSuccessAsync(response);
            }
        }

        protected async Task PutAsync<TRequest>(
            string url,
            TRequest requestBody,
            bool requiresAuthorization = true)
        {
            using (HttpRequestMessage request = CreateRequestWithBody(HttpMethod.Put, url, requestBody, requiresAuthorization))
            using (HttpResponseMessage response = await HttpClient.SendAsync(request))
            {
                await EnsureSuccessAsync(response);
            }
        }

        protected async Task DeleteAsync(string url, bool requiresAuthorization = true)
        {
            using (HttpRequestMessage request = CreateRequest(HttpMethod.Delete, url, requiresAuthorization))
            using (HttpResponseMessage response = await HttpClient.SendAsync(request))
            {
                await EnsureSuccessAsync(response);
            }
        }

        private HttpRequestMessage CreateRequest(HttpMethod method, string url, bool requiresAuthorization)
        {
            HttpRequestMessage request = new HttpRequestMessage(method, url);
            ApplyAuthorizationHeader(request, requiresAuthorization);
            return request;
        }

        private HttpRequestMessage CreateRequestWithBody<TRequest>(
            HttpMethod method,
            string url,
            TRequest requestBody,
            bool requiresAuthorization)
        {
            HttpRequestMessage request = CreateRequest(method, url, requiresAuthorization);
            request.Content = CreateJsonContent(requestBody);
            return request;
        }

        private StringContent CreateJsonContent<TRequest>(TRequest requestBody)
        {
            string json = JsonConvert.SerializeObject(requestBody);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
            return content;
        }

        private void ApplyAuthorizationHeader(HttpRequestMessage request, bool requiresAuthorization)
        {
            if (!requiresAuthorization)
            {
                return;
            }

            if (!_session.IsAuthenticated || string.IsNullOrWhiteSpace(_session.Token))
            {
                throw new Exception("Not authenticated. Please login first.");
            }

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.Token);
        }

        private async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            string body = await response.Content.ReadAsStringAsync();
            string message = BuildErrorMessage(response, body);
            throw new Exception(message);
        }

        private async Task<TResponse> ReadResponseAsync<TResponse>(HttpResponseMessage response)
        {
            await EnsureSuccessAsync(response);

            string body = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(body))
            {
                throw new Exception("Server returned empty response.");
            }

            TResponse? result = JsonConvert.DeserializeObject<TResponse>(body);

            if (result == null)
            {
                throw new Exception("Cannot parse server response.");
            }

            return result;
        }

        private string BuildErrorMessage(HttpResponseMessage response, string body)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return "Unauthorized. Token is missing, invalid, or expired.";
            }

            if (TryReadMessageFromJson(body, out string jsonMessage))
            {
                return jsonMessage;
            }

            if (!string.IsNullOrWhiteSpace(body))
            {
                return body;
            }

            return "Request failed. Status code: " + (int)response.StatusCode + " (" + response.StatusCode + ").";
        }

        private bool TryReadMessageFromJson(string body, out string message)
        {
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(body))
            {
                return false;
            }

            try
            {
                JToken token = JToken.Parse(body);

                JToken? messageToken =
                    token["message"] ??
                    token["Message"] ??
                    token["title"] ??
                    token["Title"] ??
                    token["error"] ??
                    token["Error"];

                if (messageToken == null)
                {
                    return false;
                }

                message = messageToken.ToString();
                return !string.IsNullOrWhiteSpace(message);
            }
            catch
            {
                return false;
            }
        }
    }
}