using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using InnovateTaskManagerApp.Application.Exceptions;
using InnovateTaskManagerApp.Application.Session;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace InnovateTaskManagerApp.Application.Services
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
            using HttpRequestMessage request = CreateRequest(HttpMethod.Get, url, requiresAuthorization);
            using HttpResponseMessage response = await HttpClient.SendAsync(request);

            return await ReadResponseAsync<TResponse>(response);
        }

        protected async Task<TResponse> PostAsync<TRequest, TResponse>(
            string url,
            TRequest requestBody,
            bool requiresAuthorization = true)
        {
            using HttpRequestMessage request = CreateRequestWithBody(HttpMethod.Post, url, requestBody, requiresAuthorization);
            using HttpResponseMessage response = await HttpClient.SendAsync(request);

            return await ReadResponseAsync<TResponse>(response);
        }

        protected async Task PostAsync<TRequest>(
            string url,
            TRequest requestBody,
            bool requiresAuthorization = true)
        {
            using HttpRequestMessage request = CreateRequestWithBody(HttpMethod.Post, url, requestBody, requiresAuthorization);
            using HttpResponseMessage response = await HttpClient.SendAsync(request);

            await EnsureSuccessAsync(response);
        }

        protected async Task PutAsync<TRequest>(
            string url,
            TRequest requestBody,
            bool requiresAuthorization = true)
        {
            using HttpRequestMessage request = CreateRequestWithBody(HttpMethod.Put, url, requestBody, requiresAuthorization);
            using HttpResponseMessage response = await HttpClient.SendAsync(request);

            await EnsureSuccessAsync(response);
        }

        protected async Task DeleteAsync(string url, bool requiresAuthorization = true)
        {
            using HttpRequestMessage request = CreateRequest(HttpMethod.Delete, url, requiresAuthorization);
            using HttpResponseMessage response = await HttpClient.SendAsync(request);

            await EnsureSuccessAsync(response);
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

        private static StringContent CreateJsonContent<TRequest>(TRequest requestBody)
        {
            string json = JsonConvert.SerializeObject(requestBody);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        private void ApplyAuthorizationHeader(HttpRequestMessage request, bool requiresAuthorization)
        {
            if (!requiresAuthorization)
            {
                return;
            }

            if (!_session.IsAuthenticated || string.IsNullOrWhiteSpace(_session.Token))
            {
                throw new InvalidOperationException("Not authenticated. Please login first.");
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

            throw new ApiProblemException(message, (int)response.StatusCode);
        }

        private async Task<TResponse> ReadResponseAsync<TResponse>(HttpResponseMessage response)
        {
            await EnsureSuccessAsync(response);

            string body = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body))
            {
                throw new InvalidOperationException("Server returned empty response.");
            }

            TResponse? result = JsonConvert.DeserializeObject<TResponse>(body);
            if (result == null)
            {
                throw new InvalidOperationException("Cannot parse server response.");
            }

            return result;
        }

        private static string BuildErrorMessage(HttpResponseMessage response, string body)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return "Unauthorized. Token is missing, invalid, or expired.";
            }

            if (TryReadValidationErrors(body, out string validationMessage))
            {
                return validationMessage;
            }

            if (TryReadSingleMessage(body, out string message))
            {
                return message;
            }

            if (!string.IsNullOrWhiteSpace(body))
            {
                return body;
            }

            return $"Request failed. Status code: {(int)response.StatusCode} ({response.StatusCode}).";
        }

        private static bool TryReadSingleMessage(string body, out string message)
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
                    token["detail"] ??
                    token["Detail"] ??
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

        private static bool TryReadValidationErrors(string body, out string message)
        {
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(body))
            {
                return false;
            }

            try
            {
                JObject token = JObject.Parse(body);
                JToken? errorsToken = token["errors"] ?? token["Errors"];
                if (errorsToken is not JObject errorsObject)
                {
                    return false;
                }

                List<string> messages = new();

                foreach (JProperty property in errorsObject.Properties())
                {
                    if (property.Value is JArray array)
                    {
                        foreach (JToken item in array)
                        {
                            string text = item.ToString();
                            if (!string.IsNullOrWhiteSpace(text))
                            {
                                messages.Add(text);
                            }
                        }
                    }
                }

                if (messages.Count == 0)
                {
                    return false;
                }

                message = string.Join(Environment.NewLine, messages.Distinct());
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}