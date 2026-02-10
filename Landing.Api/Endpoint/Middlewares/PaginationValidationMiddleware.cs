using System.Text.Json;
using Landing.Application.Common.Models;

namespace Landing.Api.Endpoint.Middlewares;
public class PaginationValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PaginationValidationMiddleware> _logger;
    private const int MaxTakeValue = 200;
    private const int MinTakeValue = 1;
    private const int MinSkipValue = 0;
    private const string SkipParameterName = "Skip";
    private const string TakeParameterName = "Take";
    private const string ContentType = "application/json";
    public PaginationValidationMiddleware(RequestDelegate next, ILogger<PaginationValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        var query = context.Request.Query;
        var skipValue = query[SkipParameterName].FirstOrDefault();
        var takeValue = query[TakeParameterName].FirstOrDefault();
        if (!string.IsNullOrEmpty(skipValue) || !string.IsNullOrEmpty(takeValue))
        {
            if (skipValue != null && !IsValidSkip(skipValue, out int skip))
            {
                _logger.LogWarning("Invalid 'Skip' parameter value: {SkipValue}", skipValue);
                await WriteErrorResponse(
                    context,
                    new OperationResult<object>("PaginationValidation").Failed("مقدار 'Skip' به درستی وارد نشده است.")
                );
                return;
            }
            if (takeValue != null && !IsValidTake(takeValue, out int take))
            {
                _logger.LogWarning("Invalid 'Take' parameter value: {TakeValue}", takeValue);
                await WriteErrorResponse(
                    context,
                    new OperationResult<object>("PaginationValidation").Failed("مقدار 'Take' باید بین ۱ و ۱۰۰ باشد.")
                );
                return;
            }
        }
        await _next(context);
    }
    private bool IsValidSkip(string skipValue, out int skip)
    {
        return int.TryParse(skipValue, out skip) && skip >= MinSkipValue;
    }
    private bool IsValidTake(string takeValue, out int take)
    {
        return int.TryParse(takeValue, out take) && take >= MinTakeValue && take < MaxTakeValue;
    }
    private static async Task WriteErrorResponse(HttpContext context, OperationResult<object> operationResult)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = ContentType;
        await context.Response.WriteAsync(JsonSerializer.Serialize(operationResult));
    }
}