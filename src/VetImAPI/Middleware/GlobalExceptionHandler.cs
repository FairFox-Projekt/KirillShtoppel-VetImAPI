using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VetImAPI.Exceptions;

namespace VetImAPI.Middleware;

//Обработка ошибок (формат ProblemDetails)
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetails = problemDetails;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        //Статус и заголовок по типу исключения
        var (status, title) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Ресурс не найден"),
            BusinessRuleException => (StatusCodes.Status400BadRequest, "Нарушено бизнес-правило"),
            ConflictException => (StatusCodes.Status409Conflict, "Конфликт данных"),
            _ => (StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера")
        };

        //Логирование
        if (status == StatusCodes.Status500InternalServerError)
            _logger.LogError(exception, "Необработанная ошибка: {Path}", context.Request.Path);
        else
            _logger.LogWarning("{Title}: {Message}", title, exception.Message);

        //Ответ клиенту
        context.Response.StatusCode = status;
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status == StatusCodes.Status500InternalServerError
                    ? "Произошла непредвиденная ошибка."
                    : exception.Message,
                Instance = context.Request.Path
            }
        });
    }
}
