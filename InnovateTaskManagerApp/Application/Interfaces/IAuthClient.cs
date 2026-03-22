using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Interfaces
{
    public interface IAuthClient
    {
        Task Register(RegisterRequest request);
        Task<AuthResponse> Login(LoginRequest request);
        Task<MeResponse> GetMe();
        void Logout();
    }
}