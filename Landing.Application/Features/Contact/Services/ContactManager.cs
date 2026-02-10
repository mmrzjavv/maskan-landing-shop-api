using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Domain.Entities.Contact;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;
using static Landing.Application.Features.Contact.DTOs.ContactDto;
namespace Landing.Application.Features.Contact.Services
{
    public class ContactManager : IContact
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IGenericSearchService _genericSearchService;
        public ContactManager(IUnitOfWork unitOfWork, IMapper mapper, IGenericSearchService genericSearchService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _genericSearchService = genericSearchService;
        }
        public async Task<OperationResult<object>> Checked(Guid contactRequestId)
        {
            OperationResult<object> op = new("Checked");
            try
            {
                var data = await _unitOfWork.GetAsync<ContactRequests>(x => x.Id == contactRequestId,
                    true);
                if (data is null)
                {
                    return op.Failed("اطلاعات جهت بروزرسانی یافت نشد", HttpStatusCode.NotFound);
                }
                var updateContactRequest = await _unitOfWork.UpdateAsync(
                    new Domain.Entities.Contact.ContactRequests
                    {
                        Id = data.Id,
                        Name = data.Name,
                        LastName = data.LastName,
                        MobileNo = data.MobileNo,
                        Email = data.Email,
                        Description = data.Description,
                        IsCheck = !data.IsCheck,
                        ModifyDate = DateTime.Now
                    });
                return !updateContactRequest
                    ? op.Failed("خطا در بروزرسانی اطلاعات ")
                    : op.Succeed("اطلاعات با موفقیت بروزرسانی شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<GetContactDto>> ContactRequestSearch(ContactSearchDto search, string? include, int skip, int take)
        {
            var op = new OperationResult<GetContactDto>("ContactRequestSearch");
            try
            {
                var searchTerms = _genericSearchService.CreateDictionaryFromDto(search);
                var result = await _genericSearchService.SearchAsync<ContactRequests>(
                    searchTerms, include, true, skip, take);
                var mappedResult = _mapper.Map<List<GetContactDto>>(result);
                return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, mappedResult, result.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در جستجو", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<int>> ContactRequestSearchCount(ContactSearchDto contactSearchDto, string? include)
        {
            var op = new OperationResult<int>("ContactRequestSearchCount");
            try
            {
                var searchTerms = _genericSearchService.CreateDictionaryFromDto(contactSearchDto);
                var count = await _genericSearchService.CountAsync<ContactRequests>(searchTerms, include);
                return op.Succeed("تعداد با موفقیت محاسبه شد", HttpStatusCode.OK, count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در محاسبه تعداد", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<GetContactDto?>> GetContactRequestById(Guid id)
        {
            OperationResult<GetContactDto?> op = new("GetContactRequestById");
            try
            {
                var data = await _unitOfWork.GetAsync<ContactRequests>(x => x.Id == id, true);
                return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                    _mapper.Map<GetContactDto>(data));
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<object>> CreateContactRequest(CreateContactDto create)
        {
            OperationResult<object> op = new("CreateContactRequest");
            try
            {
                var createContactRequest =
                    await _unitOfWork.CreateAsync<ContactRequests>(
                        _mapper.Map<ContactRequests>(create));
                if (!createContactRequest)
                {
                    return op.Failed("خطا در ثبت اطلاعات");
                }
                return op.Succeed("اطلاعات با موفقیت ثبت شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<GetContactDto>> GetContactRequest(string? searchParameter,
            int take, int skip)
        {
            OperationResult<GetContactDto> op = new("GetContactRequest");
            try
            {
                if (take <= 0 || skip < 0)
                {
                    return op.Failed("تنظیمات صفحه بندی به اشتباه انجام شده", HttpStatusCode.BadRequest);
                }
                var contactRequests = await _unitOfWork.GetPagedListAsync<ContactRequests>(take, skip);
                if (contactRequests.Count == 0)
                {
                    return op.Failed("اطلاعات یافت نشد", HttpStatusCode.OK);
                }
                if (!string.IsNullOrEmpty(searchParameter))
                {
                    contactRequests = contactRequests.Where(x =>
                        x.Name.Contains(searchParameter, StringComparison.OrdinalIgnoreCase) ||
                        x.LastName.Contains(searchParameter, StringComparison.OrdinalIgnoreCase) ||
                        x.MobileNo.Contains(searchParameter, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }
                return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                    _mapper.Map<List<GetContactDto>>(contactRequests) , contactRequests.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
    }
}