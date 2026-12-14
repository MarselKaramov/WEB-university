namespace backend.Auth;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    int Id { get; }
    string Login { get; }
    string Role { get; }
}
