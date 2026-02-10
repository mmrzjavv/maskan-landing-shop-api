namespace Landing.Application.Features.Shop.Category.DTOs;

public static class CategoryDto
{
    public class CreateCategoryDto
    {
        public Guid? ParentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateCategoryDto : CreateCategoryDto
    {
    }

    public class GetCategoryDto
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }
        public List<GetCategoryDto> Children { get; set; } = [];
    }
}
