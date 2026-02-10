namespace Landing.Application.Features.FormBuilder.DTOs;

public class FormSubmissionDto
{
    public class FormValueDto
    {
        public string FieldName { get; set; } = string.Empty;
        
        // Accept object to handle both strings and numbers from JSON
        private object? _value;
        public object? Value
        {
            get => _value;
            set => _value = value?.ToString();
        }
    }

    public class FileInputDto
    {
        public string FieldName { get; set; } = string.Empty;
        public Microsoft.AspNetCore.Http.IFormFile File { get; set; } = null!;
    }

    public class SubmitFormDto
    {
        public List<FormValueDto> Values { get; set; } = [];
        public List<FormFileInfoDto>? Files { get; set; }
    }

    public class GetFormSubmissionDto
    {
        public Guid Id { get; set; }
        public Guid FormId { get; set; }
        public DateTime SubmittedAt { get; set; }
        public List<GetFormValueDto> Values { get; set; } = [];
        public DateTime CreateDate { get; set; }
    }

    public class GetFormValueDto
    {
        public Guid Id { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public string? Value { get; set; }
    }

    public class SubmitFormJsonDto
    {
        public List<FormValueDto> Values { get; set; } = new();
        public List<FormFileInfoDto>? Files { get; set; }
    }

    public class FormFileInfoDto
    {
        public string FieldName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
    }

    public class UpdateSubmissionDto
    {
        public List<FormValueDto>? Values { get; set; }
    }

    [Obsolete("Use FormFileInfoDto instead. This will be removed in future versions.")]
    public class FormFileJsonDto
    {
        public string FieldName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileBase64 { get; set; } = string.Empty;
    }
}