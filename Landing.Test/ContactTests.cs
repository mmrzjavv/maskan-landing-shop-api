using System.Net;
using Landing.Application.Common.Models;
using Landing.Application.Features.Contact;
using Landing.Application.Features.Contact.DTOs;
using Moq;
namespace Landing.Test;
public class ContactTests
{
    [Fact]
    public async Task Contact_CreateContactRequest()
    {
        var mockContactService = new Mock<IContact>();
        var contactRequestValues = new ContactDto.CreateContactDto()
        {
            Name = "John",
            LastName = "Smith",
            MobileNo = "123456789",
            Email = null,
            Description = "Loram ipsum dolor sit amet",
        };
        mockContactService.Setup(x => x.CreateContactRequest(contactRequestValues))
            .ReturnsAsync(new OperationResult<object>("CreateContactRequest")
                .Succeed("اطلاعات با موفقیت ثبت شد"));
        var contactService = mockContactService.Object;
        var createContactRequestResult = await contactService.CreateContactRequest(contactRequestValues);
        Assert.True(createContactRequestResult.Success);
        Assert.NotNull(createContactRequestResult);
    }
    [Fact]
    public async Task Contact_GetContactRequest()
    {
        var mockContactService = new Mock<IContact>();
        var searchParameter = "t";
        var pageNumber = 1;
        var pageSize = 10;
        mockContactService.Setup(x => x.GetContactRequest(searchParameter, pageNumber, pageSize))
            .ReturnsAsync(new OperationResult<ContactDto.GetContactDto>("GetContactRequest")
                .Succeed(" اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK, new ContactDto.GetContactDto()));
        var contactService = mockContactService.Object;
        var getContactRequestResult = await contactService.GetContactRequest(searchParameter, pageNumber, pageSize);
        Assert.True(getContactRequestResult.Success);
        Assert.NotNull(getContactRequestResult);
    }
    [Fact]
    public async Task Contact_UpdateContactRequest_SetChecked()
    {
        var mockContactService = new Mock<IContact>();
        Guid contactId = Guid.NewGuid();
        mockContactService.Setup(x => x.Checked(contactId))
            .ReturnsAsync(new OperationResult<object>("Checked")
                .Succeed("بروزرسانی با موفقیت انجام شد"));
        var contactService = mockContactService.Object;
        var checkedResult = await contactService.Checked(contactId);
        Assert.True(checkedResult.Success);
        Assert.NotNull(checkedResult);
    }
}