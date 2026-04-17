using EGeek.Catalog.Products;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EGeek.Catalog.Infra.Database
{
    internal class CatalogRepository(CatalogDbContext context) : ICatalogRepository
    {

        public async Task<List<Product>> GetAllProducts()
        {
            var listProducts = await context.Products.ToListAsync();

            return listProducts;
        }

        public async Task<Product?> GetProductById(string id)
        {
            return await context.Products.FindAsync(id);
        }


        public async Task PostProduct(Product product)
        {
            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();   
        }

        public async Task Commit()
        {
            await context.SaveChangesAsync();
        }

    }
}
