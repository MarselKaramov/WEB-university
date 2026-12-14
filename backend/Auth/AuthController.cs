using backend.Data;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Auth;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;
    private readonly TokenService _tokens;

    public AuthController(AppDbContext db, IPasswordHasher<User> hasher, TokenService tokens)
    {
        _db = db;
        _hasher = hasher;
        _tokens = tokens;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public LoginResponse Login(LoginRequest request)
    {
        var login = request.Login?.Trim() ?? "";
        var password = request.Password ?? "";
        var user = _db.Users.AsNoTracking().FirstOrDefault(item => item.Login == login);
        if (user is null)
        {
            throw new AppException(401, "Неверный логин или пароль");
        }

        PasswordVerificationResult result;
        try
        {
            result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        }
        catch (FormatException)
        {
            throw new AppException(401, "Неверный логин или пароль");
        }

        if (result == PasswordVerificationResult.Failed)
        {
            throw new AppException(401, "Неверный логин или пароль");
        }

        var role = _db.Roles.AsNoTracking().First(item => item.Id == user.RoleId);
        return new LoginResponse
        {
            Token = _tokens.Create(user, role.Code),
            UserId = user.Id,
            Login = user.Login,
            FullName = user.FullName,
            Role = role.Code
        };
    }
}
