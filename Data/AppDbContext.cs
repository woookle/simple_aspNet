using Microsoft.EntityFrameworkCore;
using simpleBackend.Models;

namespace simpleBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка модели для PostgreSQL
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Price).HasColumnType("numeric(18,2)");
                entity.Property(p => p.Category).IsRequired().HasMaxLength(50);
                entity.Property(p => p.CreatedDate).HasDefaultValueSql("NOW()");
            });
        }
    }
}