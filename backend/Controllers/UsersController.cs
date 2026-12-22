using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[Authorize]
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users)
    {
        _users = users;
    }

    [HttpGet]
    public List<UserResponse> GetAll()
    {
        return _users.GetAll();
    }

    [HttpGet("me")]
    public ProfileResponse GetMe()
    {
        return _users.GetMe();
    }
}
