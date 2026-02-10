using System.Net;
using Landing.Application.Common.Models;
using Landing.Application.Features.Faq;
using Landing.Application.Features.Faq.DTOs;
using Moq;
namespace Landing.Test;
public class FaqTests
{
    [Fact]
    public async Task faq_GetAll()
    {
        var mockFaqService = new Mock<IFaq>();
        var pageNumber = 1;
        var pageSize = 10;
        var typeId = Guid.NewGuid();
        mockFaqService.Setup(x => x.GetAllFaqs(pageNumber, pageSize , typeId))
            .ReturnsAsync(new OperationResult<FaqDto.FaqGetDto>("GetAllFaq")
                .Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK , new FaqDto.FaqGetDto()));
        var faqService = mockFaqService.Object;
        var getAllfaqs = await faqService.GetAllFaqs(pageNumber, pageSize , typeId);
        Assert.NotNull(getAllfaqs);
        Assert.True(getAllfaqs.Success);
    }
    [Fact]
    public async Task faq_GetById()
    {
        var mockFaqService = new Mock<IFaq>();
        Guid id = Guid.NewGuid();
        mockFaqService.Setup(x => x.GetFaqById(id))!
            .ReturnsAsync(new OperationResult<FaqDto.FaqGetDto>("GetFaqById")
                .Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK, new FaqDto.FaqGetDto()));
        var faqService = mockFaqService.Object;
        var getFaqResult = await faqService.GetFaqById(id);
        Assert.NotNull(getFaqResult);
        Assert.True(getFaqResult.Success);
    }
    [Fact]
    public async Task faq_GetFaqByType()
    {
        var mockFaqService = new Mock<IFaq>();
        Guid typeId = Guid.NewGuid();
        mockFaqService.Setup(x => x.GetFaqsByTypeId(typeId))
            .ReturnsAsync(new OperationResult<FaqDto.FaqGetDto>("GetFaqsByTypeId")
                .Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK, new FaqDto.FaqGetDto()));
        var faqService = mockFaqService.Object;
        var getFaqResult = await faqService.GetFaqsByTypeId(typeId);
        Assert.NotNull(getFaqResult);
        Assert.True(getFaqResult.Success);
    }
    [Fact]
    public async Task faq_Search()
    {
        var mockFaqService = new Mock<IFaq>();
        var searchParameter = "t";
        mockFaqService.Setup(x => x.SearchFaqs(searchParameter))
            .ReturnsAsync(new OperationResult<FaqDto.FaqGetDto>("SearchFaqs")
                .Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK, new FaqDto.FaqGetDto()));
        var faqService = mockFaqService.Object;
        var searchResult = await faqService.SearchFaqs(searchParameter);
        Assert.NotNull(searchResult);
        Assert.True(searchResult.Success);
    }
    [Fact]
    public async Task faq_Create()
    {
        var mockFaqService = new Mock<IFaq>();
        Guid id = Guid.NewGuid();
        var createFaqList = new FaqDto.FaqCreateDto
            {
                FaqTitle = "Title",
                FaqAnswer = "Answer",
                Active = true,
                FaqTypeId = Guid.NewGuid(),
        };
        mockFaqService.Setup(x => x.CreateFaq(createFaqList, id))
            .ReturnsAsync(new OperationResult<object>("CreateFaq")
                .Succeed("اطلاعات با موفقیت ثبت شد"));
        var faqService = mockFaqService.Object;
        var addFaqResult = await faqService.CreateFaq(createFaqList, id);
        Assert.NotNull(addFaqResult);
        Assert.True(addFaqResult.Success);
    }
    [Fact]
    public async Task faq_Update()
    {
        var mockFaqService = new Mock<IFaq>();
        var updateFaqValues = new FaqDto.FaqUpdateDto()
        {
            FaqTitle = "TestTitle",
            FaqAnswer = "TestAnswer",
            FaqTypeId = Guid.NewGuid(),
            Active = true,
        };
        var id = Guid.NewGuid();
        mockFaqService.Setup(x => x.UpdateFaq(id, updateFaqValues))
            .ReturnsAsync(new OperationResult<object>("UpdateFaq")
                .Succeed("اطلاعات با موفقیت بروزرسانی شد"));
        var faqService = mockFaqService.Object;
        var updateFaqResult = await faqService.UpdateFaq(id, updateFaqValues);
        Assert.NotNull(updateFaqResult);
        Assert.True(updateFaqResult.Success);
    }
    [Fact]
    public async Task faq_Delete()
    {
        var mockFaqService = new Mock<IFaq>();
        var id = Guid.NewGuid();
        mockFaqService.Setup(x => x.DeleteFaq(id))
            .ReturnsAsync(new OperationResult<object>("DeleteFaq")
                .Succeed("اطلاعات با موفقیت حذف شد"));
        var faqService = mockFaqService.Object;
        var deleteFaqResult = await faqService.DeleteFaq(id);
        Assert.NotNull(deleteFaqResult);
        Assert.True(deleteFaqResult.Success);
    }
}