using Landing.Application.Features.Attachment;
using Landing.Application.Features.Attachment.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Landing.Api.Endpoint.Modules
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AttachmentController : ControllerBase
    {
        private readonly IAttachment _attachmentService;

        public AttachmentController(IAttachment attachmentService)
        {
            _attachmentService = attachmentService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] AttachmentDto file, [FromQuery] AttachmentType attachmentType)
        {
            var result = await _attachmentService.Upload(file, attachmentType);
            return StatusCode((int)result.Status, result);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromQuery] string filename, [FromQuery] AttachmentType attachmentType)
        {
            var result = await _attachmentService.Delete(filename, attachmentType);
            return StatusCode((int)result.Status, result);
        }

        [HttpGet("presigned-url")]
        public async Task<IActionResult> GeneratePresignedUrl([FromQuery] string filename, [FromQuery] AttachmentType attachmentType)
        {
            var result = await _attachmentService.GeneratePresignedUrl(filename, attachmentType);
            return StatusCode((int)result.Status, result);
        }

        [HttpGet("permanent-url")]
        public async Task<IActionResult> GetPermanentUrl([FromQuery] string filename, [FromQuery] AttachmentType attachmentType)
        {
            var result = await _attachmentService.GetPermanentUrl(filename, attachmentType);
            return StatusCode((int)result.Status, result);
        }

        [HttpGet("list")]
        public async Task<IActionResult> ListFiles([FromQuery] AttachmentType? attachmentType = null)
        {
            var result = await _attachmentService.ListFiles(attachmentType);
            return StatusCode((int)result.Status, result);
        }
    }
}
