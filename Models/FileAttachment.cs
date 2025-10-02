using System.Net.Mail;

namespace WishList_Backend.Models
{
    public class FileAttachment 
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int ListItemId { get; set; }
        public ListItem? ListItem { get; set; }
    }
}