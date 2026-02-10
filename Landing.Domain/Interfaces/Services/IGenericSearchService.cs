
using Landing.Domain.Entities.Base;
namespace Landing.Domain.Interfaces.Services;
public interface IGenericSearchService
{
    Task<List<T>> SearchAsync<T>(
        Dictionary<string, string> propertySearchTerms,
        string? navigationPropertyPath,
        bool disableTracking = true,
        int skip = 0,
        int take = 10,
        string? orderByProperty = null,
        bool orderByDescending = true,
        DateTime? startDate = null,
        DateTime? endDate = null
    ) where T : BaseEntity;
    Task<int> CountAsync<T>(
        Dictionary<string, string> propertySearchTerms,
        string? include,
        bool disableTracking = true,
        DateTime? startDate = null,
        DateTime? endDate = null
    ) where T : BaseEntity;
    Dictionary<string, string> CreateDictionaryFromDto<T>(T dto) where T : class;
}