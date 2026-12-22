using backend.Auth;
using backend.Data;
using backend.Dtos;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _current;

    public UserService(AppDbContext db, ICurrentUser current)
    {
        _db = db;
        _current = current;
    }

    public List<UserResponse> GetAll()
    {
        return _db.Users
            .AsNoTracking()
            .OrderBy(user => user.Id)
            .Select(user => new UserResponse
            {
                Id = user.Id,
                FullName = user.FullName
            })
            .ToList();
    }

    public ProfileResponse GetMe()
    {
        var user = _db.Users.AsNoTracking().First(item => item.Id == _current.Id);
        var role = _db.Roles.AsNoTracking().First(item => item.Id == user.RoleId);
        var department = _db.Departments.AsNoTracking().First(item => item.Id == user.DepartmentId);
        var applications = _db.Applications
            .AsNoTracking()
            .Include(item => item.Status)
            .Where(item => item.AssigneeUserId == user.Id)
            .OrderByDescending(item => item.CreatedAt)
            .ToList()
            .Select(item => new ApplicationResponse
            {
                Id = item.Id,
                Number = item.Number,
                Title = item.Title,
                Description = item.Description,
                PostId = item.PostId,
                Status = item.Status?.Code ?? "",
                AssigneeUserId = item.AssigneeUserId
            })
            .ToList();

        return new ProfileResponse
        {
            Id = user.Id,
            Login = user.Login,
            FullName = user.FullName,
            Role = role.Code,
            RoleName = role.Name,
            DepartmentName = department.Name,
            AssignedCount = applications.Count,
            Applications = applications
        };
    }
}
