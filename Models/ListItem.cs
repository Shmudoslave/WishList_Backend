namespace WishList_Backend.Models
{
    public class ListItem
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty; 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<Comment> Comments { get; set; } = new List<Comment>();
    }

}