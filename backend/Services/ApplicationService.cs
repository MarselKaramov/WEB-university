using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class ApplicationService : IApplicationService
{
    private static readonly HashSet<string> Statuses = ["New", "InProgress", "Closed", "Cancelled"];

    private readonly List<Application> _items = [];
    private readonly ILogger<ApplicationService> _logger;
    private int _nextId = 1;

    public ApplicationService(ILogger<ApplicationService> logger)
    {
        _logger = logger;
    }

    public List<ApplicationResponse> GetAll()
    {
        return _items.Select(ToResponse).ToList();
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
            var item = new Application
            {
                Id = _nextId,
                Number = _nextId,
                Title = title,
                Description = description,
                PostId = request.PostId,
                Status = "New",
                AssigneeUserId = null
            };

            _nextId++;
            _items.Add(item);
            return ToResponse(item);
        }
        catch (Exception ex) when (ex is not AppException)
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

        item.AssigneeUserId = request.AssigneeUserId;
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
        return ToResponse(item);
    }

    private Application Find(int id)
    {
        return _items.FirstOrDefault(item => item.Id == id)
            ?? throw new AppException(404, "Заявка не найдена");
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
