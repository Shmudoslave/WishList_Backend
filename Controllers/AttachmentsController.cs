using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WishList_Backend.Models;
using WishList_Backend.Services;

namespace WishList_Backend.Controllers
{
    [ApiController]
    [Route("api/items/{itemId}/[controller]")]
    public class AttachmentsController : ControllerBase
    {
        private readonly IAttachmentService _attachmentService;

        public AttachmentsController(IAttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        [HttpGet]
        public async Task<ActionResult<List<FileAttachment>>> GetAttachments(int itemId) // ← ИЗМЕНИ ТИП
        {
            var attachments = await _attachmentService.GetAttachmentsByItemIdAsync(itemId);
            return Ok(attachments);
        }

        [HttpPost]
        public async Task<ActionResult<FileAttachment>> AddAttachment(int itemId, IFormFile file) // ← ИЗМЕНИ ТИП
        {
            try
            {
                var attachment = await _attachmentService.AddAttachmentAsync(itemId, file);
                return CreatedAtAction(nameof(GetAttachments), new { itemId = itemId }, attachment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{attachmentId}/file")]
        public async Task<IActionResult> DownloadFile(int itemId, int attachmentId)
        {
            try
            {
                var filePath = await _attachmentService.GetFilePathAsync(attachmentId);
                var attachment = await _attachmentService.GetAttachmentAsync(attachmentId);

                if (attachment == null) return NotFound(); // ← ИСПРАВЬ ПРЕДУПРЕЖДЕНИЕ

                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                return File(fileBytes, attachment.ContentType, attachment.FileName);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{attachmentId}")]
        public async Task<IActionResult> DeleteAttachment(int itemId, int attachmentId)
        {
            var result = await _attachmentService.DeleteAttachmentAsync(attachmentId);
            if (!result) return NotFound(new { message = "Вложение не найдено" });
            return NoContent();
        }
    }
}