namespace Landing.Application.Features.FaqType.DTOs
{
    public class FaqTypeDto
    {
        public class FaqTypeCreateReq
        {
            public string DisplayName { get; init; } = string.Empty;
        }
        public class FaqTypeGetRes
        {
            public Guid Id { get; set; }
            public string DisplayName { get; init; } = string.Empty;
            public DateTime CreateDate { get; set; } = DateTime.Now;
            public DateTime? ModifyDate { get; set; }
        }
        public class FaqTypeUpdateReq
        {
            public string DisplayName { get; init; } = string.Empty;
        }
        public class FaqTypeSearchDto
        {
            public Guid? Id { get; set; }
            public string? DisplayName { get; init; } = string.Empty;
            public DateTime? CreateDate { get; set; }
        }
    }
}