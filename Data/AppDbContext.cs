using Microsoft.EntityFrameworkCore;
using WishList_Backend.Models;

namespace WishList_Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ListItem> ListItems { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Конфигурация для ListItem
            modelBuilder.Entity<ListItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(1000); // ← ПРАВИЛЬНО: HasMaxLength (с большой L)

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("NOW()"); // ← ПРАВИЛЬНО: HasDefaultValueSql (с большой V и S)

                // Связь один-ко-многим с комментариями
                entity.HasMany(e => e.Comments)
                      .WithOne(e => e.ListItem)
                      .HasForeignKey(e => e.ListItemId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Конфигурация для Comment
            modelBuilder.Entity<Comment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Text)
                    .IsRequired()
                    .HasMaxLength(2000); // ← ПРАВИЛЬНО

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("NOW()"); // ← ПРАВИЛЬНО
            });
        }
    }
}