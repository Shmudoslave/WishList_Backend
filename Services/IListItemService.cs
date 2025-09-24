using WishList_Backend.Models;

namespace WishList_Backend.Services
{
    public interface IListItemService
    {
        Task<List<ListItem>> GetAllItemsAsync();
        Task<ListItem?> GetItemByIdAsync(int id);
        Task<ListItem> CreateItemAsync(string description);
        Task<ListItem?> UpdateItemAsync(int id, string newDescription);
        Task<bool> DeleteItemAsync(int id);
    }
}