using EGeek.Catalog.Products;
using Microsoft.EntityFrameworkCore;

namespace EGeek.Catalog.Infra.Database
{
    internal class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.HasDefaultSchema("catalog");
        }
    }
}
