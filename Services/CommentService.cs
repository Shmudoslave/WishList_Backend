using Microsoft.EntityFrameworkCore;
using WishList_Backend.Data;
using WishList_Backend.Models;

namespace WishList_Backend.Services
{
    public class CommentService : ICommentService
    {
        private readonly AppDbContext _context;

        public CommentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Comment>> GetCommentsByItemIdAsync(int itemId)
        {
            return await _context.Comments
                .Where(c => c.ListItemId == itemId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Comment> AddCommentAsync(int itemId, string text)
        {
            // Проверяем существование желания
            var listItem = await _context.ListItems.FindAsync(itemId);
            if (listItem == null)
                throw new ArgumentException("Желание не найдено");

            var comment = new Comment
            {
                Text = text,
                ListItemId = itemId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<bool> DeleteCommentAsync(int commentId)
        {
            var comment = await _context.Comments.FindAsync(commentId);
            if (comment == null) return false;

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}