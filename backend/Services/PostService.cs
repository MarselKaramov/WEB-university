using backend.Data;
using backend.Dtos;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class PostService : IPostService
{
    private readonly AppDbContext _db;

    public PostService(AppDbContext db)
    {
        _db = db;
    }

    public List<PostResponse> GetAll()
    {
        return _db.Posts
            .AsNoTracking()
            .OrderBy(post => post.Id)
            .Select(post => new PostResponse
            {
                Id = post.Id,
                Name = post.Name
            })
            .ToList();
    }
}