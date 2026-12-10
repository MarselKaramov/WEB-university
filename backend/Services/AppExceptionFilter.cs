using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace backend.Services;

public class AppExceptionFilter : IExceptionFilter
{
    private readonly ILogger<AppExceptionFilter> _logger;

    public AppExceptionFilter(ILogger<AppExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is AppException appError && appError.Status != StatusCodes.Status500InternalServerError)
        {
            context.Result = new ObjectResult(new { message = appError.Message })
            {
                StatusCode = appError.Status
            };
            context.ExceptionHandled = true;
            return;
        }

        if (context.Exception is not AppException)
        {
            _logger.LogError(
                "Request failed; path={Path}; error={Error}",
                context.HttpContext.Request.Path,
                context.Exception.GetType().Name);
        }

        context.Result = new ObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Внутренняя ошибка сервера",
            Detail = "Повторите попытку позже."
        })
        {
            StatusCode = StatusCodes.Status500InternalServerError,
            ContentTypes = { "application/problem+json" }
        };
        context.ExceptionHandled = true;
    }
}
