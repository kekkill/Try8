using System.Net.Http;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using InnovateTaskManagerApp.Application.Session;

namespace InnovateTaskManagerApp.Application.Services
{
    public class AuthClient : ApiClientBase, IAuthClient
    {
        private readonly AuthSession _session;

        public AuthClient(HttpClient httpClient, AuthSession session)
            : base(httpClient, session)
        {
            _session = session;
        }

        public async Task Register(RegisterRequest request)
        {
            await PostAsync("api/auth/register", request, false);
        }

        public async Task<AuthResponse> Login(LoginRequest request)
        {
            AuthResponse auth = await PostAsync<LoginRequest, AuthResponse>(
                "api/auth/login",
                request,
                false);

            if (string.IsNullOrWhiteSpace(auth.Token))
            {
                throw new Exception("Token was not returned by server.");
            }

            _session.SetToken(auth.Token);

            return auth;
        }
    }
}