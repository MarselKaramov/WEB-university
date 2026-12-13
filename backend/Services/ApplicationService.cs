using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace backend.Services;

public class ApplicationService : IApplicationService
{
    private static readonly HashSet<string> Statuses = ["New", "InProgress", "Closed", "Cancelled"];

    private readonly AppDbContext _db;
    private readonly ILogger<ApplicationService> _logger;

    public ApplicationService(AppDbContext db, ILogger<ApplicationService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public List<ApplicationResponse> GetAll()
    {
        return _db.Applications
            .OrderByDescending(item => item.CreatedAt)
            .AsNoTracking()
            .ToList()
            .Select(ToResponse)
            .ToList();
    }

    public ApplicationResponse Get(int id)
    {
        return ToResponse(Find(id));
    }

    public ApplicationResponse Create(CreateApplicationRequest request)
    {
        var title = request.Title?.Trim() ?? "";
        var description = request.Description?.Trim() ?? "";

        if (title.Length < 5 || title.Length > 80)
        {
            throw new AppException(400, "Длина темы должна быть от 5 до 80 символов");
        }

        if (description.Length < 10 || description.Length > 500)
        {
            throw new AppException(400, "Длина описания должна быть от 10 до 500 символов");
        }

        if (request.PostId <= 0)
        {
            throw new AppException(400, "post_id должен быть целым числом больше нуля");
        }

        try
        {
            if (!_db.Posts.Any(post => post.Id == request.PostId))
            {
                throw new AppException(400, "Должность с таким post_id не найдена");
            }

            var author = _db.Users.OrderBy(user => user.Id).FirstOrDefault()
                ?? throw new InvalidOperationException("В базе нет пользователя-автора");

            var number = (_db.Applications.Max(item => (int?)item.Number) ?? 0) + 1;
            var item = new Application
            {
                Number = number,
                Title = title,
                Description = description,
                PostId = request.PostId,
                DepartmentId = author.DepartmentId,
                Status = "New",
                CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified),
                CreatedByUserId = author.Id,
                AssigneeUserId = null
            };

            _db.Applications.Add(item);
            _db.SaveChanges();
            return ToResponse(item);
        }
        catch (AppException)
        {
            throw;
        }
        catch (DbUpdateException ex) when (IsDuplicateNumber(ex))
        {
            throw new AppException(409, "Номер заявки уже занят");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                "CreateApplication failed; post_id={PostId}; error={Error}",
                request.PostId,
                ex.GetType().Name);
            throw new AppException(500, "Внутренняя ошибка сервера");
        }
    }

    public ApplicationResponse Assign(int id, AssignRequest request)
    {
        var item = Find(id);

        if (request.AssigneeUserId <= 0)
        {
            throw new AppException(400, "assigneeUserId должен быть целым числом больше нуля");
        }

        if (!_db.Users.Any(user => user.Id == request.AssigneeUserId))
        {
            throw new AppException(400, "Пользователь с таким assigneeUserId не найден");
        }

        item.AssigneeUserId = request.AssigneeUserId;
        _db.SaveChanges();
        return ToResponse(item);
    }

    public ApplicationResponse ChangeStatus(int id, ChangeStatusRequest request)
    {
        var item = Find(id);
        var status = request.Status ?? "";

        if (!Statuses.Contains(status))
        {
            throw new AppException(400, "Статус должен быть New, InProgress, Closed или Cancelled");
        }

        if (status == "InProgress" && item.AssigneeUserId is null)
        {
            throw new AppException(409, "Нельзя перевести заявку в InProgress, пока исполнитель не назначен");
        }

        item.Status = status;
        _db.SaveChanges();
        return ToResponse(item);
    }

    private Application Find(int id)
    {
        return _db.Applications.FirstOrDefault(item => item.Id == id)
            ?? throw new AppException(404, "Заявка не найдена");
    }

    private static bool IsDuplicateNumber(DbUpdateException ex)
    {
        return ex.InnerException is PostgresException pg
            && pg.SqlState == PostgresErrorCodes.UniqueViolation
            && (pg.ConstraintName?.Contains("number", StringComparison.OrdinalIgnoreCase) ?? false);
    }

    private static ApplicationResponse ToResponse(Application item)
    {
        return new ApplicationResponse
        {
            Id = item.Id,
            Number = item.Number,
            Title = item.Title,
            Description = item.Description,
            PostId = item.PostId,
            Status = item.Status,
            AssigneeUserId = item.AssigneeUserId
        };
    }
}
