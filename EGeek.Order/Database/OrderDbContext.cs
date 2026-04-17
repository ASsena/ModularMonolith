

using EGeek.Order.PurchaseOrders;
using Microsoft.EntityFrameworkCore;

namespace EGeek.Order.Database
{
    internal class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options)
    {

        public DbSet<PurchaseOrder> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.HasDefaultSchema("order");
        }
    }
}
