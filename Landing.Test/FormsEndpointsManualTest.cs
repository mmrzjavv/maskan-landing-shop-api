using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Landing.Api;
using Landing.Application.Features.FormBuilder.DTOs;
using Landing.Domain.Entities.FormBuilder;
using Landing.Domain.Enums;
using Landing.Infrastructure.Data.Context;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static Landing.Application.Features.FormBuilder.DTOs.FormDto;
using static Landing.Application.Features.FormBuilder.DTOs.FormSubmissionDto;

namespace Landing.Test;

/// <summary>
/// Manual test to create a form and submit it, then check database records
/// Run this test to verify the endpoints work end-to-end
/// </summary>
public class FormsEndpointsManualTest : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly IServiceScope _scope;
    private readonly LandingContext _dbContext;

    public FormsEndpointsManualTest(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
        
        _scope = _factory.Services.CreateScope();
        _dbContext = _scope.ServiceProvider.GetRequiredService<LandingContext>();
    }

    public void Dispose()
    {
        _scope?.Dispose();
    }

    [Fact]
    public async Task CheckExistingFormsAndSubmissions()
    {
        // Check existing forms in database
        var existingForms = await _dbContext.Forms
            .AsNoTracking()
            .Include(f => f.Fields)
            .ThenInclude(f => f.ValidationRules)
            .OrderByDescending(f => f.CreateDate)
            .ToListAsync();

        Console.WriteLine($"\n=== EXISTING FORMS IN DATABASE ===");
        Console.WriteLine($"Total Forms: {existingForms.Count}\n");

        foreach (var form in existingForms)
        {
            Console.WriteLine($"Form ID: {form.Id}");
            Console.WriteLine($"Title: {form.Title}");
            Console.WriteLine($"Category: {form.Category}");
            Console.WriteLine($"Fields Count: {form.Fields.Count}");
            Console.WriteLine($"Created: {form.CreateDate}");
            Console.WriteLine("---");
        }

        // Check existing submissions
        var existingSubmissions = await _dbContext.FormSubmissions
            .AsNoTracking()
            .Include(s => s.Values)
            .OrderByDescending(s => s.SubmittedAt)
            .ToListAsync();

        Console.WriteLine($"\n=== EXISTING SUBMISSIONS IN DATABASE ===");
        Console.WriteLine($"Total Submissions: {existingSubmissions.Count}\n");

        foreach (var submission in existingSubmissions)
        {
            Console.WriteLine($"Submission ID: {submission.Id}");
            Console.WriteLine($"Form ID: {submission.FormId}");
            Console.WriteLine($"Submitted At: {submission.SubmittedAt}");
            Console.WriteLine($"Values Count: {submission.Values.Count}");
            foreach (var value in submission.Values)
            {
                Console.WriteLine($"  - {value.FieldName}: {value.Value}");
            }
            Console.WriteLine("---");
        }

        // Assertions
        existingForms.Should().NotBeNull();
        existingSubmissions.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateFormAndSubmit_EndToEndTest()
    {
        // Step 1: Create a form
        var createFormDto = new CreateFormDto
        {
            Title = $"Test Form - {DateTime.UtcNow:yyyyMMddHHmmss}",
            Description = "A test form created for manual testing",
            Category = FormCategory.Annuity,
            Fields = new List<CreateFormFieldDto>
            {
                new()
                {
                    Label = "Full Name",
                    FieldName = "fullName",
                    FieldType = FieldType.Text,
                    IsRequired = true,
                    Order = 1,
                    ValidationRules = new List<CreateValidationRuleDto>
                    {
                        new() { RuleType = ValidationRuleType.MinLength, Value = "3" },
                        new() { RuleType = ValidationRuleType.MaxLength, Value = "100" }
                    }
                },
                new()
                {
                    Label = "Email",
                    FieldName = "email",
                    FieldType = FieldType.Text,
                    IsRequired = true,
                    Order = 2,
                    ValidationRules = new List<CreateValidationRuleDto>
                    {
                        new() { RuleType = ValidationRuleType.RegexPattern, Value = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$" }
                    }
                },
                new()
                {
                    Label = "Age",
                    FieldName = "age",
                    FieldType = FieldType.Number,
                    IsRequired = false,
                    Order = 3,
                    ValidationRules = new List<CreateValidationRuleDto>
                    {
                        new() { RuleType = ValidationRuleType.MinValue, Value = "18" },
                        new() { RuleType = ValidationRuleType.MaxValue, Value = "100" }
                    }
                },
                new()
                {
                    Label = "Message",
                    FieldName = "message",
                    FieldType = FieldType.TextArea,
                    IsRequired = false,
                    Order = 4
                }
            }
        };

        Console.WriteLine("\n=== STEP 1: Creating Form ===");
        var createResponse = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        createResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var createContent = await createResponse.Content.ReadAsStringAsync();
        Console.WriteLine($"Create Response: {createContent}");

        // Get the form ID from database
        await Task.Delay(500); // Wait for database commit
        var createdForm = await _dbContext.Forms
            .AsNoTracking()
            .OrderByDescending(f => f.CreateDate)
            .FirstOrDefaultAsync(f => f.Title == createFormDto.Title);

        createdForm.Should().NotBeNull("Form should be created in database");
        var formId = createdForm!.Id;
        Console.WriteLine($"Created Form ID: {formId}");

        // Step 2: Get the form
        Console.WriteLine("\n=== STEP 2: Getting Form ===");
        var getResponse = await _client.GetAsync($"/api/forms/{formId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var getContent = await getResponse.Content.ReadAsStringAsync();
        Console.WriteLine($"Get Response: {getContent}");

        // Step 3: Submit the form with valid data
        Console.WriteLine("\n=== STEP 3: Submitting Form (Valid Data) ===");
        var formData = new MultipartFormDataContent
        {
            { new StringContent("John Doe"), "fullName" },
            { new StringContent("john.doe@example.com"), "email" },
            { new StringContent("25"), "age" },
            { new StringContent("This is a test message"), "message" }
        };

        var submitResponse = await _client.PostAsync($"/api/forms/{formId}/submit", formData);
        submitResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var submitContent = await submitResponse.Content.ReadAsStringAsync();
        Console.WriteLine($"Submit Response: {submitContent}");

        // Step 4: Get all submissions
        Console.WriteLine("\n=== STEP 4: Getting All Submissions ===");
        await Task.Delay(500); // Wait for database commit
        var submissionsResponse = await _client.GetAsync($"/api/forms/{formId}/submissions");
        submissionsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var submissionsContent = await submissionsResponse.Content.ReadAsStringAsync();
        Console.WriteLine($"Submissions Response: {submissionsContent}");

        // Step 5: Verify in database
        Console.WriteLine("\n=== STEP 5: Verifying in Database ===");
        var submission = await _dbContext.FormSubmissions
            .AsNoTracking()
            .Include(s => s.Values)
            .OrderByDescending(s => s.SubmittedAt)
            .FirstOrDefaultAsync(s => s.FormId == formId);

        submission.Should().NotBeNull("Submission should exist in database");
        submission!.Values.Should().HaveCount(4, "Should have 4 form values");
        
        Console.WriteLine($"Submission ID: {submission.Id}");
        Console.WriteLine($"Form ID: {submission.FormId}");
        Console.WriteLine($"Submitted At: {submission.SubmittedAt}");
        foreach (var value in submission.Values)
        {
            Console.WriteLine($"  - {value.FieldName}: {value.Value}");
        }

        // Step 6: Test validation - submit with invalid data
        Console.WriteLine("\n=== STEP 6: Testing Validation (Invalid Email) ===");
        var invalidFormData = new MultipartFormDataContent
        {
            { new StringContent("John Doe"), "fullName" },
            { new StringContent("invalid-email"), "email" } // Invalid email
        };

        var invalidSubmitResponse = await _client.PostAsync($"/api/forms/{formId}/submit", invalidFormData);
        invalidSubmitResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var invalidSubmitContent = await invalidSubmitResponse.Content.ReadAsStringAsync();
        Console.WriteLine($"Invalid Submit Response: {invalidSubmitContent}");
        invalidSubmitContent.Should().Contain("فرمت");

        // Step 7: Test validation - missing required field
        Console.WriteLine("\n=== STEP 7: Testing Validation (Missing Required Field) ===");
        var missingFieldData = new MultipartFormDataContent
        {
            { new StringContent("john.doe@example.com"), "email" }
            // Missing required "fullName" field
        };

        var missingFieldResponse = await _client.PostAsync($"/api/forms/{formId}/submit", missingFieldData);
        missingFieldResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var missingFieldContent = await missingFieldResponse.Content.ReadAsStringAsync();
        Console.WriteLine($"Missing Field Response: {missingFieldContent}");
        missingFieldContent.Should().Contain("الزامی");

        Console.WriteLine("\n=== ALL TESTS PASSED ===");
    }
}

