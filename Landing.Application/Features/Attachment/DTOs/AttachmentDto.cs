using Microsoft.AspNetCore.Http;

namespace Landing.Application.Features.Attachment.DTOs;
public record AttachmentDto(IFormFile FileData);