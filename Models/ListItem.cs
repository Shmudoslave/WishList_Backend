using System.Net.Mail;

namespace WishList_Backend.Models
{
    public class ListItem
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Навигационные свойства
        public List<Comment> Comments { get; set; } = new();
        public List<FileAttachment> Attachments { get; set; } = new(); 
    }

}