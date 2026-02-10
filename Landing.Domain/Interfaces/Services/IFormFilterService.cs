using Landing.Domain.Entities.FormBuilder;

namespace Landing.Domain.Interfaces.Services;

public interface IFormFilterService
{
    Task<(List<Form> Forms, int TotalCount)> FilterFormsAsync(
        Dictionary<string, string>? fieldFilters = null,
        string? fullTextSearch = null,
        int skip = 0,
        int take = 10,
        string? orderBy = null,
        bool orderByDescending = true,
        DateTime? startDate = null,
        DateTime? endDate = null);
    
    Task<(List<FormSubmission> Submissions, int TotalCount)> FilterSubmissionsByFormIdAsync(
        Guid formId,
        Dictionary<string, string>? fieldFilters = null,
        string? fullTextSearch = null,
        int skip = 0,
        int take = 10,
        string? orderBy = null,
        bool orderByDescending = true,
        DateTime? startDate = null,
        DateTime? endDate = null);
}


