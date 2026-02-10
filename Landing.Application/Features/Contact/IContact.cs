using Landing.Application.Common.Models;
using static Landing.Application.Features.Contact.DTOs.ContactDto;
namespace Landing.Application.Features.Contact
{
    public interface IContact
    {
        Task<OperationResult<object>> CreateContactRequest(CreateContactDto create);
        Task<OperationResult<GetContactDto>> GetContactRequest(string? searchParameter , int take, int skip);
        Task<OperationResult<object>> Checked(Guid contactRequestId);
        Task<OperationResult<GetContactDto>> ContactRequestSearch (ContactSearchDto contactSearch , string? include , int skip, int take);
        Task<OperationResult<int>> ContactRequestSearchCount(ContactSearchDto contactSearch, string? include);
        Task<OperationResult<GetContactDto?>> GetContactRequestById(Guid id);
    }
}