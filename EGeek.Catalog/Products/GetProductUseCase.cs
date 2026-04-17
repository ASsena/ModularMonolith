using EGeek.Catalog.Infra.Database;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EGeek.Catalog.Products
{
    internal class GetProductUseCase
    {

        public static async Task<Results<Ok<GetProductResponse>, NotFound>> Action(string id, ICatalogRepository repository)
        {
            var product = await repository.GetProductById(id);
            if (product is null)
                return TypedResults.NotFound();

            var response = new GetProductResponse(
                product.Id, product.Name, product.Description,
                product.Price, product.QuantityInStock,
                product.WeightInGrams, product.HeightInCentimeters, product.WidthInCentimeters);

            return TypedResults.Ok(response);
        }
    }
}
