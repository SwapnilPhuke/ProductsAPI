using ProductsAPI.Application.DTOs.Common;
using ProductsAPI.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace ProductsAPI.API.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        ApiResponseDto<object> response;

        switch (exception)
        {
            case NotFoundException notFound:
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                response = ApiResponseDto<object>.FailureResult(notFound.Message);
                break;

            case Domain.Exceptions.ValidationException validation:
                context.Response.StatusCode = (int)HttpStatusCode.UnprocessableEntity;
                response = ApiResponseDto<object>.FailureResult(validation.Message, validation.Errors);
                break;

            case UnauthorizedException unauthorized:
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                response = ApiResponseDto<object>.FailureResult(unauthorized.Message);
                break;

            case ForbiddenException forbidden:
                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                response = ApiResponseDto<object>.FailureResult(forbidden.Message);
                break;

            case DomainException domain:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                response = ApiResponseDto<object>.FailureResult(domain.Message);
                break;

            default:
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                response = ApiResponseDto<object>.FailureResult(
                    "An unexpected error occurred. Please try again later.");
                break;
        }

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
