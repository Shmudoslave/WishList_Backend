using WishList_Backend.Models;

namespace WishList_Backend.Services
{
    public interface ICommentService
    {
        Task<List<Comment>> GetCommentsByItemIdAsync(int itemId);
        Task<Comment> AddCommentAsync(int itemId, string text);
        Task<bool> DeleteCommentAsync(int commentId);
    }
}