using Api.Application.Interfaces;
using Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _users;

    public UsersController(IUserRepository users)
    {
        _users = users;
    }

    [HttpGet("workers")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<UserLookupResponse>>> GetWorkers()
    {
        var users = await _users.GetWorkers();

        List<UserLookupResponse> response = users
            .Select(x => new UserLookupResponse
            {
                Id = x.Id,
                UserName = x.UserName,
                Role = x.Role
            })
            .ToList();

        return Ok(response);
    }
}