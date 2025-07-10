using Kawa.ProductService.ServiceDefaults.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Kawa.ProductService.Api.Database
{
    public class CatalogueDbContext : DbContext
    {
        public CatalogueDbContext(DbContextOptions<CatalogueDbContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Nom)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(p => p.Description)
                      .HasMaxLength(500);

                entity.Property(p => p.Couleur)
                      .HasMaxLength(50);

                entity.Property(p => p.Prix)
                      .IsRequired()
                      .HasPrecision(10, 2); 

                entity.Property(p => p.Stock)
                      .IsRequired()
                      .HasDefaultValue(0); 

                entity.Property(p => p.CreatedAt)
                      .IsRequired();
            });
        }
    }
}
