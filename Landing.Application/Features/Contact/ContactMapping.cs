using AutoMapper;
using Landing.Domain.Entities.Contact;
using static Landing.Application.Features.Contact.DTOs.ContactDto;
namespace Landing.Application.Features.Contact
{
    public class ContactMapping : Profile
    {
        public ContactMapping()
        {
            CreateMap<ContactRequests, CreateContactDto>().ReverseMap();
            CreateMap<ContactRequests, GetContactDto>().ReverseMap();
        }
    }
}