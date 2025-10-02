using Microsoft.EntityFrameworkCore;
using WishList_Backend.Models;

namespace WishList_Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ListItem> ListItems { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<FileAttachment> FileAttachments { get; set; }  // ← ПЕРЕИМЕНОВАЛ

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Конфигурация для ListItem
            modelBuilder.Entity<ListItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(1000);
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("NOW()");

                entity.HasMany(e => e.Comments)
                      .WithOne(e => e.ListItem)
                      .HasForeignKey(e => e.ListItemId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Attachments)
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
                    .HasMaxLength(2000);
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("NOW()");

                entity.HasOne(e => e.ListItem)
                      .WithMany(e => e.Comments)
                      .HasForeignKey(e => e.ListItemId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Конфигурация для FileAttachment
            modelBuilder.Entity<FileAttachment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FileName)
                    .IsRequired()
                    .HasMaxLength(255);
                entity.Property(e => e.FilePath)
                    .IsRequired()
                    .HasMaxLength(500);
                entity.Property(e => e.ContentType)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("NOW()");

                entity.HasOne(e => e.ListItem)
                      .WithMany(e => e.Attachments)
                      .HasForeignKey(e => e.ListItemId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}