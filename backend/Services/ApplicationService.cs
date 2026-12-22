using backend.Auth;
using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace backend.Services;

public class ApplicationService : IApplicationService
{
    private static readonly HashSet<string> Statuses = ["New", "InProgress", "Closed", "Cancelled"];
    private static readonly HashSet<string> AssignRoles = ["HRHead", "HRSpecialist", "TechSpecialist"];

    private readonly AppDbContext _db;
    private readonly ICurrentUser _current;
    private readonly ILogger<ApplicationService> _logger;

    public ApplicationService(AppDbContext db, ICurrentUser current, ILogger<ApplicationService> logger)
    {
        _db = db;
        _current = current;
        _logger = logger;
    }

    public List<ApplicationResponse> GetAll()
    {
        return _db.Applications
            .Include(item => item.Status)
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
        if (_current.Role != "DepartmentHead")
        {
            throw new AppException(403, "Создавать заявку может только руководитель подразделения");
        }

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

            var author = _db.Users.First(user => user.Id == _current.Id);
            var number = (_db.Applications.Max(item => (int?)item.Number) ?? 0) + 1;
            var newStatus = StatusByCode("New");
            var item = new Application
            {
                Number = number,
                Title = title,
                Description = description,
                PostId = request.PostId,
                DepartmentId = author.DepartmentId,
                StatusId = newStatus.Id,
                Status = newStatus,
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
        if (!AssignRoles.Contains(_current.Role))
        {
            throw new AppException(403, "Назначать исполнителя может руководитель HR, HR-специалист или технический специалист");
        }

        var item = Find(id);

        if (request.AssigneeUserId <= 0)
        {
            throw new AppException(400, "assigneeUserId должен быть целым числом больше нуля");
        }

        if (!_db.Users.Any(user => user.Id == request.AssigneeUserId))
        {
            throw new AppException(400, "Пользователь с таким assigneeUserId не найден");
        }

        if (request.AssigneeUserId == _current.Id)
        {
            throw new AppException(400, "Нельзя назначить себя исполнителем");
        }

        item.AssigneeUserId = request.AssigneeUserId;
        _db.SaveChanges();
        return ToResponse(item);
    }

    public ApplicationResponse ChangeStatus(int id, ChangeStatusRequest request)
    {
        var item = Find(id);
        var status = request.Status ?? "";

        var statusRow = _db.ApplicationStatuses.FirstOrDefault(itemStatus => itemStatus.Code == status);
        if (statusRow is null || !Statuses.Contains(status))
        {
            throw new AppException(400, "Статус должен быть New, InProgress, Closed или Cancelled");
        }

        if (_current.Role == "HRHead")
        {
            // Руководитель HR по ТЗ меняет статус любой заявки.
        }
        else if (_current.Role == "HRSpecialist")
        {
            if (item.AssigneeUserId != _current.Id)
            {
                throw new AppException(403, "HR-специалист меняет статус только своей заявки");
            }
        }
        else
        {
            throw new AppException(403, "Менять статус может руководитель HR или назначенный HR-специалист");
        }

        if (status == "InProgress" && item.AssigneeUserId is null)
        {
            throw new AppException(409, "Нельзя перевести заявку в InProgress, пока исполнитель не назначен");
        }

        item.StatusId = statusRow.Id;
        item.Status = statusRow;
        _db.SaveChanges();
        return ToResponse(item);
    }

    private Application Find(int id)
    {
        return _db.Applications
            .Include(item => item.Status)
            .FirstOrDefault(item => item.Id == id)
            ?? throw new AppException(404, "Заявка не найдена");
    }

    private ApplicationStatus StatusByCode(string code)
    {
        return _db.ApplicationStatuses.FirstOrDefault(item => item.Code == code)
            ?? throw new AppException(500, "Справочник статусов не заполнен");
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
            Status = item.Status?.Code ?? "",
            AssigneeUserId = item.AssigneeUserId
        };
    }
}
