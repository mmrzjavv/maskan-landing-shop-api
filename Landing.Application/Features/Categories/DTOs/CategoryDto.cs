using Landing.Application.Common.Models;

namespace Landing.Application.Features.Categories.DTOs;
public class CategoryDto
{
    public record CategoryGetDto : BaseDtoRecord
    {
        public string Title { get; set; } = string.Empty;
        public int MagazineType { get; set; }
        public string? Description { get; set; }
    }
    public record CategoryCommandDto
    {
        public required string Title { get; set; } = string.Empty;
        public int MagazineType { get; set; }
        public string? Description { get; set; }
    }
    public record CategorySearchDto : BaseSearchDtoRecord
    {
        public string? Title { get; set; }
        public int? MagazineType { get; set; }
        public string? Description { get; set; }
    }
}