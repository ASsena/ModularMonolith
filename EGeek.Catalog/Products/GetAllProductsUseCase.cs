using EGeek.Catalog.Infra.Database;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace EGeek.Catalog.Products
{
    internal class GetAllProductsUseCase
    {
        public static async Task<Ok<List<GetProductResponse>>> Action(ICatalogRepository repository)
        {
            var listProduct = await repository.GetAllProducts();

            var response = listProduct.Select(product => new GetProductResponse(
                product.Id, product.Name, product.Description,
                product.Price, product.QuantityInStock,
                product.WeightInGrams, product.HeightInCentimeters, product.WidthInCentimeters)).ToList();

            return TypedResults.Ok(response);
        }
    }
}
