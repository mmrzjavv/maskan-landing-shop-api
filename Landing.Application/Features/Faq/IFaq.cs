using Landing.Application.Common.Models;
using static Landing.Application.Features.Faq.DTOs.FaqDto;
namespace Landing.Application.Features.Faq
{
    public interface IFaq
    {
        Task<OperationResult<FaqGetDto>> GetAllFaqs(int take, int skip , Guid? typeId);
        Task<OperationResult<FaqGetDto?>> GetFaqById(Guid faqId);
        Task<OperationResult<object>> CreateFaq(FaqCreateDto faqCreateDto , Guid userId);
        Task<OperationResult<object>> UpdateFaq(Guid faqId ,FaqUpdateDto faqUpdateDto);
        Task<OperationResult<object>> DeleteFaq(Guid faqId);
        Task<OperationResult<FaqGetDto>> SearchFaqs(string searchTerm);
        Task<OperationResult<FaqGetDto>> GetFaqsByTypeId(Guid faqTypeId);
        Task<OperationResult<FaqGetDto>> FaqSearch(FaqSearchDto searchDto , string? include , int skip, int take );
        Task<OperationResult<int>> FaqSearchCount(FaqSearchDto searchDto, string? include);
    }
}