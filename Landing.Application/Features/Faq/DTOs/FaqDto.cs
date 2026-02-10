namespace Landing.Application.Features.Faq.DTOs
{
    public class FaqDto
    {
        public class FaqGetDto
        {
            public Guid Id { get; set; }
            public string FaqTitle { get; set; } = string.Empty;
            public string FaqAnswer { get; set; } = string.Empty ;
            public bool Active { get; set; }
            public Guid FaqTypeId { get; set; }
            public Guid UserId { get; set; }
        }
        public class FaqCreateDto
        {
            public string FaqTitle { get; set; } = string.Empty;
            public string FaqAnswer { get; set; } = string.Empty;
            public bool Active { get; set; }
            public Guid FaqTypeId { get; set; }
        }
        public class FaqUpdateDto
        {
            public string FaqTitle { get; set; } = string.Empty;
            public string FaqAnswer { get; set; } = string.Empty;
            public bool Active { get; set; }
            public Guid FaqTypeId { get; set; }
        }
        public class FaqSearchDto
        {
            public Guid? Id { get; set; }
            public string? FaqTitle { get; set; } = string.Empty;
            public string? FaqAnswer { get; set; } = string.Empty ;
            public bool? Active { get; set; }
            public Guid? FaqTypeId { get; set; }
            public DateTime? CreateDate { get; set; }
        }
    }
}