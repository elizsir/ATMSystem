using System.Net;
using System.Text.Json;
using Application.Exceptions;
using Core.Exceptions;

namespace ATMSystem.Presentation.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            NegativeBalanceException => (HttpStatusCode.BadRequest, exception.Message),
            UnknownOperationType => (HttpStatusCode.BadRequest, exception.Message),    
            AccountNotFoundException => (HttpStatusCode.NotFound, exception.Message),   
            SessionNotFoundException => (HttpStatusCode.Unauthorized, exception.Message),
            UnauthorizedException => (HttpStatusCode.Unauthorized, exception.Message),
            _ => (HttpStatusCode.InternalServerError, "Internal server error")
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            StatusCode = context.Response.StatusCode,
            Message = message
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}