using Landing.Domain.Enums;

namespace Landing.Application.Features.FormBuilder.DTOs;

public class FormDto
{
    public class CreateFormDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public FormCategory Category { get; set; }
        public string? Image { get; set; }
        public bool IsSupplementary { get; set; }
        public List<CreateFormFieldDto> Fields { get; set; } = [];
    }

    public class CreateFormFieldDto
    {
        public string Label { get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public FieldType FieldType { get; set; }
        public bool IsRequired { get; set; }
        public string? OptionsJson { get; set; }
        public int Order { get; set; }
        public List<CreateValidationRuleDto>? ValidationRules { get; set; }
    }

    public class CreateValidationRuleDto
    {
        public ValidationRuleType RuleType { get; set; }
        public string? Value { get; set; }
    }

    public class GetFormDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public FormCategory Category { get; set; }
        public string? Image { get; set; }
        public bool IsSupplementary { get; set; }
        public List<GetFormFieldDto> Fields { get; set; } = [];
        public DateTime CreateDate { get; set; }
        public DateTime? ModifyDate { get; set; }
    }

    public class GetFormFieldDto
    {
        public Guid Id { get; set; }
        public string Label { get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public FieldType FieldType { get; set; }
        public bool IsRequired { get; set; }
        public string? OptionsJson { get; set; }
        public int Order { get; set; }
        public List<GetValidationRuleDto> ValidationRules { get; set; } = [];
    }

    public class GetValidationRuleDto
    {
        public Guid Id { get; set; }
        public ValidationRuleType RuleType { get; set; }
        public string? Value { get; set; }
    }

    public class UpdateFormDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public FormCategory Category { get; set; }
        public string? Image { get; set; }
        public bool IsSupplementary { get; set; }
        public List<UpdateFormFieldDto>? Fields { get; set; }
    }

    public class UpdateFormFieldDto
    {
        public Guid? Id { get; set; }
        public string Label { get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public FieldType FieldType { get; set; }
        public bool IsRequired { get; set; }
        public string? OptionsJson { get; set; }
        public int Order { get; set; }
        public List<UpdateValidationRuleDto>? ValidationRules { get; set; }
    }

    public class UpdateValidationRuleDto
    {
        public Guid? Id { get; set; }
        public ValidationRuleType RuleType { get; set; }
        public string? Value { get; set; }
    }

    public class FilterFormDto
    {
        public Dictionary<string, string>? FieldFilters { get; set; }
        public string? FullTextSearch { get; set; }
        public int Skip { get; set; } = 0;
        public int Take { get; set; } = 10;
        public string? OrderBy { get; set; }
        public bool OrderByDescending { get; set; } = true;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

}

