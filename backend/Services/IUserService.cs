using backend.Dtos;

namespace backend.Services;

public interface IUserService
{
    List<UserResponse> GetAll();
    ProfileResponse GetMe();
}
