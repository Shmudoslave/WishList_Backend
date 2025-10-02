using Microsoft.AspNetCore.Http;
using WishList_Backend.Models;

namespace WishList_Backend.Services
{
    public interface IAttachmentService
    {
        Task<FileAttachment> AddAttachmentAsync(int itemId, IFormFile file); 
        Task<List<FileAttachment>> GetAttachmentsByItemIdAsync(int itemId); 
        Task<FileAttachment?> GetAttachmentAsync(int attachmentId); 
        Task<bool> DeleteAttachmentAsync(int attachmentId);
        Task<string> GetFilePathAsync(int attachmentId);
    }
}