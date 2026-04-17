using EGeek.Catalog.Infra.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Claims;

namespace EGeek.Catalog.Products
{
    [Authorize]
    internal static class PostProductUseCase
    {
        public static async Task<Results<Created<string>, UnauthorizedHttpResult>> Action(
            PostProductRequest request,
            ClaimsPrincipal principal,
            ICatalogRepository repository,
            RoleValidator roleValidator)
        {

            if (!await roleValidator.Validate(principal))
                return TypedResults.Unauthorized();


            var email = principal.FindFirst(ClaimTypes.Email)?.Value;

            var product = new Product(request, email!);
            await repository.PostProduct(product);            ;

            return TypedResults.Created($"v1/catalog/products/{product.Id}", product.Id);
        }
    }
}
