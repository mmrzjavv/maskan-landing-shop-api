using Landing.Application.Common.Models;

namespace Landing.Application.Features.Review.DTOs;
public class ReviewDto
{
    public class ReviewCreateDto
    {
        public string Fullname { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public decimal Rate { get; set; }
    }
    public class ReviewGetDto : BaseDto
    {
        public string Fullname { get; set; } = string.Empty;
        public string? Mobile { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? Answer { get; set; }
        public decimal Rate { get; set; }
        public bool IsAccept { get; set; }
    }
    public class ReviewUpdateDto
    {
        public string Answer { get; set; } = string.Empty;
    }
    public class ReviewSearchDto
    {
        public Guid? Id { get; set; }
        public string? Fullname { get; set; } = string.Empty;
        public string? Mobile { get; set; } = string.Empty;
        public string? Text { get; set; } = string.Empty;
        public string? Answer { get; set; } = string.Empty;
        public int? Rate { get; set; }
        public bool? IsAccept { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}