namespace LoanApi.Api.Middleware;

using System.Net;
using System.Text.Json;
using LoanApi.Application.Common.Exceptions;
using LoanApi.Application.Interfaces.Services;

/// <summary>
/// exception handling space aris es da JSON is errorebic aq ganixileba
/// response with the correct HTTP status code. Clienttan Dauhendlavi Araferi Ar midis.
/// rogorc raw exception/stack tracebi.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title) = exception switch
        {
            ValidationAppException => (HttpStatusCode.BadRequest, "Validation failed"),
            UnauthorizedAppException => (HttpStatusCode.Unauthorized, "Unauthorized"),
            ForbiddenAppException => (HttpStatusCode.Forbidden, "Forbidden"),
            NotFoundException => (HttpStatusCode.NotFound, "Not found"),
            ConflictAppException => (HttpStatusCode.Conflict, "Conflict"),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred")
        };

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}",
                context.Request.Method, context.Request.Path);

            try
            {
                var appLogger = context.RequestServices.GetService(typeof(IAppLogger)) as IAppLogger;
                if (appLogger is not null)
                {
                    await appLogger.LogErrorAsync(
                        $"Unhandled exception on {context.Request.Method} {context.Request.Path}",
                        exception);
                }
            }
            catch
            {
                //   logging failurebi rom arasdros chaenacvlos original error responsebsebs.
            }
        }

        var payload = new
        {
            title,
            status = (int)statusCode,
            errors = exception is ValidationAppException validationEx ? validationEx.Errors : null,
            detail = statusCode == HttpStatusCode.InternalServerError ? "An unexpected error occurred." : exception.Message,
            traceId = context.TraceIdentifier
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }
}
