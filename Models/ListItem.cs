namespace WishList_Backend.Models
{
    public class ListItem
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty; // Описание желания
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}