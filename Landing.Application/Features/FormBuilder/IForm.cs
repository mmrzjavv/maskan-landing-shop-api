using Landing.Application.Common.Models;
using Landing.Application.Features.FormBuilder.DTOs;
using Landing.Domain.Enums;
using static Landing.Application.Features.FormBuilder.DTOs.FormDto;
using static Landing.Application.Features.FormBuilder.DTOs.FormSubmissionDto;

namespace Landing.Application.Features.FormBuilder;

public interface IForm
{
    Task<OperationResult<GetFormDto?>> GetFormAsync(Guid id);
    Task<OperationResult<GetFormDto>> GetAllFormsAsync(int skip = 0, int take = 10 ,FormCategory? formCategory = null);
    Task<OperationResult<object>> CreateFormAsync(CreateFormDto createForm);
    Task<OperationResult<object>> UpdateFormAsync(Guid id, UpdateFormDto updateForm);
    Task<OperationResult<object>> DeleteFormAsync(Guid id);
    
    Task<OperationResult<object>> SubmitFormAsync(Guid formId, SubmitFormDto submitForm);
    Task<OperationResult<GetFormSubmissionDto>> GetSubmissionAsync(Guid id);
    Task<OperationResult<GetFormSubmissionDto>> GetAllSubmissionsAsync(Guid formId, int skip = 0, int take = 10);
    Task<OperationResult<object>> UpdateSubmissionAsync(Guid id, UpdateSubmissionDto updateSubmission);
    Task<OperationResult<object>> DeleteSubmissionAsync(Guid id);
    
    Task<OperationResult<object>> DeleteFormFieldAsync(Guid id);
    Task<OperationResult<object>> DeleteValidationRuleAsync(Guid id);
    Task<OperationResult<GetFormDto>> FilterFormsAsync(FilterFormDto filterDto);
    Task<OperationResult<GetFormSubmissionDto>> FilterSubmissionsByFormIdAsync(Guid formId, FilterFormDto filterDto);
}