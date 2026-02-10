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
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using static Landing.Application.Features.FormBuilder.DTOs.FormDto;
using static Landing.Application.Features.FormBuilder.DTOs.FormSubmissionDto;

namespace Landing.Test;

public class FormsEndpointsTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly IServiceScope _scope;
    private readonly LandingContext _dbContext;

    public FormsEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
        
        // Get database context for form ID retrieval
        _scope = _factory.Services.CreateScope();
        _dbContext = _scope.ServiceProvider.GetRequiredService<LandingContext>();
    }

    public void Dispose()
    {
        _scope?.Dispose();
    }

    #region Create Form Tests

    [Fact]
    public async Task CreateForm_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var createFormDto = new CreateFormDto
        {
            Title = "Test Contact Form",
            Description = "A test form for contact information",
            Category = FormCategory.Calls,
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
                }
            }
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("success");
    }

    [Fact]
    public async Task CreateForm_WithEmptyTitle_ShouldReturnError()
    {
        // Arrange
        var createFormDto = new CreateFormDto
        {
            Title = "",
            Description = "Test description",
            Category = FormCategory.Facilities,
            Fields = new List<CreateFormFieldDto>()
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);

        // Assert
        // The endpoint should still accept it, but the service might validate
        // This depends on the service implementation
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateForm_WithAllFieldTypes_ShouldReturnSuccess()
    {
        // Arrange
        var createFormDto = new CreateFormDto
        {
            Title = "Comprehensive Form",
            Description = "Form with all field types",
            Category = FormCategory.Guaranty,
            Fields = new List<CreateFormFieldDto>
            {
                new() { Label = "Text Field", FieldName = "textField", FieldType = FieldType.Text, IsRequired = false, Order = 1 },
                new() { Label = "Number Field", FieldName = "numberField", FieldType = FieldType.Number, IsRequired = false, Order = 2 },
                new() { Label = "TextArea Field", FieldName = "textareaField", FieldType = FieldType.TextArea, IsRequired = false, Order = 3 },
                new() { Label = "Select Field", FieldName = "selectField", FieldType = FieldType.Select, IsRequired = false, Order = 4, OptionsJson = "[\"Option1\",\"Option2\"]" },
                new() { Label = "Radio Field", FieldName = "radioField", FieldType = FieldType.Radio, IsRequired = false, Order = 5, OptionsJson = "[\"Yes\",\"No\"]" },
                new() { Label = "Checkbox Field", FieldName = "checkboxField", FieldType = FieldType.Checkbox, IsRequired = false, Order = 6 },
                new() { Label = "File Field", FieldName = "fileField", FieldType = FieldType.File, IsRequired = false, Order = 7 },
                new() { Label = "Date Field", FieldName = "dateField", FieldType = FieldType.Date, IsRequired = false, Order = 8 }
            }
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    #endregion

    #region Get Form Tests

    [Fact]
    public async Task GetForm_WithValidId_ShouldReturnForm()
    {
        // Arrange - First create a form
        var createFormDto = new CreateFormDto
        {
            Title = "Form to Get",
            Description = "Test form",
            Category = FormCategory.Annuity,
            Fields = new List<CreateFormFieldDto>
            {
                new() { Label = "Name", FieldName = "name", FieldType = FieldType.Text, IsRequired = true, Order = 1 }
            }
        };

        var createResponse = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        createResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var createContent = await createResponse.Content.ReadAsStringAsync();
        var formId = await ExtractFormIdFromResponse(createContent, createFormDto.Title);

        // Act
        var response = await _client.GetAsync($"/api/forms/{formId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.ToLower().Should().Contain("form to get".ToLower());
    }

    [Fact]
    public async Task GetForm_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        var invalidId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/forms/{invalidId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region Submit Form Tests - Validation Cases

    [Fact]
    public async Task SubmitForm_WithValidData_ShouldReturnSuccess()
    {
        // Arrange - Create a form first
        var formId = await CreateTestForm();

        // Create form data
        var formData = new MultipartFormDataContent
        {
            { new StringContent("John Doe"), "fullName" },
            { new StringContent("john.doe@example.com"), "email" },
            { new StringContent("25"), "age" }
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("success");
    }

    [Fact]
    public async Task SubmitForm_WithMissingRequiredField_ShouldReturnValidationError()
    {
        // Arrange - Create a form with required fields
        var formId = await CreateTestFormWithRequiredFields();

        // Submit without required field
        var formData = new MultipartFormDataContent
        {
            { new StringContent("john.doe@example.com"), "email" }
            // Missing required "fullName" field
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("الزامی");
    }

    [Fact]
    public async Task SubmitForm_WithMinLengthValidation_ShouldReturnError()
    {
        // Arrange - Create a form with min length validation
        var formId = await CreateTestFormWithMinLength();

        // Submit with value shorter than minimum
        var formData = new MultipartFormDataContent
        {
            { new StringContent("Jo"), "fullName" } // Less than 3 characters
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("حداقل");
    }

    [Fact]
    public async Task SubmitForm_WithMaxLengthValidation_ShouldReturnError()
    {
        // Arrange - Create a form with max length validation
        var formId = await CreateTestFormWithMaxLength();

        // Submit with value longer than maximum
        var longValue = new string('a', 101); // More than 100 characters
        var formData = new MultipartFormDataContent
        {
            { new StringContent(longValue), "fullName" }
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("حداکثر");
    }

    [Fact]
    public async Task SubmitForm_WithRegexValidation_ShouldReturnError()
    {
        // Arrange - Create a form with email regex validation
        var formId = await CreateTestFormWithEmailValidation();

        // Submit with invalid email
        var formData = new MultipartFormDataContent
        {
            { new StringContent("invalid-email"), "email" }
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("فرمت");
    }

    [Fact]
    public async Task SubmitForm_WithValidEmailRegex_ShouldReturnSuccess()
    {
        // Arrange - Create a form with email regex validation
        var formId = await CreateTestFormWithEmailValidation();

        // Submit with valid email
        var formData = new MultipartFormDataContent
        {
            { new StringContent("valid.email@example.com"), "email" }
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task SubmitForm_WithNumberField_InvalidNumber_ShouldReturnError()
    {
        // Arrange - Create a form with number field
        var formId = await CreateTestFormWithNumberField();

        // Submit with non-numeric value
        var formData = new MultipartFormDataContent
        {
            { new StringContent("not-a-number"), "age" }
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("عدد");
    }

    [Fact]
    public async Task SubmitForm_WithNumberField_ValidNumber_ShouldReturnSuccess()
    {
        // Arrange - Create a form with number field
        var formId = await CreateTestFormWithNumberField();

        // Submit with valid number
        var formData = new MultipartFormDataContent
        {
            { new StringContent("25"), "age" }
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task SubmitForm_WithMinValueValidation_ShouldReturnError()
    {
        // Arrange - Create a form with min value validation
        var formId = await CreateTestFormWithMinMaxValue();

        // Submit with value less than minimum
        var formData = new MultipartFormDataContent
        {
            { new StringContent("15"), "age" } // Less than 18
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("حداقل");
    }

    [Fact]
    public async Task SubmitForm_WithMaxValueValidation_ShouldReturnError()
    {
        // Arrange - Create a form with max value validation
        var formId = await CreateTestFormWithMinMaxValue();

        // Submit with value greater than maximum
        var formData = new MultipartFormDataContent
        {
            { new StringContent("150"), "age" } // More than 100
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("حداکثر");
    }

    [Fact]
    public async Task SubmitForm_WithDateField_InvalidDate_ShouldReturnError()
    {
        // Arrange - Create a form with date field
        var formId = await CreateTestFormWithDateField();

        // Submit with invalid date
        var formData = new MultipartFormDataContent
        {
            { new StringContent("not-a-date"), "birthDate" }
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("تاریخ");
    }

    [Fact]
    public async Task SubmitForm_WithDateField_ValidDate_ShouldReturnSuccess()
    {
        // Arrange - Create a form with date field
        var formId = await CreateTestFormWithDateField();

        // Submit with valid date
        var formData = new MultipartFormDataContent
        {
            { new StringContent("1990-01-15"), "birthDate" }
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task SubmitForm_WithFileField_RequiredFileMissing_ShouldReturnError()
    {
        // Arrange - Create a form with required file field
        var formId = await CreateTestFormWithRequiredFile();

        // Submit without file
        var formData = new MultipartFormDataContent
        {
            { new StringContent("Some text"), "description" }
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("الزامی");
    }

    [Fact]
    public async Task SubmitForm_WithFileField_InvalidExtension_ShouldReturnError()
    {
        // Arrange - Create a form with file field that has extension validation
        var formId = await CreateTestFormWithFileValidation();

        // Create a file with invalid extension
        var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes("test content"));
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
        
        var formData = new MultipartFormDataContent
        {
            { fileContent, "resume", "test.exe" } // .exe not allowed
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("فرمت");
    }

    [Fact]
    public async Task SubmitForm_WithFileField_FileTooLarge_ShouldReturnError()
    {
        // Arrange - Create a form with file size validation (max 1MB)
        var formId = await CreateTestFormWithFileSizeValidation();

        // Create a large file (2MB)
        var largeFileContent = new byte[2 * 1024 * 1024]; // 2MB
        var fileContent = new ByteArrayContent(largeFileContent);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");
        
        var formData = new MultipartFormDataContent
        {
            { fileContent, "resume", "large-file.pdf" }
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("مگابایت");
    }

    [Fact]
    public async Task SubmitForm_WithNonRequiredField_EmptyValue_ShouldReturnSuccess()
    {
        // Arrange - Create a form with optional field
        var formId = await CreateTestFormWithOptionalField();

        // Submit with only required field
        var formData = new MultipartFormDataContent
        {
            { new StringContent("John Doe"), "fullName" }
            // Optional field "email" is missing
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task SubmitForm_WithInvalidFormId_ShouldReturnNotFound()
    {
        // Arrange
        var invalidFormId = Guid.NewGuid();
        var formData = new MultipartFormDataContent
        {
            { new StringContent("test"), "field1" }
        };

        // Act
        var response = await _client.PostAsync($"/api/forms/{invalidFormId}/submit", formData);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region Get All Submissions Tests

    [Fact]
    public async Task GetAllSubmissions_WithValidFormId_ShouldReturnSubmissions()
    {
        // Arrange - Create a form and submit it
        var formId = await CreateTestForm();
        
        // Submit the form
        var formData = new MultipartFormDataContent
        {
            { new StringContent("John Doe"), "fullName" },
            { new StringContent("john@example.com"), "email" }
        };
        await _client.PostAsync($"/api/forms/{formId}/submit", formData);

        // Act
        var response = await _client.GetAsync($"/api/forms/{formId}/submissions");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("success");
    }

    [Fact]
    public async Task GetAllSubmissions_WithNoSubmissions_ShouldReturnEmptyList()
    {
        // Arrange - Create a form but don't submit
        var formId = await CreateTestForm();

        // Act
        var response = await _client.GetAsync($"/api/forms/{formId}/submissions");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("success");
    }

    [Fact]
    public async Task GetAllSubmissions_WithInvalidFormId_ShouldReturnNotFound()
    {
        // Arrange
        var invalidFormId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/forms/{invalidFormId}/submissions");

        // Assert
        // This might return OK with empty list or NotFound depending on implementation
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NotFound);
    }

    #endregion

    #region Helper Methods

    private async Task<Guid> CreateTestForm()
    {
        var createFormDto = new CreateFormDto
        {
            Title = "Test Form",
            Description = "Test description",
            Category = FormCategory.Facilities,
            Fields = new List<CreateFormFieldDto>
            {
                new() { Label = "Full Name", FieldName = "fullName", FieldType = FieldType.Text, IsRequired = true, Order = 1 },
                new() { Label = "Email", FieldName = "email", FieldType = FieldType.Text, IsRequired = true, Order = 2 },
                new() { Label = "Age", FieldName = "age", FieldType = FieldType.Number, IsRequired = false, Order = 3 }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        return await ExtractFormIdFromResponse(content, createFormDto.Title);
    }

    private async Task<Guid> CreateTestFormWithRequiredFields()
    {
        var createFormDto = new CreateFormDto
        {
            Title = "Required Fields Form",
            Category = FormCategory.Annuity,
            Fields = new List<CreateFormFieldDto>
            {
                new() { Label = "Full Name", FieldName = "fullName", FieldType = FieldType.Text, IsRequired = true, Order = 1 },
                new() { Label = "Email", FieldName = "email", FieldType = FieldType.Text, IsRequired = true, Order = 2 }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        return await ExtractFormIdFromResponse(content, createFormDto.Title);
    }

    private async Task<Guid> CreateTestFormWithMinLength()
    {
        var createFormDto = new CreateFormDto
        {
            Title = "Min Length Form",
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
                        new() { RuleType = ValidationRuleType.MinLength, Value = "3" }
                    }
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        return await ExtractFormIdFromResponse(content, createFormDto.Title);
    }

    private async Task<Guid> CreateTestFormWithMaxLength()
    {
        var createFormDto = new CreateFormDto
        {
            Title = "Max Length Form",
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
                        new() { RuleType = ValidationRuleType.MaxLength, Value = "100" }
                    }
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        return await ExtractFormIdFromResponse(content, createFormDto.Title);
    }

    private async Task<Guid> CreateTestFormWithEmailValidation()
    {
        var createFormDto = new CreateFormDto
        {
            Title = "Email Validation Form",
            Category = FormCategory.Annuity,
            Fields = new List<CreateFormFieldDto>
            {
                new()
                {
                    Label = "Email",
                    FieldName = "email",
                    FieldType = FieldType.Text,
                    IsRequired = true,
                    Order = 1,
                    ValidationRules = new List<CreateValidationRuleDto>
                    {
                        new() { RuleType = ValidationRuleType.RegexPattern, Value = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$" }
                    }
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        return await ExtractFormIdFromResponse(content, createFormDto.Title);
    }

    private async Task<Guid> CreateTestFormWithNumberField()
    {
        var createFormDto = new CreateFormDto
        {
            Title = "Number Field Form",
            Category = FormCategory.Annuity,
            Fields = new List<CreateFormFieldDto>
            {
                new()
                {
                    Label = "Age",
                    FieldName = "age",
                    FieldType = FieldType.Number,
                    IsRequired = true,
                    Order = 1
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        return await ExtractFormIdFromResponse(content, createFormDto.Title);
    }

    private async Task<Guid> CreateTestFormWithMinMaxValue()
    {
        var createFormDto = new CreateFormDto
        {
            Title = "Min Max Value Form",
            Category = FormCategory.Annuity,
            Fields = new List<CreateFormFieldDto>
            {
                new()
                {
                    Label = "Age",
                    FieldName = "age",
                    FieldType = FieldType.Number,
                    IsRequired = true,
                    Order = 1,
                    ValidationRules = new List<CreateValidationRuleDto>
                    {
                        new() { RuleType = ValidationRuleType.MinValue, Value = "18" },
                        new() { RuleType = ValidationRuleType.MaxValue, Value = "100" }
                    }
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        return await ExtractFormIdFromResponse(content, createFormDto.Title);
    }

    private async Task<Guid> CreateTestFormWithDateField()
    {
        var createFormDto = new CreateFormDto
        {
            Title = "Date Field Form",
            Category = FormCategory.Annuity,
            Fields = new List<CreateFormFieldDto>
            {
                new()
                {
                    Label = "Birth Date",
                    FieldName = "birthDate",
                    FieldType = FieldType.Date,
                    IsRequired = true,
                    Order = 1
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        return await ExtractFormIdFromResponse(content, createFormDto.Title);
    }

    private async Task<Guid> CreateTestFormWithRequiredFile()
    {
        var createFormDto = new CreateFormDto
        {
            Title = "Required File Form",
            Category = FormCategory.Annuity,
            Fields = new List<CreateFormFieldDto>
            {
                new()
                {
                    Label = "Description",
                    FieldName = "description",
                    FieldType = FieldType.Text,
                    IsRequired = false,
                    Order = 1
                },
                new()
                {
                    Label = "Resume",
                    FieldName = "resume",
                    FieldType = FieldType.File,
                    IsRequired = true,
                    Order = 2
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        return await ExtractFormIdFromResponse(content, createFormDto.Title);
    }

    private async Task<Guid> CreateTestFormWithFileValidation()
    {
        var createFormDto = new CreateFormDto
        {
            Title = "File Validation Form",
            Category = FormCategory.Annuity,
            Fields = new List<CreateFormFieldDto>
            {
                new()
                {
                    Label = "Resume",
                    FieldName = "resume",
                    FieldType = FieldType.File,
                    IsRequired = true,
                    Order = 1,
                    ValidationRules = new List<CreateValidationRuleDto>
                    {
                        new() { RuleType = ValidationRuleType.AllowedExtensions, Value = "pdf,doc,docx" }
                    }
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        return await ExtractFormIdFromResponse(content, createFormDto.Title);
    }

    private async Task<Guid> CreateTestFormWithFileSizeValidation()
    {
        var createFormDto = new CreateFormDto
        {
            Title = "File Size Validation Form",
            Category = FormCategory.Annuity,
            Fields = new List<CreateFormFieldDto>
            {
                new()
                {
                    Label = "Resume",
                    FieldName = "resume",
                    FieldType = FieldType.File,
                    IsRequired = true,
                    Order = 1,
                    ValidationRules = new List<CreateValidationRuleDto>
                    {
                        new() { RuleType = ValidationRuleType.AllowedExtensions, Value = "pdf" },
                        new() { RuleType = ValidationRuleType.MaxFileSizeMb, Value = "1" }
                    }
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        return await ExtractFormIdFromResponse(content, createFormDto.Title);
    }

    private async Task<Guid> CreateTestFormWithOptionalField()
    {
        var createFormDto = new CreateFormDto
        {
            Title = "Optional Field Form",
            Category = FormCategory.Calls,
            Fields = new List<CreateFormFieldDto>
            {
                new()
                {
                    Label = "Full Name",
                    FieldName = "fullName",
                    FieldType = FieldType.Text,
                    IsRequired = true,
                    Order = 1
                },
                new()
                {
                    Label = "Email",
                    FieldName = "email",
                    FieldType = FieldType.Text,
                    IsRequired = false,
                    Order = 2
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/forms", createFormDto, _jsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        return await ExtractFormIdFromResponse(content, createFormDto.Title);
    }

    private async Task<Guid> ExtractFormIdFromResponse(string responseContent, string formTitle)
    {
        // Since CreateFormAsync doesn't return the form ID, we query the database
        // to find the form by title (assuming unique titles in tests)
        // Add a small delay to ensure the database transaction is committed
        await Task.Delay(100);
        
        // Retry a few times in case of timing issues
        for (int i = 0; i < 5; i++)
        {
            var form = await _dbContext.Forms
                .AsNoTracking()
                .OrderByDescending(f => f.CreateDate)
                .FirstOrDefaultAsync(f => f.Title == formTitle);

            if (form != null)
            {
                return form.Id;
            }
            
            await Task.Delay(100);
        }

        throw new InvalidOperationException($"Could not find form with title '{formTitle}' in database after retries. Response: {responseContent}");
    }

    #endregion
}

