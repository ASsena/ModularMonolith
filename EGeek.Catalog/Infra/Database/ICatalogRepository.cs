using EGeek.Catalog.Products;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EGeek.Catalog.Infra.Database
{
    internal interface ICatalogRepository
    {

        public Task<List<Product>> GetAllProducts();

        public Task<Product?> GetProductById(string id);

        public Task PostProduct(Product product);

        public Task Commit();
    }
}
