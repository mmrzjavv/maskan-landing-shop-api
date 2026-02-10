namespace Landing.Application.Features.SocialNetwork.DTOs;
public class SocialNetworkDto
{
    public class  SocialNetworkGetDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public int Type { get; set; }
        public int Order { get; set; }
        public DateTime CreateDate { get; set; }
    }
    public class  SocialNetworkCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public int Type { get; set; }
    }
    public class SocialNetworkUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public int Type { get; set; }
        public int Order { get; set; }
    }
    public class SocialMediaTypeDto
    {
        public string Name { get; set; } = string.Empty;
        public int Value { get; set; }
    }
    public class SocialNetworkSearchDto
    {
        public Guid? Id { get; set; }
        public string? Title { get; set; } = string.Empty;
        public string? Url { get; set; } = string.Empty;
        public int? Type { get; set; }
        public int? Order { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}