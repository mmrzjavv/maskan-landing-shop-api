using System.Text.RegularExpressions;
using Landing.Domain.Entities.FormBuilder;
using Landing.Domain.Enums;
using Landing.Application.Features.FormBuilder.DTOs;

namespace Landing.Application.Features.FormBuilder.Helpers;

public static class DynamicFormValidator
{
    public static List<string> ValidateSubmission(
        Form form,
        List<FormSubmissionDto.FormValueDto> values,
        List<FormSubmissionDto.FormFileInfoDto>? files = null)
    {
        var errors = new List<string>();
        var valueDictionary = values.ToDictionary(v => v.FieldName, v => v.Value?.ToString());
        var fileDictionary = files?.ToDictionary(f => f.FieldName, f => f.FileName) ?? new Dictionary<string, string>();

        foreach (var field in form.Fields.OrderBy(f => f.Order))
        {
            valueDictionary.TryGetValue(field.FieldName, out var fieldValue);
            fileDictionary.TryGetValue(field.FieldName, out var fieldFileName);

            if (field.IsRequired && !ValidateRequiredField(field, fieldValue, fieldFileName, errors))
            {
                continue;
            }

            if (field.FieldType == FieldType.File || string.IsNullOrWhiteSpace(fieldValue))
            {
                continue;
            }

            ValidateTextField(field, fieldValue!, errors);
        }

        return errors;
    }

    private static bool ValidateRequiredField(
        FormField field,
        string? fieldValue,
        string? fieldFileName,
        List<string> errors)
    {
        if (field.FieldType == FieldType.File)
        {
            if (string.IsNullOrWhiteSpace(fieldFileName))
            {
                errors.Add($"فیلد '{field.Label}' الزامی است.");
                return false;
            }
        }
        else if (string.IsNullOrWhiteSpace(fieldValue))
        {
            errors.Add($"فیلد '{field.Label}' الزامی است.");
            return false;
        }

        return true;
    }

    private static void ValidateTextField(FormField field, string value, List<string> errors)
    {
        foreach (var rule in field.ValidationRules)
        {
            ValidateRule(field, rule, value, errors);
        }

        ValidateFieldType(field, value, errors);
    }

    private static void ValidateRule(FormField field, FieldValidationRule rule, string value, List<string> errors)
    {
        switch (rule.RuleType)
        {
            case ValidationRuleType.MinLength:
                ValidateMinLength(field, rule, value, errors);
                break;

            case ValidationRuleType.MaxLength:
                ValidateMaxLength(field, rule, value, errors);
                break;

            case ValidationRuleType.RegexPattern:
                ValidateRegexPattern(field, rule, value, errors);
                break;

            case ValidationRuleType.MinValue:
                ValidateMinValue(field, rule, value, errors);
                break;

            case ValidationRuleType.MaxValue:
                ValidateMaxValue(field, rule, value, errors);
                break;
        }
    }

    private static void ValidateMinLength(FormField field, FieldValidationRule rule, string value, List<string> errors)
    {
        if (int.TryParse(rule.Value, out var minLength) && value.Length < minLength)
        {
            errors.Add($"فیلد '{field.Label}' باید حداقل {minLength} کاراکتر باشد.");
        }
    }

    private static void ValidateMaxLength(FormField field, FieldValidationRule rule, string value, List<string> errors)
    {
        if (int.TryParse(rule.Value, out var maxLength) && value.Length > maxLength)
        {
            errors.Add($"فیلد '{field.Label}' باید حداکثر {maxLength} کاراکتر باشد.");
        }
    }

    private static void ValidateRegexPattern(FormField field, FieldValidationRule rule, string value, List<string> errors)
    {
        if (string.IsNullOrEmpty(rule.Value))
        {
            return;
        }

        try
        {
            var regex = new Regex(rule.Value);
            if (!regex.IsMatch(value))
            {
                errors.Add($"فیلد '{field.Label}' فرمت صحیحی ندارد.");
            }
        }
        catch
        {
        }
    }

    private static void ValidateMinValue(FormField field, FieldValidationRule rule, string value, List<string> errors)
    {
        if (field.FieldType != FieldType.Number)
        {
            return;
        }

        if (decimal.TryParse(value, out var numValue) &&
            decimal.TryParse(rule.Value, out var minValue) &&
            numValue < minValue)
        {
            errors.Add($"فیلد '{field.Label}' باید حداقل {minValue} باشد.");
        }
    }

    private static void ValidateMaxValue(FormField field, FieldValidationRule rule, string value, List<string> errors)
    {
        if (field.FieldType != FieldType.Number)
        {
            return;
        }

        if (decimal.TryParse(value, out var numValue) &&
            decimal.TryParse(rule.Value, out var maxValue) &&
            numValue > maxValue)
        {
            errors.Add($"فیلد '{field.Label}' باید حداکثر {maxValue} باشد.");
        }
    }

    private static void ValidateFieldType(FormField field, string value, List<string> errors)
    {
        if (field.FieldType == FieldType.Number && !decimal.TryParse(value, out _))
        {
            errors.Add($"فیلد '{field.Label}' باید یک عدد معتبر باشد.");
            return;
        }

        if (field.FieldType == FieldType.Date && !DateTime.TryParse(value, out _))
        {
            errors.Add($"فیلد '{field.Label}' باید یک تاریخ معتبر باشد.");
        }
    }
}