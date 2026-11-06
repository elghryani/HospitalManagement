using HospitalManagement.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace HospitalManagement.Api.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var (statusCode, _, _, _) = MapException(ex);
            LogException(context, ex, statusCode);
            await HandleExceptionAsync(context, ex);
        }
    }

    private void LogException(HttpContext context, Exception exception, int statusCode)
    {
        var path = context.Request.Path;
        var method = context.Request.Method;
        var traceId = context.TraceIdentifier;

        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "Unhandled exception. Status: {StatusCode}, Path: {Path}, Method: {Method}, TraceId: {TraceId}",
                statusCode,
                path,
                method,
                traceId);
        }
        else
        {
            _logger.LogWarning(
                exception,
                "Handled exception. Status: {StatusCode}, Path: {Path}, Method: {Method}, TraceId: {TraceId}",
                statusCode,
                path,
                method,
                traceId);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail, errors) = MapException(exception);

        if (statusCode >= 500 && !_environment.IsDevelopment())
        {
            detail = "An unexpected error occurred. Please try again later.";
        }

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = statusCode;

        if (errors is not null)
        {
            var validationProblem = new ValidationProblemDetails(errors)
            {
                Title = title,
                Status = statusCode,
                Detail = detail,
                Instance = context.Request.Path
            };
            await context.Response.WriteAsJsonAsync(validationProblem);
            return;
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private static (int statusCode, string title, string detail, IDictionary<string, string[]>? errors) MapException(
        Exception exception)
    {
        var statusCode = (int)HttpStatusCode.InternalServerError;
        var title = "Internal Server Error";
        var detail = exception.Message;
        IDictionary<string, string[]>? errors = null;

        switch (exception)
        {
            case NotFoundException:
                statusCode = (int)HttpStatusCode.NotFound;
                title = "Resource Not Found";
                break;

            case FluentValidation.ValidationException validationEx:
                statusCode = (int)HttpStatusCode.BadRequest;
                title = "Validation Error";
                detail = "One or more validation errors occurred.";
                errors = validationEx.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).ToArray());
                break;

            case UnauthorizedAccessException:
                statusCode = (int)HttpStatusCode.Unauthorized;
                title = "Unauthorized Access";
                detail = "You do not have permission to access this resource.";
                break;

            case UnauthorizedException unauthorizedEx:
                statusCode = unauthorizedEx.statusCode;
                title = "Unauthorized";
                detail = unauthorizedEx.Message;
                break;

            case BadRequestException badRequestEx:
                statusCode = badRequestEx.statusCode;
                title = "Bad Request";
                detail = badRequestEx.Message;
                break;

            case DuplicatePhoneNumberException duplicateEx:
                statusCode = duplicateEx.statusCode;
                title = "Duplicate Phone Number";
                detail = duplicateEx.Message;
                break;

            case BaseException baseEx:
                statusCode = baseEx.statusCode;
                title = "Request Error";
                detail = baseEx.Message;
                break;
        }

        return (statusCode, title, detail, errors);
    }
}
