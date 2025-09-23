using Microsoft.EntityFrameworkCore;
using WishList_Backend.Models;

namespace WishList_Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ListItem> ListItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ListItem>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(1000); // Ограничение длины описания

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("NOW()"); // Автоматическая дата создания
            });
        }
    }
}