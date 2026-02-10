using Landing.Application.Common.Models;

namespace Landing.Application.Features.Magazine.DTOs
{
    public abstract class MagazineDto
    {
        public class MagazineCreateDto
        {
            public string Title { get; init; } = string.Empty;
            public string Text { get; init; } = string.Empty;
            public string? HtmlStyle { get; set; }
            public Guid? CategoryId { get; set; }
            public bool Active { get; init; }
            public List<string> Images { get; set; } = [];
            public int MagazineType { get; set; }
        }
        public class MagazineUpdateDto
        {
            public string Title { get; init; } = string.Empty;
            public string Text { get; init; } = string.Empty;
            public string? HtmlStyle { get; set; }
            public bool Active { get; init; }
            public Guid? CategoryId { get; set; }
            public int? MagazineType { get; set; }
            public required List<string> Images { get; set; }
        }
        public class MagazineGetTextDto: BaseDto
        {
            public string Title { get; init; } = string.Empty;
            public string Text { get; init; } = string.Empty;
            public string MagazineType { get; set; } = string.Empty;
            public bool Active { get; set; }
            public string? HtmlStyle { get; set; }
            public Guid? CategoryId { get; set; }
        }
        public class MagazineGetImageDto: BaseDto
        {
            public Guid ImageId { get; set; }
            public Guid MagazineId { get; set; }
            public string ImageAddress { get; set; } = string.Empty;
        }
        public class MagazineGetpreviewDto: BaseDto
        {
            public string Title { get; init; } = string.Empty;
            public string Text { get; init; } = string.Empty;
            public string MagazineType { get; set; } = string.Empty;
            public bool Active { get; set; }
            public Guid? CategoryId { get; set; }
        }
        public class MagazineSearchDto
        {
            public Guid? Id { get; set; }
            public string? Title { get; init; } = string.Empty;
            public string? Text { get; init; } = string.Empty;
            public bool? Active { get; init; }
            public int Type { get; set; }
            public DateTime? CreateDate { get; set; }
        }
        public class MagazineSearchReciveDto : BaseDto
        {
            public string Title { get; init; } = string.Empty;
            public string Text { get; init; } = string.Empty;
            public string? HtmlStyle { get; set; }
            public bool Active { get; init; }
            public int Type { get; set; }
            public Guid? CategoryId { get; set; }
            public string? CategoryTitle { get; set; }
            public List<ImageDto> Image { get; set; } = [];
        }
        public class ImageDto
        {
            public Guid ImageId { get; set; }
            public string ImageName { get; set; } = string.Empty;
        }
        public class ImageUpdateList
        {
            public string Images { get; set; } = string.Empty;
        }
    }
}