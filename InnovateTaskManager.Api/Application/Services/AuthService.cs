using Api.Application.Interfaces;
using Api.Application.Security;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Domain.Exceptions;
using Api.Dtos;

namespace Api.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordService _passwords;
    private readonly IJwtTokenService _jwt;

    public AuthService(
        IUserRepository users,
        IPasswordService passwords,
        IJwtTokenService jwt)
    {
        _users = users;
        _passwords = passwords;
        _jwt = jwt;
    }

    public async Task Register(RegisterRequest request)
    {
        string userName = request.UserName?.Trim() ?? string.Empty;
        string password = request.Password?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(userName))
            throw new ValidationException("UserName is required.");

        if (string.IsNullOrWhiteSpace(password))
            throw new ValidationException("Password is required.");

        bool exists = await _users.UserNameExists(userName);
        if (exists)
            throw new ValidationException("UserName already exists.");

        User user = new()
        {
            UserName = userName,
            PasswordHash = _passwords.Hash(password),
            Role = UserRoles.Worker
        };

        await _users.Add(user);
        await _users.SaveChanges();
    }

    public async Task<AuthResponse> Login(LoginRequest request)
    {
        string userName = request.UserName?.Trim() ?? string.Empty;
        string password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(userName))
            throw new ValidationException("UserName is required.");

        if (string.IsNullOrWhiteSpace(password))
            throw new ValidationException("Password is required.");

        User? user = await _users.GetByUserName(userName);
        if (user is null)
            throw new UnauthorizedAccessException();

        bool ok = _passwords.Verify(user, password);
        if (!ok)
            throw new UnauthorizedAccessException();

        string token = _jwt.CreateToken(user);
        return new AuthResponse(token);
    }
}