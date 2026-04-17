using EGeek.Catalog.Infra.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Claims;

namespace EGeek.Catalog.Products
{
    [Authorize]
    internal static class PatchStockUseCase
    {
        public static async Task<Results<Ok, UnauthorizedHttpResult, NotFound>> Action(
            string id,
            PatchStockRequest request,
            ClaimsPrincipal principal,
            ICatalogRepository repository,
            RoleValidator roleValidator)
        {

            if(!await roleValidator.Validate(principal))
                return TypedResults.Unauthorized();

            var product = await repository.GetProductById(id);
            if(product is null)
                return TypedResults.NotFound();

            var email = principal.FindFirst(ClaimTypes.Email)?.Value;

            product.AddQuantityInStock(request.QuantityInStock, email);
            await repository.Commit();  

            return TypedResults.Ok();
        }
    }
}
