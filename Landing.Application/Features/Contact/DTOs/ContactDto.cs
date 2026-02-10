namespace Landing.Application.Features.Contact.DTOs
{
    public class ContactDto
    {
        public class CreateContactDto
        {
            public string Name { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string MobileNo { get; set; } = string.Empty;
            public string? Email { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
        }
        public class GetContactDto
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string MobileNo { get; set; } = string.Empty;
            public string? Email { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public bool IsCheck { get; set; }
            public DateTime CreateDate { get; set; }
        }
        public class ContactSearchDto
        {
            public Guid? Id { get; set; }
            public string? Name { get; set; } = string.Empty;
            public string? LastName { get; set; } = string.Empty;
            public string? MobileNo { get; set; } = string.Empty;
            public string? Email { get; set; } = string.Empty;
            public string? Description { get; set; } = string.Empty;
            public bool? IsCheck { get; set; }
            public DateTime? CreateDate { get; set; }
        }
    }
}