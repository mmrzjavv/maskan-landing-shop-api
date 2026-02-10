using System.Net;
using FluentValidation;
using Landing.Application.Common.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace Landing.Api.Endpoint.Middlewares;

public class ValidationErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private const string ContentType = "application/json";

    public ValidationErrorHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException validationException)
        {
            await HandleValidationExceptionAsync(context, validationException);
        }
    }

    private async Task HandleValidationExceptionAsync(HttpContext context, ValidationException exception)
    {
        context.Response.ContentType = ContentType;
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

        var errors = exception.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );

        var errorMessages = exception.Errors.Select(e => e.ErrorMessage).ToList();
        var combinedMessage = string.Join(" | ", errorMessages);

        var response = new OperationResult<object>("ValidationError")
            .Failed(combinedMessage, exception.Message, HttpStatusCode.BadRequest);

        // Add validation errors to the response
        var responseJson = JsonConvert.SerializeObject(new
        {
            response.Success,
            response.OperationName,
            response.Message,
            response.ExMessage,
            response.OperationDate,
            Status = (int)response.Status,
            response.Object,
            response.List,
            response.TotalCount,
            ValidationErrors = errors
        });

        await context.Response.WriteAsync(responseJson);
    }
}

