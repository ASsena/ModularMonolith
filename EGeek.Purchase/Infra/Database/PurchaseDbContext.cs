using EGeek.Purchase.ShoppingCarts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EGeek.Purchase.Infra.Database
{
    internal class PurchaseDbContext(DbContextOptions<PurchaseDbContext> options) : DbContext(options)
    {
        public DbSet<ShoopingCart> ShoppingCarts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
           
            modelBuilder.HasDefaultSchema("purchase");
        }
    }
}
