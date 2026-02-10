using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Domain.Entities.Magazines.Category;
using Landing.Domain.Entities.Magazines.MagazineImage;
using Landing.Domain.Enums;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;
using static Landing.Application.Features.Magazine.DTOs.MagazineDto;

namespace Landing.Application.Features.Magazine.Services
{
    public class MagazineManager(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IGenericSearchService genericSearchService)
        : IMagazine
    {
        public async Task<OperationResult<object>> CreateMagazine(MagazineCreateDto magazine, Guid userId)
        {
            OperationResult<object> op = new("CreateMagazine");
            try
            {
                var isMagazineTypeExist = Enum.IsDefined(typeof(MagazineTypeEnum), magazine.MagazineType);
                if (!isMagazineTypeExist)
                {
                    return op.Failed("نوع مجله ی انتخاب شده معتبر نمیباشد", HttpStatusCode.BadRequest);
                }
                if (magazine.CategoryId is not null)
                {
                    var categoryExist = await unitOfWork.ExistsAsync<MagazineCategory>(x => x.Id == magazine.CategoryId);
                    if (!categoryExist)
                    {
                        return op.Failed("کتگوری خبر انتخاب شده نا معتبر میباشد");
                    }
                }

                var magazineGuid = Guid.NewGuid();
                await unitOfWork.BeginTransactionAsync();
                var createMagazine = await unitOfWork.CreateAsync(new Domain.Entities.Magazines.Magazine.Magazine()
                {
                    Id = magazineGuid,
                    Title = magazine.Title,
                    Text = magazine.Text,
                    Active = magazine.Active,
                    HtmlStyle = magazine.HtmlStyle,
                    Type = magazine.MagazineType,
                    UserId = userId,
                    CategoryId = magazine.CategoryId,
                });
                foreach (var item in magazine.Images)
                {
                    var createImage = await unitOfWork.CreateAsync(new MagazineImage
                    {
                        ImageAddress = item,
                        MagazineId = magazineGuid,
                    });
                }

                if (!createMagazine)
                {
                    await unitOfWork.RollbackTransactionAsync();
                    return op.Failed("خطا در ثبت اطلاعات");
                }

                await unitOfWork.CommitTransactionAsync();
                return op.Succeed("اطلاعات با موفقیت ثبت شد");
            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync();
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        public async Task<OperationResult<object>> DeleteMagazine(Guid magazineId)
        {
            OperationResult<object> op = new("DeleteMagazine");
            try
            {
                var isMagazineExist =
                    await unitOfWork.ExistsAsync<Domain.Entities.Magazines.Magazine.Magazine>(x => x.Id == magazineId);
                if (!isMagazineExist)
                {
                    return op.Failed("اطلاعات جهت حذف وجود ندارد", HttpStatusCode.InternalServerError);
                }

                await unitOfWork.BeginTransactionAsync();
                var deleteImage =
                    await unitOfWork.DeleteRangeAsync<MagazineImage>(x =>
                        x.MagazineId == magazineId);
                var deleteMagazine =
                    await unitOfWork.DeleteAsync<Domain.Entities.Magazines.Magazine.Magazine>(magazineId);
                if (!deleteImage && !deleteMagazine)
                {
                    await unitOfWork.RollbackTransactionAsync();
                    return op.Failed("خطا در حذف اطلاعات");
                }

                await unitOfWork.CommitTransactionAsync();
                return op.Succeed("اطلاعات با موفقیت حذف شد");
            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync();
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        public async Task<OperationResult<MagazineSearchReciveDto?>> GetMagazineById(Guid id)
        {
            OperationResult<MagazineSearchReciveDto?> op = new("GetMagazineById");
            try
            {
                var magazine = await unitOfWork.GetWithIncludesAsync<Domain.Entities.Magazines.Magazine.Magazine>(
                    x => x.Id == id
                );
                if (magazine == null)
                {
                    return op.Failed("اطلاعات یافت نشد", HttpStatusCode.NotFound);
                }

                var magazineImages = await unitOfWork.GetAllByPeridicateAsync<MagazineImage>(
                    x => x.MagazineId == magazine.Id
                );
                var imageList = magazineImages.Select(image => new ImageDto
                {
                    ImageId = image.Id,
                    ImageName = image.ImageAddress,
                }).ToList();
                var data = new MagazineSearchReciveDto
                {
                    Id = magazine.Id,
                    Type = magazine.Type,
                    Active = magazine.Active,
                    ModifyDate = magazine.ModifyDate,
                    CreateDate = magazine.CreateDate,
                    Text = magazine.Text,
                    Title = magazine.Title,
                    Image = imageList,
                    CategoryId = magazine.CategoryId,
                    HtmlStyle = magazine.HtmlStyle,
                };
                return op.Succeed(
                    "اطلاعات با موفقیت یافت شد",
                    HttpStatusCode.OK,
                    data
                );
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        public async Task<OperationResult<MagazineGetImageDto>> GetMagazineImage(Guid magazineId, int take, int skip)
        {
            OperationResult<MagazineGetImageDto> op = new("GetMagazineImage");
            try
            {
                if (take <= 0 || skip < 0)
                {
                    return op.Failed("تنظیمات صفحه بندی به اشتباه انجام شده", HttpStatusCode.BadRequest);
                }

                var magazineImage = await unitOfWork.GetPagedListAsync<MagazineImage>(
                    take: take,
                    skip: skip,
                    predicate: x => x.MagazineId == magazineId,
                    orderBy: "Id",
                    orderByDescending: true,
                    disableTracking: true
                );
                if (magazineImage.Count == 0)
                {
                    return op.Failed("اطلاعات یافت نشد", HttpStatusCode.NotFound);
                }

                return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                    mapper.Map<List<MagazineGetImageDto>>(magazineImage), magazineImage.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        public async Task<OperationResult<MagazineGetpreviewDto>> GetMagazines(int take, int skip,
            int magazineType, string? searchParameter)
        {
            OperationResult<MagazineGetpreviewDto> op = new("GetMagazinePreview");
            try
            {
                if (take <= 0 || skip < 0)
                {
                    return op.Failed("تنظیمات صفحه بندی به اشتباه انجام شده", HttpStatusCode.BadRequest);
                }

                var magazineData =
                    await unitOfWork.GetPagedListAsync<Domain.Entities.Magazines.Magazine.Magazine>(take, skip,
                        x => x.Type == magazineType);
                if (!string.IsNullOrEmpty(searchParameter))
                {
                    magazineData = magazineData.Where(x =>
                        x.Title.Contains(searchParameter, StringComparison.OrdinalIgnoreCase) ||
                        x.Text.Contains(searchParameter, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                    mapper.Map<List<MagazineGetpreviewDto>>(magazineData), magazineData.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        public async Task<OperationResult<MagazineGetTextDto?>> GetMagazineText(Guid magazineId)
        {
            OperationResult<MagazineGetTextDto?> op = new("GetMagazineText");
            try
            {
                var data =
                    await unitOfWork.GetAsync<Domain.Entities.Magazines.Magazine.Magazine>(x => x.Id == magazineId,
                        true);
                return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                    mapper.Map<MagazineGetTextDto>(data));
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        public Task<OperationResult<EnumValueDto>> GetMagazineTypes()
        {
            OperationResult<EnumValueDto> op = new("GetMagazineTypes");
            var enumValues = Enum.GetValues(typeof(MagazineTypeEnum))
                .Cast<MagazineTypeEnum>()
                .Select(e => new EnumValueDto { Value = (int)e, Name = e.ToString() })
                .ToList();
            return Task.FromResult(op.Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK,
                enumValues));
        }

        public async Task<OperationResult<MagazineSearchReciveDto>> MagazineSearch(MagazineSearchDto search,
            string? include, Guid? categoryId, int skip, int take)
        {
            var op = new OperationResult<MagazineSearchReciveDto>("MagazineSearch");
            try
            {
                var searchTerms = genericSearchService.CreateDictionaryFromDto(search);
                var magazines = await genericSearchService.SearchAsync<Domain.Entities.Magazines.Magazine.Magazine>(
                    searchTerms, include, true, skip, take);

                if (!magazines.Any())
                {
                    return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                        new List<MagazineSearchReciveDto>(), 0);
                }

                var mappedResult = mapper.Map<List<MagazineSearchReciveDto>>(magazines);

                var magazineIds = magazines.Select(m => m.Id).ToList();
                var allImages =
                    await unitOfWork.GetAllAsync<MagazineImage>(image => magazineIds.Contains(image.MagazineId));
                var imagesLookup = allImages.ToLookup(image => image.MagazineId);

                foreach (var magazineDto in mappedResult)
                {
                    magazineDto.Image = imagesLookup[magazineDto.Id].Select(image => new ImageDto
                    {
                        ImageId = image.Id,
                        ImageName = image.ImageAddress
                    }).ToList();
                }

                return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, mappedResult, magazines.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در جستجو", ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        public async Task<OperationResult<int>> MagazineSearchCount(MagazineSearchDto magazineSearchDto,
            string? include, Guid categoryId)
        {
            var op = new OperationResult<int>("MagazineSearchCount");
            try
            {
                var searchTerms = genericSearchService.CreateDictionaryFromDto(magazineSearchDto);
                searchTerms["CategoryId"] = categoryId.ToString();
                var count =
                    await genericSearchService.CountAsync<Domain.Entities.Magazines.Magazine.Magazine>(searchTerms,
                        include);
                return op.Succeed("تعداد با موفقیت محاسبه شد", HttpStatusCode.OK, count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در محاسبه تعداد", ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        public async Task<OperationResult<object>> UpdateMagazine(Guid id, MagazineUpdateDto magazine)
        {
            OperationResult<object> op = new("UpdateTextMagazine");
            try
            {
                var magazineData =
                    await unitOfWork.GetAsync<Domain.Entities.Magazines.Magazine.Magazine>(x => x.Id == id, true);
                if (magazineData is null)
                {
                    return op.Failed("اطلاعات جهت بروزرسانی وجود ندارد", HttpStatusCode.NotFound);
                }

                await unitOfWork.BeginTransactionAsync();
                var updateTextNews = await unitOfWork.UpdateAsync(
                    new Domain.Entities.Magazines.Magazine.Magazine
                    {
                        Id = magazineData.Id,
                        Title = magazine.Title,
                        CategoryId = magazine.CategoryId,
                        Text = magazine.Text,
                        Active = magazine.Active,
                        Type = magazineData.Type,
                        UserId = magazineData.UserId,
                        CreateDate = magazineData.CreateDate,
                        HtmlStyle = magazine.HtmlStyle,
                        ModifyDate = DateTime.Now,
                    });
                var imageList =
                    await unitOfWork.GetAllAsync<MagazineImage>(x => x.MagazineId == id);
                if (imageList.Count == 0)
                {
                    return op.Failed("اطلاعات عکس جهت بروزرسانی یافت نشد", HttpStatusCode.NotFound);
                }

                await unitOfWork.DeleteRangeAsync<MagazineImage>(x => x.MagazineId == id);
                foreach (var image in magazine.Images)
                {
                    await unitOfWork.CreateAsync<MagazineImage>(new MagazineImage
                    {
                        MagazineId = id,
                        ImageAddress = image,
                    });
                }

                await unitOfWork.CommitTransactionAsync();
                return !updateTextNews
                    ? op.Failed("خطا در بروزرسانی اطلاعات")
                    : op.Succeed("اطلاعات با موفقیت بروزرسانی شد");
            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync();
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
    }
}