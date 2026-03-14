using System.Net;

namespace InnovateTaskManagerApp.Api
{
    public class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public string? ResponseBody { get; }

        public ApiException(HttpStatusCode statusCode, string? responseBody)
            : base(BuildMessage(statusCode, responseBody))
        {
            StatusCode = statusCode;
            ResponseBody = responseBody;
        }

        private static string BuildMessage(HttpStatusCode statusCode, string? responseBody)
        {
            string message = $"API request failed. Status code: {(int)statusCode} ({statusCode}).";

            if (!string.IsNullOrWhiteSpace(responseBody))
            {
                message += $" Response body: {responseBody}";
            }

            return message;
        }
    }
}