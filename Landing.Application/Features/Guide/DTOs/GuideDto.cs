using Landing.Application.Common.Models;

namespace Landing.Application.Features.Guide.DTOs;
public class GuideDto
{
    public record GuideCommandDto
    {
        public string Title { get; set; } = string.Empty;
        public string File { get; set; } = null!;
    }
    public record GuideSearchDto
    {
        public string? Title { get; set; }
    }
    public record GuideGetDto : BaseDtoRecord
    {
        public string Title { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
    }
}