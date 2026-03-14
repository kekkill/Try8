namespace InnovateTaskManagerApp.Application.Models
{
    public class RegisterRequest
    {
        public string UserName { get; set; }
        public string Password { get; set; }

        public RegisterRequest()
        {
            UserName = string.Empty;
            Password = string.Empty;
        }
    }

    public class LoginRequest
    {
        public string UserName { get; set; }
        public string Password { get; set; }

        public LoginRequest()
        {
            UserName = string.Empty;
            Password = string.Empty;
        }
    }

    public class AuthResponse
    {
        public string Token { get; set; }

        public AuthResponse()
        {
            Token = string.Empty;
        }
    }
    public class MeResponse
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Role { get; set; }
    }
}