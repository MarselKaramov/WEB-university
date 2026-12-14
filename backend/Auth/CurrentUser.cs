using System.Security.Claims;

namespace backend.Auth;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _http;

    public CurrentUser(IHttpContextAccessor http)
    {
        _http = http;
    }

    public bool IsAuthenticated => _http.HttpContext?.User.Identity?.IsAuthenticated == true;

    public int Id => int.Parse(Claim(ClaimTypes.NameIdentifier));

    public string Login => Claim(ClaimTypes.Name);

    public string Role => Claim(ClaimTypes.Role);

    private string Claim(string type)
    {
        return _http.HttpContext?.User.FindFirstValue(type)
            ?? throw new InvalidOperationException("Пользователь не аутентифицирован");
    }
}
