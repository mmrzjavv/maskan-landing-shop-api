using System.Net;
using Landing.Application.Common.Models;
using Newtonsoft.Json;

namespace Landing.Api.Endpoint.Middlewares;
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private const string DefaultErrorMessage = "An error occurred while processing your request.";
    private const string ContentType = "application/json";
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
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = ContentType;
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        var response = new OperationResult<object>(DefaultErrorMessage)
            .Failed("خطای شناسایی نشده", exception.Message);
        using var writer = new StringWriter();
        using var jsonWriter = new JsonTextWriter(writer);
        var serializer = new JsonSerializer();
        serializer.Serialize(jsonWriter, response);
        await context.Response.WriteAsync(writer.ToString());
    }
}