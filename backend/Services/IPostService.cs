using backend.Dtos;

namespace backend.Services;

public interface IPostService
{
    List<PostResponse> GetAll();
}