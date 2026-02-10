using System.ComponentModel.DataAnnotations;
using Landing.Application.Common.Models;

namespace Landing.Application.Features.MultiMedia.DTOs;
public abstract class MultiMediaDto
{
    public class MultiMediaCommandDto
    {
        public required string Video { get; set; }
        public required string Thumbnail { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "توضیحات ویدیو اجباری میباشد")]
        public required string Description { get; set; }
    }
    public class MultiMediaSearchDto
    {
        public string? Description { get; set; }
    }
    public class MultiMediaGetDto : BaseDto
    {
        public string VideoName { get; set; } = string.Empty;
        public string Thumbnail { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}