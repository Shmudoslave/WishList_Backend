using Microsoft.EntityFrameworkCore;
using WishList_Backend.Data;
using WishList_Backend.Models;

namespace WishList_Backend.Services
{
    public class ListItemService : IListItemService
    {
        private readonly AppDbContext _context;

        public ListItemService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ListItem>> GetAllItemsAsync()
        {
            return await _context.ListItems
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<ListItem?> GetItemByIdAsync(int id)
        {
            return await _context.ListItems.FindAsync(id);
        }

        public async Task<ListItem> CreateItemAsync(string description)
        {
            var item = new ListItem
            {
                Description = description,
                CreatedAt = DateTime.UtcNow
            };

            _context.ListItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<ListItem?> UpdateItemAsync(int id, string newDescription)
        {
            var existingItem = await _context.ListItems.FindAsync(id);
            if (existingItem == null) return null;

            existingItem.Description = newDescription;
            existingItem.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingItem;
        }

        public async Task<bool> DeleteItemAsync(int id)
        {
            var item = await _context.ListItems.FindAsync(id);
            if (item == null) return false;

            _context.ListItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}