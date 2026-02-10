using Landing.Application.Common.Models;
using static Landing.Application.Features.FaqType.DTOs.FaqTypeDto;
namespace Landing.Application.Features.FaqType
{
    public interface IFaqType
    {
        Task<OperationResult<object>> CreateFaqType(FaqTypeCreateReq faqType);
        Task<OperationResult<FaqTypeGetRes>> GetFaqTypes(Guid? faqTypeId , int take, int skip);
        Task<OperationResult<FaqTypeGetRes?>> GetFaqTypeById(Guid id);
        Task<OperationResult<object>> UpdateFaqType(Guid faqTypeId, FaqTypeUpdateReq faqType);
        Task<OperationResult<object>> DeleteFaqTypes(Guid faqTypeId);
        Task<OperationResult<FaqTypeGetRes>> FaqTypeSearch(FaqTypeSearchDto faqTypeSearchDto, string? include,
            int skip, int take);
        Task<OperationResult<int>> FaqTypeSearchCount(FaqTypeSearchDto faqTypeSearchDto, string? include);
    }
}