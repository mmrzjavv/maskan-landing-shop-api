using Carter;
using Carter.OpenApi;
using FluentValidation;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Common.Models;
using Landing.Application.Features.FormBuilder;
using Landing.Application.Features.FormBuilder.DTOs;
using Landing.Application.Features.FormBuilder.Validators;
using Landing.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using static Landing.Application.Features.FormBuilder.DTOs.FormDto;
using static Landing.Application.Features.FormBuilder.DTOs.FormSubmissionDto;

namespace Landing.Api.Endpoint.Modules;

public class FormsEndpoints : ICarterModule
{
    private string GetCurrentUserId(HttpContext httpContext)
    {
        return httpContext.Items["UserId"]?.ToString() ?? "Anonymous";
    }

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/forms")
            .WithTags("Forms")
            .IncludeInOpenApi();

        // Form CRUD
        group.MapPost("/", CreateForm).AllowAnonymous();
        group.MapGet("/", GetAllForms).AllowAnonymous();
        group.MapGet("/{id:guid}", GetForm).AllowAnonymous();
        group.MapPut("/{id:guid}", UpdateForm)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.SystemAdministrator)));
        group.MapDelete("/{id:guid}", DeleteForm)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.SystemAdministrator)));

        // Form submission
        group.MapPost("/{id:guid}/submit", SubmitForm)
            .Accepts<SubmitFormJsonDto>("application/json")
            .Produces<OperationResult<object>>()
            .AllowAnonymous();

        group.MapGet("/{id:guid}/submissions", GetAllSubmissions).AllowAnonymous();

        // Delete operations
        group.MapDelete("/fields/{id:guid}", DeleteFormField)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.SystemAdministrator)));
        group.MapDelete("/validation-rules/{id:guid}", DeleteValidationRule)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.SystemAdministrator)));

        // FormSubmission CRUD
        group.MapGet("/submissions/{id:guid}", GetSubmission).AllowAnonymous();
        group.MapPut("/submissions/{id:guid}", UpdateSubmission)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.SystemAdministrator)));
        group.MapDelete("/submissions/{id:guid}", DeleteSubmission)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.SystemAdministrator)));

        // Form filtering
        group.MapPost("/filter", FilterForms).AllowAnonymous();
        group.MapPost("/{id:guid}/filter", FilterSubmissionsByFormId).AllowAnonymous();
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success
            ? Results.Json(result, statusCode: (int)result.Status)
            : Results.Ok(result);
    }

    private IResult CreateValidationErrorResponse(List<FluentValidation.Results.ValidationFailure> errors)
    {
        var errorDict = errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );

        var errorMessages = errors.Select(e => e.ErrorMessage).ToList();
        var combinedMessage = string.Join(" | ", errorMessages);

        var op = new OperationResult<object>("ValidationError");
        var response = op.Failed(combinedMessage, null, HttpStatusCode.BadRequest);

        return Results.Json(new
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
            ValidationErrors = errorDict
        }, statusCode: (int)HttpStatusCode.BadRequest);
    }

    // Form CRUD
    private async Task<IResult> CreateForm(
        [FromServices] IForm formService,
        [FromServices] ILoggingService loggingService,
        [FromServices] IValidator<CreateFormDto> validator,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] CreateFormDto? createForm)
    {
        if (createForm == null)
        {
            var op = new OperationResult<object>("CreateForm");
            return Results.Json(op.Failed("بدنه درخواست نمی‌تواند خالی باشد", null, HttpStatusCode.BadRequest),
                statusCode: (int)HttpStatusCode.BadRequest);
        }

        var validationResult = await validator.ValidateAsync(createForm);
        if (!validationResult.IsValid)
        {
            return CreateValidationErrorResponse(validationResult.Errors.ToList());
        }

        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "CreateForm", "Form", null, $"Title: {createForm.Title}");

        var result = await formService.CreateFormAsync(createForm);
        return HandleResult(result);
    }

    private async Task<IResult> GetAllForms(
        [FromServices] IForm formService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 10,
        [FromQuery] FormCategory? formCategory = null)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetAllForms", "Form", null,
            $"Take: {take}, Skip: {skip}, FormCategory: {formCategory}");

        var result = await formService.GetAllFormsAsync(skip, take, formCategory);
        return HandleResult(result);
    }

    private async Task<IResult> GetForm(
        [FromServices] IForm formService,
        [FromRoute] Guid id)
    {
        var result = await formService.GetFormAsync(id);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateForm(
        [FromServices] IForm formService,
        [FromServices] ILoggingService loggingService,
        [FromServices] IValidator<UpdateFormDto> validator,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id,
        [FromBody] UpdateFormDto? updateForm)
    {
        if (updateForm == null)
        {
            var op = new OperationResult<object>("UpdateForm");
            return Results.Json(op.Failed("بدنه درخواست نمی‌تواند خالی باشد", null, HttpStatusCode.BadRequest),
                statusCode: (int)HttpStatusCode.BadRequest);
        }

        var validationResult = await validator.ValidateAsync(updateForm);
        if (!validationResult.IsValid)
        {
            return CreateValidationErrorResponse(validationResult.Errors.ToList());
        }

        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "UpdateForm", "Form", id.ToString(),
            $"Title: {updateForm.Title}");

        var result = await formService.UpdateFormAsync(id, updateForm);
        return HandleResult(result);
    }

    private async Task<IResult> DeleteForm(
        [FromServices] IForm formService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "DeleteForm", "Form", id.ToString(), null);

        var result = await formService.DeleteFormAsync(id);
        return HandleResult(result);
    }

    // Form submission
    private async Task<IResult> SubmitForm(
        [FromServices] IForm formService,
        [FromServices] IValidator<SubmitFormJsonDto> validator,
        [FromRoute] Guid id,
        [FromBody] SubmitFormJsonDto? submitForm)
    {
        try
        {
            if (submitForm == null)
            {
                var op = new OperationResult<object>("SubmitForm");
                return Results.Json(op.Failed("بدنه درخواست نمی‌تواند خالی باشد. لطفا مطمئن شوید که درخواست به صورت JSON معتبر ارسال شده است.", null, HttpStatusCode.BadRequest),
                    statusCode: (int)HttpStatusCode.BadRequest);
            }

            // Ensure Values list is not null
            if (submitForm.Values == null)
            {
                submitForm.Values = new List<FormValueDto>();
            }

            // The Value property setter automatically converts numbers to strings,
            // but we need to ensure all values are properly set
            foreach (var value in submitForm.Values)
            {
                if (value.Value != null)
                {
                    // Re-assign to trigger the setter conversion (in case it wasn't triggered during deserialization)
                    value.Value = value.Value;
                }
            }

            if (!submitForm.Values.Any())
            {
                var op = new OperationResult<object>("SubmitForm");
                return Results.Json(op.Failed("مقادیر فرم الزامی است. حداقل یک مقدار باید برای فرم ارسال شود.", null, HttpStatusCode.BadRequest),
                    statusCode: (int)HttpStatusCode.BadRequest);
            }

            var validationResult = await validator.ValidateAsync(submitForm);
            if (!validationResult.IsValid)
            {
                return CreateValidationErrorResponse(validationResult.Errors.ToList());
            }

            // Convert FormValueDto objects, ensuring Value is a string
            var convertedValues = submitForm.Values.Select(v => new FormValueDto
            {
                FieldName = v.FieldName,
                Value = v.Value?.ToString() ?? null
            }).ToList();

            var dto = new SubmitFormDto
            {
                Values = convertedValues,
                Files = submitForm.Files?.Select(f => new FormFileInfoDto
                {
                    FieldName = f.FieldName,
                    FileName = f.FileName
                }).ToList()
            };

            var result = await formService.SubmitFormAsync(id, dto);
            return HandleResult(result);
        }
        catch (Exception ex)
        {
            var op = new OperationResult<object>("SubmitForm");
            return Results.Json(op.Failed("خطا در پردازش درخواست", ex.Message, HttpStatusCode.BadRequest),
                statusCode: (int)HttpStatusCode.BadRequest);
        }
    }

    private async Task<IResult> GetAllSubmissions(
        [FromServices] IForm formService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 10)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetAllSubmissions", "Form", id.ToString(),
            $"Take: {take}, Skip: {skip}");

        var result = await formService.GetAllSubmissionsAsync(id, skip, take);
        return HandleResult(result);
    }

    // Delete operations
    private async Task<IResult> DeleteFormField(
        [FromServices] IForm formService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "DeleteFormField", "FormField", id.ToString(), null);

        var result = await formService.DeleteFormFieldAsync(id);
        return HandleResult(result);
    }

    private async Task<IResult> DeleteValidationRule(
        [FromServices] IForm formService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "DeleteValidationRule", "FieldValidationRule", id.ToString(),
            null);

        var result = await formService.DeleteValidationRuleAsync(id);
        return HandleResult(result);
    }

    // FormSubmission CRUD
    private async Task<IResult> GetSubmission(
        [FromServices] IForm formService,
        [FromRoute] Guid id)
    {
        var result = await formService.GetSubmissionAsync(id);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateSubmission(
        [FromServices] IForm formService,
        [FromServices] ILoggingService loggingService,
        [FromServices] IValidator<UpdateSubmissionDto> validator,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id,
        [FromBody] UpdateSubmissionDto? updateSubmission)
    {
        if (updateSubmission == null)
        {
            var op = new OperationResult<object>("UpdateSubmission");
            return Results.Json(op.Failed("بدنه درخواست نمی‌تواند خالی باشد", null, HttpStatusCode.BadRequest),
                statusCode: (int)HttpStatusCode.BadRequest);
        }

        var validationResult = await validator.ValidateAsync(updateSubmission);
        if (!validationResult.IsValid)
        {
            return CreateValidationErrorResponse(validationResult.Errors.ToList());
        }

        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "UpdateSubmission", "FormSubmission", id.ToString(), null);

        var result = await formService.UpdateSubmissionAsync(id, updateSubmission);
        return HandleResult(result);
    }

    private async Task<IResult> DeleteSubmission(
        [FromServices] IForm formService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "DeleteSubmission", "FormSubmission", id.ToString(), null);

        var result = await formService.DeleteSubmissionAsync(id);
        return HandleResult(result);
    }

    private async Task<IResult> FilterForms(
        [FromServices] IForm formService,
        [FromServices] ILoggingService loggingService,
        [FromServices] IValidator<FilterFormDto> validator,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] FilterFormDto? filterDto)
    {
        if (filterDto == null)
        {
            var op = new OperationResult<object>("FilterForms");
            return Results.Json(op.Failed("بدنه درخواست نمی‌تواند خالی باشد", null, HttpStatusCode.BadRequest),
                statusCode: (int)HttpStatusCode.BadRequest);
        }

        var validationResult = await validator.ValidateAsync(filterDto);
        if (!validationResult.IsValid)
        {
            return CreateValidationErrorResponse(validationResult.Errors.ToList());
        }

        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        var filterInfo = $"FullText: {filterDto.FullTextSearch}, FieldFilters: {filterDto.FieldFilters?.Count ?? 0}";
        loggingService.LogDataAccess(currentUserId, "FilterForms", "Form", null, filterInfo);

        var result = await formService.FilterFormsAsync(filterDto);
        return HandleResult(result);
    }

    private async Task<IResult> FilterSubmissionsByFormId(
        [FromServices] IForm formService,
        [FromServices] ILoggingService loggingService,
        [FromServices] IValidator<FilterFormDto> validator,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id,
        [FromBody] FilterFormDto? filterDto)
    {
        if (filterDto == null)
        {
            var op = new OperationResult<object>("FilterSubmissionsByFormId");
            return Results.Json(op.Failed("بدنه درخواست نمی‌تواند خالی باشد", null, HttpStatusCode.BadRequest),
                statusCode: (int)HttpStatusCode.BadRequest);
        }

        var validationResult = await validator.ValidateAsync(filterDto);
        if (!validationResult.IsValid)
        {
            return CreateValidationErrorResponse(validationResult.Errors.ToList());
        }

        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        var filterInfo = $"FormId: {id}, FullText: {filterDto.FullTextSearch}, FieldFilters: {filterDto.FieldFilters?.Count ?? 0}";
        loggingService.LogDataAccess(currentUserId, "FilterSubmissionsByFormId", "Form", id.ToString(), filterInfo);

        var result = await formService.FilterSubmissionsByFormIdAsync(id, filterDto);
        return HandleResult(result);
    }
}