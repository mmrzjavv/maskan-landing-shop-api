using Landing.Application.Common.Models;
using Landing.Application.Features.Attachment.DTOs;

namespace Landing.Application.Features.Attachment;
public interface IAttachment
{
    Task<OperationResult<dynamic>> Upload(AttachmentDto file, AttachmentType attachmentType);
    Task<OperationResult<string>> Delete(string filename, AttachmentType attachmentType);
    Task<OperationResult<string>> GeneratePresignedUrl(string filename, AttachmentType attachmentType);
    Task<OperationResult<string>> GetPermanentUrl(string filename, AttachmentType attachmentType);
    Task<OperationResult<string>> ListFiles(AttachmentType? attachmentType = null);
    Task<OperationResult<(byte[] data, string contentType)?>> Download(string filename, AttachmentType attachmentType);
}