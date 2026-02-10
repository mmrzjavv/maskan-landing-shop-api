using System.Net;
using Landing.Application.Common.Models;
using Landing.Application.Features.Magazine;
using Landing.Application.Features.Magazine.DTOs;
using Moq;
namespace Landing.Test;
public class MagazineTests
{

    [Fact]
    public async Task Magazine_GetMagazineText()
    {
        var mockMagazineServic = new Mock<IMagazine>();
        var id = Guid.NewGuid();
        mockMagazineServic.Setup(x => x.GetMagazineText(id))
            .ReturnsAsync(new OperationResult<MagazineDto.MagazineGetTextDto>("GetMagazineText")
                .Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK, new MagazineDto.MagazineGetTextDto()));
        var magazineService = mockMagazineServic.Object;
        var result = await magazineService.GetMagazineText(id);
        Assert.True(result.Success);
        Assert.NotNull(result);
    }
    [Fact]
    public async Task Magazine_GetMagazineImage()
    {
        var mockMagazineServic = new Mock<IMagazine>();
        var id = Guid.NewGuid();
        int take = 5;
        int skip = 0;
        mockMagazineServic.Setup(x => x.GetMagazineImage(id , take, skip))
            .ReturnsAsync(new OperationResult<MagazineDto.MagazineGetImageDto>("GetMagazineImage")
                .Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK, new MagazineDto.MagazineGetImageDto()));
        var magazineService = mockMagazineServic.Object;
        var result = await magazineService.GetMagazineImage(id , take, skip);
        Assert.True(result.Success);
        Assert.NotNull(result);
    }
    [Fact]
    public async Task Magazine_CreateMagazine()
    {
        var mockMagazineServic = new Mock<IMagazine>();
        var id = Guid.NewGuid();
        var magazineType = 1;
        var magazineValues = new MagazineDto.MagazineCreateDto()
        {
            Title = "title",
            Text = "text",
            Images = new List<string>(),
            Active = true,
            CategoryId = null,
            HtmlStyle = null,
            MagazineType = magazineType,
        };
        mockMagazineServic.Setup(x => x.CreateMagazine(magazineValues, id))
            .ReturnsAsync(new OperationResult<object>("CreateMagazine")
                .Succeed("اطلاعات با موفقیت ذخیره شد"));
        var magazineService = mockMagazineServic.Object;
        var result = await magazineService.CreateMagazine(magazineValues, id);
        Assert.True(result.Success);
        Assert.NotNull(result);
    }
    [Fact]
    public async Task Magazine_DeleteMagazine()
    {
        var mockMagazineServic = new Mock<IMagazine>();
        var id = Guid.NewGuid();
        mockMagazineServic.Setup(x => x.DeleteMagazine(id))
            .ReturnsAsync(new OperationResult<object>("DeleteMagazine")
                .Succeed("اطلاعات با موفقیات حذف شد"));
        var magazineService = mockMagazineServic.Object;
        var result = await magazineService.DeleteMagazine(id);
        Assert.True(result.Success);
        Assert.NotNull(result);
    }
}