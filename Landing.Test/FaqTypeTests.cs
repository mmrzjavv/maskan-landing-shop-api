using Landing.Application.Common.Models;
using Landing.Application.Features.FaqType;
using Landing.Application.Features.FaqType.DTOs;
using Moq;
namespace Landing.Test;
public class FaqTypeTests
{
    [Fact]
    public async Task faqType_Create()
    {
        var mockFaqTypeService = new Mock<IFaqType>();
        var faqTypeValues = new FaqTypeDto.FaqTypeCreateReq()
        {
            DisplayName = "Test",
        };
        mockFaqTypeService.Setup(x => x.CreateFaqType(faqTypeValues))
            .ReturnsAsync(new OperationResult<object>("CreateFaqType")
                .Succeed("اطلاعات با موفقیت ذخیره شد"));
        var faqTypeService = mockFaqTypeService.Object;
        var faqTypeCreateResult = await faqTypeService.CreateFaqType(faqTypeValues);
        Assert.NotNull(faqTypeCreateResult);
        Assert.True(faqTypeCreateResult.Success);
    }
    [Fact]
    public async Task faqType_Update()
    {
        var mockFaqTypeService = new Mock<IFaqType>();
        var faqUpdateValues = new FaqTypeDto.FaqTypeUpdateReq()
        {
            DisplayName = "UpdatedName"
        };
        var id = Guid.NewGuid();
        mockFaqTypeService.Setup(x => x.UpdateFaqType(id, faqUpdateValues))
            .ReturnsAsync(new OperationResult<object>("UpdateFaqType")
                .Succeed("اطلاعات با موفقیت بروزرسانی شد"));
        var faqTypeService = mockFaqTypeService.Object;
        var updateFaqTypeResult = await faqTypeService.UpdateFaqType(id, faqUpdateValues);
        Assert.NotNull(updateFaqTypeResult);
        Assert.True(updateFaqTypeResult.Success);
    }
    [Fact]
    public async Task faqType_Delete()
    {
        var mockFaqTypeService = new Mock<IFaqType>();
        var id = Guid.NewGuid();
        mockFaqTypeService.Setup(x => x.DeleteFaqTypes(id))
            .ReturnsAsync(new OperationResult<object>("DeleteFaqTypes")
                .Succeed("اطلاعات با موفقیت حذف شد"));
        var faqTypeService = mockFaqTypeService.Object;
        var deleteFaqTypeResult = await faqTypeService.DeleteFaqTypes(id);
        Assert.NotNull(deleteFaqTypeResult);
        Assert.True(deleteFaqTypeResult.Success);
    }
    [Fact]
    public async Task faqType_Get()
    {
        var mockFaqTypeService = new Mock<IFaqType>();
        var id = Guid.NewGuid();
        mockFaqTypeService.Setup(x => x.GetFaqTypes(id , 10 , 0))
            .ReturnsAsync(new OperationResult<FaqTypeDto.FaqTypeGetRes>("GetFaqTypes")
                .Succeed("اطلاعات با موفقیت دریافت شد"));
        var faqTypeService = mockFaqTypeService.Object;
        var faqTypeGetResult = await faqTypeService.GetFaqTypes(id , 10 , 0);
        Assert.NotNull(faqTypeGetResult);
        Assert.True(faqTypeGetResult.Success);
    }
}