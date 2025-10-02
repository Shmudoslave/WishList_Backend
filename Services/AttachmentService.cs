using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using WishList_Backend.Data;
using WishList_Backend.Models;

namespace WishList_Backend.Services
{
    public class AttachmentService : IAttachmentService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private const long MaxFileSize = 10 * 1024 * 1024;
        private readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        public AttachmentService(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<FileAttachment> AddAttachmentAsync(int itemId, IFormFile file)
        {
            var listItem = await _context.ListItems.FindAsync(itemId);
            if (listItem == null)
                throw new ArgumentException("Желание не найдено");

            ValidateFile(file);

            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var attachment = new FileAttachment
            {
                FileName = file.FileName,
                FilePath = fileName,
                ContentType = file.ContentType,
                FileSize = file.Length,
                ListItemId = itemId,
                CreatedAt = DateTime.UtcNow
            };

            _context.FileAttachments.Add(attachment);  // ← ИЗМЕНИЛ НА FileAttachments
            await _context.SaveChangesAsync();

            return attachment;
        }

        public async Task<List<FileAttachment>> GetAttachmentsByItemIdAsync(int itemId)
        {
            return await _context.FileAttachments  // ← ИЗМЕНИЛ НА FileAttachments
                .Where(a => a.ListItemId == itemId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<FileAttachment?> GetAttachmentAsync(int attachmentId)
        {
            return await _context.FileAttachments.FindAsync(attachmentId);  // ← ИЗМЕНИЛ
        }

        public async Task<bool> DeleteAttachmentAsync(int attachmentId)
        {
            var attachment = await _context.FileAttachments.FindAsync(attachmentId);  // ← ИЗМЕНИЛ
            if (attachment == null) return false;

            var filePath = Path.Combine(_environment.WebRootPath, "uploads", attachment.FilePath);
            if (File.Exists(filePath))
                File.Delete(filePath);

            _context.FileAttachments.Remove(attachment);  // ← ИЗМЕНИЛ
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<string> GetFilePathAsync(int attachmentId)
        {
            var attachment = await _context.FileAttachments.FindAsync(attachmentId);  // ← ИЗМЕНИЛ
            if (attachment == null)
                throw new ArgumentException("Вложение не найдено");

            return Path.Combine(_environment.WebRootPath, "uploads", attachment.FilePath);
        }

        private void ValidateFile(IFormFile file)
        {
            if (file == null)
                throw new ArgumentException("Файл не предоставлен");

            if (file.Length == 0)
                throw new ArgumentException("Файл пустой");

            if (file.Length > MaxFileSize)
                throw new ArgumentException($"Размер файла не должен превышать {MaxFileSize / 1024 / 1024}MB");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
                throw new ArgumentException($"Разрешены только: {string.Join(", ", AllowedExtensions)}");

            var allowedMimeTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
            if (!allowedMimeTypes.Contains(file.ContentType))
                throw new ArgumentException("Недопустимый тип файла");
        }
    }
}