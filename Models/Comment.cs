using System.Net.Mail;

namespace WishList_Backend.Models
{
    public class Comment 
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int ListItemId { get; set; }
        public ListItem? ListItem { get; set; }

    }
    
    
}