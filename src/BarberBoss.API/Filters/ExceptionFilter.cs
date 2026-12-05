using BarberBoss.Communication.Responses;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionBase;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BarberBoss.API.Filters;

public class ExceptionFilter(ILogger<ExceptionFilter> logger) : IExceptionFilter
{
    private readonly ILogger<ExceptionFilter> _logger = logger;

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is BarberBossException)
        {
            HandleProjectExceptions(context);
        }
        else
        {
            ThrowUnknowError(context);
        }
    }

    private void HandleProjectExceptions(ExceptionContext context)
    {
        var exception = (BarberBossException)context.Exception;

        _logger.LogWarning(
            "Handled application exception {ExceptionType} with status code {StatusCode} on {HttpMethod} {RequestPath}",
            exception.GetType().Name,
            exception.StatusCode,
            context.HttpContext.Request.Method,
            context.HttpContext.Request.Path);

        var errorResponse = new ObjectResult(new ResponseErrorJson(exception.GetErrors()));

        context.HttpContext.Response.StatusCode = exception.StatusCode;
        context.Result = errorResponse;
    }

    private void ThrowUnknowError(ExceptionContext context)
    {
        _logger.LogError(
            context.Exception,
            "Unhandled exception while processing {HttpMethod} {RequestPath}. TraceId: {TraceId}",
            context.HttpContext.Request.Method,
            context.HttpContext.Request.Path,
            context.HttpContext.TraceIdentifier);

        var errorResponse = new ObjectResult(new ResponseErrorJson(ResourceErrorMessages.UNKOWN_ERROR));

        context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Result = errorResponse;
    }
}
